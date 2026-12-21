using CSPR.Cloud.Net.Clients;
using CSPR.Cloud.Net.Objects.AwaitingDeploy;
using CSPR.Cloud.Net.Objects.Config;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Text;
using Xunit;

namespace CSPR.Cloud.Net.Tests
{
    /// <summary>
    /// Offline tests for what the REST client puts on the wire in a POST, and for the awaiting-deploy
    /// responses whose shape depends on the transaction type. A recording stub handler stands in for
    /// the network, because the awaiting-deploy endpoints answer 403 to the shared test key.
    /// </summary>
    public class CSPRCloudNetRequestBodyTests
    {
        private const string Hash = "37d7c3e3c1f7b7f1196833360aa53035cf1de54abd8af8361c382f15fe7afe4e";

        // The trailing zero in the milliseconds is deliberate: a timestamp that has been through a
        // date type comes back as ".31Z", so it shows whether the stored payload was handed back as is.
        private const string DeployJson =
            "{\"hash\":\"aa46\",\"header\":{\"ttl\":\"30m\",\"timestamp\":\"2024-02-08T09:13:35.310Z\"},\"payment\":{},\"session\":{},\"approvals\":[]}";
        private const string TransactionJson =
            "{\"hash\":\"37d7\",\"payload\":{\"ttl\":\"30m\",\"timestamp\":\"2025-06-04T18:00:39.310Z\"},\"approvals\":[]}";

        private sealed class RecordingHandler : HttpMessageHandler
        {
            private readonly string _body;
            public HttpRequestMessage? LastRequest;
            public string? LastRequestBody;

            public RecordingHandler(string body) => _body = body;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequest = request;
                LastRequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(_body, Encoding.UTF8, "application/json"),
                };
            }
        }

        private static CasperCloudRestClient ClientOver(HttpMessageHandler handler, bool tolerant = false) =>
            new CasperCloudRestClient(
                new CasperCloudClientConfig("test-key") { TolerateMalformedRows = tolerant }, new HttpClient(handler));

        [Fact]
        public async Task CreateAwaitingDeploy_WrapsTheDeployInADeployProperty()
        {
            var handler = new RecordingHandler("{\"data\":true}");
            var result = await ClientOver(handler).Testnet.AwaitingDeploy.CreateAwaitingDeployAsync(
                new CreateAwaitingDeployRequest { Deploy = JObject.Parse(DeployJson) });

            Assert.True(result!.Data);
            Assert.Equal("aa46", (string?)JObject.Parse(handler.LastRequestBody!)["deploy"]?["hash"]);
        }

        [Fact]
        public async Task CreateAwaitingDeploy_AlreadyWrappedByTheCaller_IsNotWrappedTwice()
        {
            // The only way to get a correct body out of 4.3.0 and earlier was to wrap it by hand.
            var handler = new RecordingHandler("{\"data\":true}");
            await ClientOver(handler).Testnet.AwaitingDeploy.CreateAwaitingDeployAsync(
                new CreateAwaitingDeployRequest { Deploy = JObject.Parse("{\"deploy\":" + DeployJson + "}") });

            Assert.Equal("aa46", (string?)JObject.Parse(handler.LastRequestBody!)["deploy"]?["hash"]);
        }

        [Theory]
        [InlineData("{\"data\":{\"deploy\":" + DeployJson + "}}")] // entity shape in the docs
        [InlineData("{\"data\":" + DeployJson + "}")]               // endpoint example in the docs
        public async Task GetAwaitingDeploy_ReadsTheDeployFromTheDataEnvelope(string body)
        {
            var result = await ClientOver(new RecordingHandler(body)).Testnet.AwaitingDeploy.GetAwaitingDeployAsync(Hash);

            Assert.Equal("aa46", (string?)result?.Deploy?["hash"]);
            Assert.Null(result!.Transaction);
            Assert.Contains("\"2024-02-08T09:13:35.310Z\"", result.Deploy!.ToString());
        }

        [Theory]
        [InlineData("{\"data\":{\"transaction\":" + TransactionJson + "}}")]
        [InlineData("{\"data\":" + TransactionJson + "}")]
        public async Task GetAwaitingTransaction_ReadsTheTransactionFromTheDataEnvelope(string body)
        {
            var handler = new RecordingHandler(body);
            var result = await ClientOver(handler).Testnet.AwaitingTransaction.GetAwaitingTransactionAsync(Hash);

            Assert.Equal($"https://api.testnet.cspr.cloud/awaiting-transactions/{Hash}", handler.LastRequest!.RequestUri!.ToString());
            Assert.Equal("37d7", (string?)result?.Transaction?["hash"]);
            Assert.Null(result!.Deploy);
            Assert.Contains("\"2025-06-04T18:00:39.310Z\"", result.Transaction!.ToString());
        }

        [Fact]
        public async Task GetAwaitingTransaction_NotFound_IsNull()
        {
            var client = new CasperCloudRestClient(new CasperCloudClientConfig("test-key"), new HttpClient(new NotFoundHandler()));
            Assert.Null(await client.Testnet.AwaitingTransaction.GetAwaitingTransactionAsync(Hash));
        }

        [Theory]
        [InlineData(TransactionJson)]
        [InlineData("{\"transaction\":" + TransactionJson + "}")]
        [InlineData("{\"transaction\":" + TransactionJson + ",\"note\":1}")]
        public async Task CreateAwaitingTransaction_SendsOneTransactionProperty(string transaction)
        {
            var handler = new RecordingHandler("{\"data\":true}");
            var result = await ClientOver(handler).Testnet.AwaitingTransaction.CreateAwaitingTransactionAsync(
                new CreateAwaitingTransactionRequest { Transaction = JObject.Parse(transaction) });

            Assert.True(result!.Data);
            Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
            Assert.Equal("https://api.testnet.cspr.cloud/awaiting-transactions", handler.LastRequest.RequestUri!.ToString());
            Assert.Equal("37d7", (string?)JObject.Parse(handler.LastRequestBody!)["transaction"]?["hash"]);
        }

        [Fact]
        public async Task AddAwaitingTransactionApprovals_PostsSignerAndSignature()
        {
            var handler = new RecordingHandler("{\"data\":true}");
            await ClientOver(handler).Testnet.AwaitingTransaction.AddAwaitingTransactionApprovalsAsync(
                Hash, new AddApprovalRequest { Signer = "01ab", Signature = "013e" });

            Assert.Equal($"https://api.testnet.cspr.cloud/awaiting-transactions/{Hash}/approvals", handler.LastRequest!.RequestUri!.ToString());
            Assert.Equal("{\"signer\":\"01ab\",\"signature\":\"013e\"}", handler.LastRequestBody);
        }

        private sealed class NotFoundHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("{}") });
        }
    }
}

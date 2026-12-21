using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CSPR.Cloud.Net.Objects.AwaitingDeploy
{
    /// <summary>
    /// A Casper 2.0 transaction to store while signatures are collected.
    /// </summary>
    public class CreateAwaitingTransactionRequest
    {
        /// <summary>
        /// The raw <c>TransactionV1</c>, with or without an enclosing <c>transaction</c> property.
        /// </summary>
        [JsonProperty("transaction")]
        public JObject Transaction { get; set; }
    }
}

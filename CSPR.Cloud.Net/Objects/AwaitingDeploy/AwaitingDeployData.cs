using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace CSPR.Cloud.Net.Objects.AwaitingDeploy
{
    /// <summary>
    /// A deploy or transaction stored on CSPR.cloud while its signatures are collected.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/awaiting-deploy">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    [JsonConverter(typeof(AwaitingDeployDataConverter))]
    public class AwaitingDeployData
    {
        /// <summary>
        /// The raw legacy deploy. Null for a transaction.
        /// </summary>
        [JsonProperty("deploy")]
        public JObject Deploy { get; set; }

        /// <summary>
        /// The raw Casper 2.0 <c>TransactionV1</c>. Null for a deploy.
        /// </summary>
        [JsonProperty("transaction")]
        public JObject Transaction { get; set; }
    }

    /// <summary>
    /// Accepts both shapes the docs show for this entity: wrapped in a <c>deploy</c> or
    /// <c>transaction</c> property, and the raw payload on its own. A raw deploy has a
    /// <c>header</c>; a raw transaction has a <c>payload</c>.
    /// </summary>
    internal class AwaitingDeployDataConverter : JsonConverter<AwaitingDeployData>
    {
        public override bool CanWrite => false;

        public override AwaitingDeployData? ReadJson(JsonReader reader, Type objectType, AwaitingDeployData? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;

            // Keep the payload's own text: read as dates, timestamps lose their trailing zeros.
            var dateParsing = reader.DateParseHandling;
            reader.DateParseHandling = DateParseHandling.None;
            try
            {
                var json = JObject.Load(reader);
                return new AwaitingDeployData
                {
                    Deploy = json["deploy"] as JObject ?? (json["header"] != null ? json : null),
                    Transaction = json["transaction"] as JObject ?? (json["payload"] != null ? json : null)
                };
            }
            finally
            {
                reader.DateParseHandling = dateParsing;
            }
        }

        public override void WriteJson(JsonWriter writer, AwaitingDeployData? value, JsonSerializer serializer) => throw new NotSupportedException();
    }
}

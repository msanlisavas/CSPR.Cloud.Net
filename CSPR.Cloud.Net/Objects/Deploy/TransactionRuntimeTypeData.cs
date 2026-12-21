using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Objects.Deploy
{
    /// <summary>
    /// A runtime a transaction can target.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/get-transaction-runtime-types">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class TransactionRuntimeTypeData
    {
        /// <summary>
        /// Identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}

using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Filtering.Contract
{
    /// <summary>
    /// Represents filtering parameters
    /// <para>For more information, see <see href="https://docs.cspr.cloud/documentation/overview/filtering">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class ContractPackageFilterParameters
    {
        /// <summary>
        /// Filters by Owner Public Key
        /// </summary>
        [JsonProperty("owner_public_key")]
        public string OwnerPublicKey { get; set; }

        /// <summary>
        /// Owner account hash.
        /// </summary>
        [JsonProperty("owner_hash")]
        public string OwnerHash { get; set; }

        /// <summary>
        /// Identifier of the dApp the package belongs to.
        /// </summary>
        [JsonProperty("dapp_id")]
        public string DappId { get; set; }

        /// <summary>
        /// Free-text search by name, website URL or token symbol. The API accepts 3 to 256 characters.
        /// </summary>
        [JsonProperty("search")]
        public string Search { get; set; }

        /// <summary>
        /// Only packages flagged, or not flagged, as suspicious. Null returns both.
        /// </summary>
        [JsonProperty("is_suspicious")]
        public bool? IsSuspicious { get; set; }

        /// <summary>
        /// Contract type of the latest version, see <c>Contract.GetContractTypesAsync</c>.
        /// </summary>
        [JsonProperty("latest_version_contract_type_id")]
        public int? LatestVersionContractTypeId { get; set; }
    }
}

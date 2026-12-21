using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Nft
{
    /// <summary>
    /// Represents optional parameters
    /// <para>For more information, see <see href="https://docs.cspr.cloud/documentation/overview/optional-properties">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class NFTContractPackageOwnershipOptionalParameters
    {
        /// <summary>
        /// Gets or sets a value indicating whether to include contract package information. Set it to true to include it in the response.
        /// </summary>
        [JsonProperty("contract_package")]
        public bool ContractPackage { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether to include the owner's public key. Set it to true to include it in the response.
        /// </summary>
        [JsonProperty("owner_public_key")]
        public bool OwnerPublicKey { get; set; } = false;

        /// <summary>
        /// Includes the owner's registered CSPR.name when available (v2.1.0+).
        /// </summary>
        [JsonProperty("cspr_name")] // this endpoint ignores owner_cspr_name, unlike the account one
        public bool OwnerCsprName { get; set; } = false;

        /// <summary>
        /// Include the account info of the owner.
        /// </summary>
        [JsonProperty("account_info")]
        public bool AccountInfo { get; set; } = false;

        /// <summary>
        /// Include the centralized account info of the owner.
        /// </summary>
        [JsonProperty("centralized_account_info")]
        public bool CentralizedAccountInfo { get; set; } = false;
    }
}

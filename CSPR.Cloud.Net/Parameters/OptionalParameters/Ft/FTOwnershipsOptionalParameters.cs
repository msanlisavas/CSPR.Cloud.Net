using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Ft
{
    /// <summary>
    /// Additional data to include with token ownerships.
    /// </summary>
    public class FTOwnershipsOptionalParameters
    {
        /// <summary>
        /// Include the token contract package.
        /// </summary>
        [JsonProperty("contract_package")]
        public bool ContractPackage { get; set; } = false;

        /// <summary>
        /// Include the owner account info.
        /// </summary>
        [JsonProperty("account_info")]
        public bool AccountInfo { get; set; } = false;

        /// <summary>
        /// Include the owner centralized account info.
        /// </summary>
        [JsonProperty("centralized_account_info")]
        public bool CentralizedAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the owner public key.
        /// </summary>
        [JsonProperty("owner_public_key")]
        public bool OwnerPublicKey { get; set; } = false;

        /// <summary>
        /// Include the owner CSPR.name.
        /// </summary>
        [JsonProperty("owner_cspr_name")]
        public bool OwnerCsprName { get; set; } = false;
    }
}

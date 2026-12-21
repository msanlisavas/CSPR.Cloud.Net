using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Dapp
{
    /// <summary>
    /// Additional data to include with a dApp.
    /// </summary>
    public class DappOptionalParameters
    {
        /// <summary>
        /// Include the number of transactions over this many past days (1 to 365). Honoured by the list only.
        /// </summary>
        [JsonProperty("activity_num")]
        public int? ActivityNum { get; set; }

        /// <summary>
        /// Include the primary contract package owner.
        /// </summary>
        [JsonProperty("primary_contract_owner")]
        public bool PrimaryContractOwner { get; set; } = false;

        /// <summary>
        /// Include the primary contract package.
        /// </summary>
        [JsonProperty("primary_contract_package")]
        public bool PrimaryContractPackage { get; set; } = false;

        /// <summary>
        /// Include the public key of the primary contract package owner.
        /// </summary>
        [JsonProperty("primary_contract_owner_public_key")]
        public bool PrimaryContractOwnerPublicKey { get; set; } = false;

        /// <summary>
        /// Include the CSPR.name of the primary contract package owner.
        /// </summary>
        [JsonProperty("primary_contract_owner_cspr_name")]
        public bool PrimaryContractOwnerCsprName { get; set; } = false;

        /// <summary>
        /// Include the account info of the primary contract package owner.
        /// </summary>
        [JsonProperty("primary_contract_owner_account_info")]
        public bool PrimaryContractOwnerAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the centralized account info of the primary contract package owner.
        /// </summary>
        [JsonProperty("primary_contract_owner_centralized_account_info")]
        public bool PrimaryContractOwnerCentralizedAccountInfo { get; set; } = false;
    }
}

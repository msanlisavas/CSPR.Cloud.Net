using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Nft
{
    /// <summary>
    /// Represents optional parameters
    /// <para>For more information, see <see href="https://docs.cspr.cloud/documentation/overview/optional-properties">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class NFTContractPackageTokenActionsOptionalParameters
    {
        /// <summary>
        /// Gets or sets a value indicating whether to include contract package information. Set it to true to include it in the response.
        /// </summary>
        [JsonProperty("contract_package")]
        public bool ContractPackage { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether to include deploy information. Set it to true to include it in the response.
        /// </summary>
        [JsonProperty("deploy")]
        public bool Deploy { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether to include the 'from' public key. Set it to true to include it in the response.
        /// </summary>
        [JsonProperty("from_public_key")]
        public bool FromPublicKey { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether to include the 'to' public key. Set it to true to include it in the response.
        /// </summary>
        [JsonProperty("to_public_key")]
        public bool ToPublicKey { get; set; } = false;

        /// <summary>
        /// Includes the 'from' side's registered CSPR.name when available (v2.1.0+).
        /// </summary>
        [JsonProperty("from_cspr_name")]
        public bool FromCsprName { get; set; } = false;

        /// <summary>
        /// Includes the 'to' side's registered CSPR.name when available (v2.1.0+).
        /// </summary>
        [JsonProperty("to_cspr_name")]
        public bool ToCsprName { get; set; } = false;

        /// <summary>
        /// Include the account info of the source.
        /// </summary>
        [JsonProperty("from_account_info")]
        public bool FromAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the account info of the target.
        /// </summary>
        [JsonProperty("to_account_info")]
        public bool ToAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the centralized account info of the source.
        /// </summary>
        [JsonProperty("from_centralized_account_info")]
        public bool FromCentralizedAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the centralized account info of the target.
        /// </summary>
        [JsonProperty("to_centralized_account_info")]
        public bool ToCentralizedAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the CSPR rate in this currency identifier.
        /// </summary>
        [JsonProperty("rate")]
        public int? Rate { get; set; }
    }
}

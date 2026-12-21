using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Account
{
    /// <summary>
    /// Additional data to include with associated accounts.
    /// </summary>
    public class AssociatedAccountsOptionalParameters
    {
        /// <summary>
        /// Include the account info.
        /// </summary>
        [JsonProperty("account_info")]
        public bool AccountInfo { get; set; } = false;

        /// <summary>
        /// Include the centralized account info.
        /// </summary>
        [JsonProperty("centralized_account_info")]
        public bool CentralizedAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the primary CSPR.name.
        /// </summary>
        [JsonProperty("cspr_name")]
        public bool CsprName { get; set; } = false;
    }
}

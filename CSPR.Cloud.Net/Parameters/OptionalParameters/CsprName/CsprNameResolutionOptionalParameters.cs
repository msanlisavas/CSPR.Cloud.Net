using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.CsprName
{
    /// <summary>
    /// Additional data to include with a CSPR.name resolution.
    /// </summary>
    public class CsprNameResolutionOptionalParameters
    {
        /// <summary>
        /// Include the public key of the resolved account.
        /// </summary>
        [JsonProperty("resolved_public_key")]
        public bool ResolvedPublicKey { get; set; } = false;

        /// <summary>
        /// Include the resolved account.
        /// </summary>
        [JsonProperty("account")]
        public bool Account { get; set; } = false;

        /// <summary>
        /// Include the account info of the resolved account.
        /// </summary>
        [JsonProperty("account_info")]
        public bool AccountInfo { get; set; } = false;

        /// <summary>
        /// Include the centralized account info of the resolved account.
        /// </summary>
        [JsonProperty("centralized_account_info")]
        public bool CentralizedAccountInfo { get; set; } = false;

        /// <summary>
        /// Include the NFT that represents ownership of the name.
        /// </summary>
        [JsonProperty("name_token")]
        public bool NameToken { get; set; } = false;
    }
}

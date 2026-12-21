using CSPR.Cloud.Net.Objects.Account;
using CSPR.Cloud.Net.Objects.AccountInfo;
using CSPR.Cloud.Net.Objects.CentralizedAccountInfo;
using CSPR.Cloud.Net.Objects.Nft;
using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Objects.CsprName
{
    public class CsprNameResolutionData
    {
        [JsonProperty("name_token_id")]
        public string NameTokenId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("resolved_hash")]
        public string ResolvedHash { get; set; }

        [JsonProperty("is_primary")]
        public bool? IsPrimary { get; set; }

        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }

        /// <summary>
        /// Whether this is a root name rather than a subname.
        /// </summary>
        [JsonProperty("is_root")]
        public bool? IsRoot { get; set; }

        /// <summary>
        /// When the resolution last changed.
        /// </summary>
        [JsonProperty("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Public key of the resolved account. Filled when requested.
        /// </summary>
        [JsonProperty("resolved_public_key")]
        public string ResolvedPublicKey { get; set; }

        /// <summary>
        /// The resolved account. Filled when requested.
        /// </summary>
        [JsonProperty("account")]
        public AccountData Account { get; set; }

        /// <summary>
        /// Account info of the resolved account. Filled when requested.
        /// </summary>
        [JsonProperty("account_info")]
        public AccountInfoData AccountInfo { get; set; }

        /// <summary>
        /// Centralized account info of the resolved account. Filled when requested.
        /// </summary>
        [JsonProperty("centralized_account_info")]
        public CentralizedAccountInfoData CentralizedAccountInfo { get; set; }

        /// <summary>
        /// The NFT that represents ownership of the name. Filled when requested.
        /// </summary>
        [JsonProperty("name_token")]
        public NFTTokenData NameToken { get; set; }
    }
}

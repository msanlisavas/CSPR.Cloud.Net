using CSPR.Cloud.Net.Objects.Account;
using CSPR.Cloud.Net.Objects.AccountInfo;
using CSPR.Cloud.Net.Objects.CentralizedAccountInfo;
using CSPR.Cloud.Net.Objects.Contract;
using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Objects.Dapp
{
    /// <summary>
    /// A decentralized application and the contract packages registered under it.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/dapp">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class DappData
    {
        /// <summary>
        /// dApp identifier, a 64-character hexadecimal string.
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// dApp name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// dApp description.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// dApp website.
        /// </summary>
        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        /// <summary>
        /// dApp icon.
        /// </summary>
        [JsonProperty("icon_url")]
        public string IconUrl { get; set; }

        /// <summary>
        /// Account hash of the primary contract package owner.
        /// </summary>
        [JsonProperty("primary_contract_owner_hash")]
        public string PrimaryContractOwnerHash { get; set; }

        /// <summary>
        /// Hash of the primary contract package.
        /// </summary>
        [JsonProperty("primary_contract_package_hash")]
        public string PrimaryContractPackageHash { get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [JsonProperty("created_at")]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Unique transactions across the dApp's contract packages. Filled on the list endpoint when <c>ActivityNum</c> is requested.
        /// </summary>
        [JsonProperty("activity_number")]
        public int? ActivityNumber { get; set; }

        /// <summary>
        /// Primary contract package owner. Filled when requested.
        /// </summary>
        [JsonProperty("primary_contract_owner")]
        public AccountData PrimaryContractOwner { get; set; }

        /// <summary>
        /// Primary contract package. Filled when requested.
        /// </summary>
        [JsonProperty("primary_contract_package")]
        public ContractPackageData PrimaryContractPackage { get; set; }

        /// <summary>
        /// Public key of the primary contract package owner. Filled when requested.
        /// </summary>
        [JsonProperty("primary_contract_owner_public_key")]
        public string PrimaryContractOwnerPublicKey { get; set; }

        /// <summary>
        /// Primary CSPR.name of the primary contract package owner. Filled when requested.
        /// </summary>
        [JsonProperty("primary_contract_owner_cspr_name")]
        public string PrimaryContractOwnerCsprName { get; set; }

        /// <summary>
        /// Account info of the primary contract package owner. Filled when requested.
        /// </summary>
        [JsonProperty("primary_contract_owner_account_info")]
        public AccountInfoData PrimaryContractOwnerAccountInfo { get; set; }

        /// <summary>
        /// Centralized account info of the primary contract package owner. Filled when requested.
        /// </summary>
        [JsonProperty("primary_contract_owner_centralized_account_info")]
        public CentralizedAccountInfoData PrimaryContractOwnerCentralizedAccountInfo { get; set; }
    }
}

using CSPR.Cloud.Net.Enums;
using CSPR.Cloud.Net.Objects.AccountInfo;
using CSPR.Cloud.Net.Objects.CentralizedAccountInfo;
using CSPR.Cloud.Net.Objects.Contract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Objects.Ft
{
    /// <summary>
    /// The FTOwnership entity represents a fungible token ownership relation between accounts and contract packages, as well as provides the corresponding token balances.
    /// For more information, see <see href="https://docs.cspr.cloud/rest-api/fungible-token-ownership">CSPR Cloud API documentation</see>.
    /// </summary>
    public class FTOwnershipData
    {
        /// <summary>
        /// Fungible tokens balance in the network.
        /// </summary>
        [JsonProperty("balance")]
        public string Balance { get; set; }

        /// <summary>
        /// Fungible contract package hash represented as a hexadecimal string. Second part of token ownership identifier.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public string ContractPackageHash { get; set; }

        /// <summary>
        /// Owner hash represented as a hexadecimal string. First part of token ownership identifier.
        /// </summary>
        [JsonProperty("owner_hash")]
        public string OwnerHash { get; set; }

        /// <summary>
        /// Data about the contract package.
        /// </summary>
        [JsonProperty("contract_package")]
        public ContractPackageData ContractPackage { get; set; }

        /// <summary>
        /// Owner account info data.
        /// </summary>
        [JsonProperty("account_info")]
        public AccountInfoData AccountInfo { get; set; }

        /// <summary>
        /// Owner centralized account info data.
        /// </summary>
        [JsonProperty("centralized_account_info")]
        public CentralizedAccountInfoData CentralizedAccountInfo { get; set; }

        /// <summary>
        /// Owner account CSPR.name.
        /// </summary>
        [JsonProperty("owner_cspr_name")]
        public string OwnerCsprName { get; set; }

        /// <summary>
        /// Whether the owner is an account or a contract.
        /// </summary>
        [JsonProperty("owner_type")]
        public OwnerType? OwnerType { get; set; }

        /// <summary>
        /// Owner public key. Filled when requested.
        /// </summary>
        [JsonProperty("owner_public_key")]
        public string OwnerPublicKey { get; set; }
    }
}

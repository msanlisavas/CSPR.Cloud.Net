using Newtonsoft.Json;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Parameters.Filtering.Ft
{
    /// <summary>
    /// Represents filtering parameters
    /// <para>For more information, see <see href="https://docs.cspr.cloud/documentation/overview/filtering">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class FTAccountActionFilterParameters
    {
        /// <summary>
        /// Filter token actions by contract package hash
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public string ContractPackageHash { get; set; }

        /// <summary>
        /// Filter token actions by account hash
        /// </summary>
        [System.Obsolete("Ignored by the API: the account in the request is the only account filter.")]
        [JsonProperty("account_hash")]
        public string AccountHash { get; set; }

        /// <summary>
        /// Filters by fungible-token action type identifier (v2.0.20+). See <c>/ft-token-action-types</c> for valid IDs.
        /// </summary>
        [JsonProperty("ft_action_type_id")]
        public string FtActionTypeId { get; set; }

        /// <summary>
        /// Filters by the starting block height.
        /// </summary>
        [JsonProperty("from_block_height")]
        public string FromBlockHeight { get; set; }

        /// <summary>
        /// Filters by the ending block height.
        /// </summary>
        [JsonProperty("to_block_height")]
        public string ToBlockHeight { get; set; }

        /// <summary>
        /// Only actions from these deploys.
        /// </summary>
        [JsonProperty("deploy_hash")]
        public List<string> DeployHashes { get; set; } = new List<string>();
    }
}

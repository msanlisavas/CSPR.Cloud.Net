using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Objects.Delegate
{
    /// <summary>
    /// Delegation rewards aggregated by era.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/delegator-reward">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class EraDelegationRewardData
    {
        /// <summary>
        /// Era identifier.
        /// </summary>
        [JsonProperty("era_id")]
        public uint? EraId { get; set; }

        /// <summary>
        /// Total reward for the era in motes. A string because it can exceed 64 bits.
        /// </summary>
        [JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// End of the era.
        /// </summary>
        [JsonProperty("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// CSPR rate when the last block of the era was proposed. Filled when <c>Rate</c> is requested.
        /// </summary>
        [JsonProperty("rate")]
        public decimal? Rate { get; set; }
    }
}

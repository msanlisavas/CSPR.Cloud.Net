using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Delegate
{
    /// <summary>
    /// Additional data to include with era delegation rewards.
    /// </summary>
    public class EraDelegationRewardsOptionalParameters
    {
        /// <summary>
        /// Include the CSPR rate in this currency identifier.
        /// </summary>
        [JsonProperty("rate")]
        public int? Rate { get; set; }
    }
}

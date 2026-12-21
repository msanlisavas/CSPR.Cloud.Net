using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Filtering.Delegate
{
    /// <summary>
    /// Filters for era delegation rewards.
    /// </summary>
    public class EraDelegationRewardsFilterParameters
    {
        /// <summary>
        /// Validator the stake was delegated to.
        /// </summary>
        [JsonProperty("validator_public_key")]
        public string ValidatorPublicKey { get; set; }

        /// <summary>
        /// First era of the range.
        /// </summary>
        [JsonProperty("from_era_id")]
        public string FromEraId { get; set; }

        /// <summary>
        /// Last era of the range.
        /// </summary>
        [JsonProperty("to_era_id")]
        public string ToEraId { get; set; }
    }
}

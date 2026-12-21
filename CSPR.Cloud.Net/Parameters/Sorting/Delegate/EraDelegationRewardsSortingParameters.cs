using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Delegate
{
    /// <summary>
    /// Sorting for era delegation rewards.
    /// </summary>
    public class EraDelegationRewardsSortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Sort by era.
        /// </summary>
        [JsonProperty("era_id")]
        public bool OrderByEraId { get; set; } = false;
    }
}

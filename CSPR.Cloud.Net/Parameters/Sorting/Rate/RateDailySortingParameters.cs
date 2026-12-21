using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Rate
{
    /// <summary>
    /// Sorting for daily CSPR rates.
    /// </summary>
    public class RateDailySortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Sort by date.
        /// </summary>
        [JsonProperty("tracked_at")]
        public bool OrderByTrackedAt { get; set; } = false;
    }
}

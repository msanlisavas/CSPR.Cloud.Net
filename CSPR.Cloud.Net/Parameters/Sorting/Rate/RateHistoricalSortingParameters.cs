using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Rate
{
    /// <summary>
    /// Base Timestamp Sorting Parameter
    /// <para>For more information, see <see href="https://docs.cspr.cloud/documentation/overview/sorting">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class RateHistoricalSortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Gets or sets a value indicating whether to order by creation date. Set it to true to sort by creation date.
        /// Sent as <c>tracked_at</c>, the name the API sorts by; it ignores <c>created</c>.
        /// </summary>
        [JsonProperty("tracked_at")]
        public bool OrderByCreated { get; set; } = false;

    }
}

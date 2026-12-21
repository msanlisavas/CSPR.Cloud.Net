using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Dapp
{
    /// <summary>
    /// Sorting for the dApp list.
    /// </summary>
    public class DappsSortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Sort by creation time.
        /// </summary>
        [JsonProperty("created_at")]
        public bool OrderByCreatedAt { get; set; } = false;

        /// <summary>
        /// Sort by the number of transactions. Request <c>ActivityNum</c> as well.
        /// </summary>
        [JsonProperty("activity_number")]
        public bool OrderByActivityNumber { get; set; } = false;
    }
}

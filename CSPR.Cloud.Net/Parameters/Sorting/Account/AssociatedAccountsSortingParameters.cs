using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Account
{
    /// <summary>
    /// Sorting for associated accounts.
    /// </summary>
    public class AssociatedAccountsSortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Sort by main purse balance.
        /// </summary>
        [JsonProperty("balance")]
        public bool OrderByBalance { get; set; } = false;
    }
}

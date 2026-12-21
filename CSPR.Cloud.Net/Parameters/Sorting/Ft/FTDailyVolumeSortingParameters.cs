using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Ft
{
    /// <summary>
    /// Sorting for daily token volumes.
    /// </summary>
    public class FTDailyVolumeSortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Sort by date.
        /// </summary>
        [JsonProperty("date")]
        public bool OrderByDate { get; set; } = false;

        /// <summary>
        /// Sort by token contract package hash.
        /// </summary>
        [JsonProperty("token_contract_package_hash")]
        public bool OrderByTokenContractPackageHash { get; set; } = false;
    }
}

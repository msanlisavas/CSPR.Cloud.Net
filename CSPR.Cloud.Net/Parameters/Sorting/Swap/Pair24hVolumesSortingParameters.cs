using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Swap
{
    /// <summary>
    /// Sorting for pair volumes.
    /// </summary>
    public class Pair24hVolumesSortingParameters : TimestampSortingParameters
    {
        /// <summary>
        /// Sort by pair contract package hash.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public bool OrderByContractPackageHash { get; set; } = false;
    }
}

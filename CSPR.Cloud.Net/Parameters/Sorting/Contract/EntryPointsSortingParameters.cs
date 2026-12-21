using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Contract
{
    /// <summary>
    /// Sorting for entry points.
    /// </summary>
    public class EntryPointsSortingParameters : BaseSortingParameters
    {
        /// <summary>
        /// Sort by identifier.
        /// </summary>
        [JsonProperty("id")]
        public bool OrderById { get; set; } = false;

        /// <summary>
        /// Sort by contract hash.
        /// </summary>
        [JsonProperty("contract_hash")]
        public bool OrderByContractHash { get; set; } = false;

        /// <summary>
        /// Sort by contract package hash.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public bool OrderByContractPackageHash { get; set; } = false;

        /// <summary>
        /// Sort by name.
        /// </summary>
        [JsonProperty("name")]
        public bool OrderByName { get; set; } = false;
    }
}

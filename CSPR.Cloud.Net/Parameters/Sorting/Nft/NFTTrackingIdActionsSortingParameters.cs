using CSPR.Cloud.Net.Parameters.Sorting.Abstract;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Sorting.Nft
{
    /// <summary>
    /// Sorting for the actions of an NFT.
    /// </summary>
    public class NFTTrackingIdActionsSortingParameters : TimestampSortingParameters
    {
        /// <summary>
        /// Sort by contract package hash.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public bool OrderByContractPackageHash { get; set; } = false;
    }
}

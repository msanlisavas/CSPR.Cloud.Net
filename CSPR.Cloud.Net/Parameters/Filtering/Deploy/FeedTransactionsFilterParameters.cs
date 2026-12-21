using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Filtering.Deploy
{
    /// <summary>
    /// Filters for account and dApp transaction feeds.
    /// </summary>
    public class FeedTransactionsFilterParameters
    {
        /// <summary>
        /// Contract package hash.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public string ContractPackageHash { get; set; }

        /// <summary>
        /// First block of the range.
        /// </summary>
        [JsonProperty("from_block_height")]
        public ulong? FromBlockHeight { get; set; }

        /// <summary>
        /// Last block of the range.
        /// </summary>
        [JsonProperty("to_block_height")]
        public ulong? ToBlockHeight { get; set; }
    }
}

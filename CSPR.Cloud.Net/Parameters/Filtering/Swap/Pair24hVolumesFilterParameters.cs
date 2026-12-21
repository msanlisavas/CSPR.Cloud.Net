using Newtonsoft.Json;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Parameters.Filtering.Swap
{
    /// <summary>
    /// Filters for pair volumes.
    /// </summary>
    public class Pair24hVolumesFilterParameters
    {
        /// <summary>
        /// Pair contract package hashes. Required by the API.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public List<string> ContractPackageHashes { get; set; } = new List<string>();

        /// <summary>
        /// Currency identifier. Required by the API.
        /// </summary>
        [JsonProperty("currency_id")]
        public string CurrencyId { get; set; }

        /// <summary>
        /// DEX identifiers. Empty includes every DEX.
        /// </summary>
        [JsonProperty("dex_id")]
        public List<string> DexIds { get; set; } = new List<string>();
    }
}

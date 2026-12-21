using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Parameters.Filtering.Ft
{
    /// <summary>
    /// Filters for daily token volumes. The range applies to the list, not to the latest volume.
    /// </summary>
    public class FTDailyVolumeFilterParameters
    {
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

        /// <summary>
        /// Start of the range.
        /// </summary>
        [JsonProperty("from")]
        public DateTime? From { get; set; }

        /// <summary>
        /// End of the range.
        /// </summary>
        [JsonProperty("to")]
        public DateTime? To { get; set; }
    }
}

using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Parameters.Filtering.Rate
{
    /// <summary>
    /// Filters for daily CSPR rates.
    /// </summary>
    public class RateDailyFilterParameters
    {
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

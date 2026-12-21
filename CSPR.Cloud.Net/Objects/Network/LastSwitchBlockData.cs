using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Objects.Network
{
    /// <summary>
    /// The most recent switch block in <see cref="NetworkStateData"/>.
    /// </summary>
    public class LastSwitchBlockData
    {
        /// <summary>
        /// Block time.
        /// </summary>
        [JsonProperty("timestamp")]
        public DateTime? Timestamp { get; set; }
    }
}

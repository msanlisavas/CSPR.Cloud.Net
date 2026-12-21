using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Objects.Network
{
    /// <summary>
    /// Current state of the network as seen by CSPR.cloud.
    /// Named in the CSPR.cloud changelog, not in the endpoint docs; verified against the live API on 2026-12-21.
    /// </summary>
    public class NetworkStateData
    {
        /// <summary>
        /// Casper node build version.
        /// </summary>
        [JsonProperty("build_version")]
        public string BuildVersion { get; set; }

        /// <summary>
        /// When the node last made progress.
        /// </summary>
        [JsonProperty("last_progress")]
        public DateTime? LastProgress { get; set; }

        /// <summary>
        /// The most recent block.
        /// </summary>
        [JsonProperty("last_added_block")]
        public LastAddedBlockData LastAddedBlock { get; set; }

        /// <summary>
        /// The most recent switch block, which closed the previous era.
        /// </summary>
        [JsonProperty("last_switch_block")]
        public LastSwitchBlockData LastSwitchBlock { get; set; }
    }
}

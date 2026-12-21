using Newtonsoft.Json;
using System;

namespace CSPR.Cloud.Net.Objects.Network
{
    /// <summary>
    /// The most recent block in <see cref="NetworkStateData"/>.
    /// </summary>
    public class LastAddedBlockData
    {
        /// <summary>
        /// Global state root hash after the block.
        /// </summary>
        [JsonProperty("state_root_hash")]
        public string StateRootHash { get; set; }

        /// <summary>
        /// Block height.
        /// </summary>
        [JsonProperty("height")]
        public ulong? Height { get; set; }

        /// <summary>
        /// Block time.
        /// </summary>
        [JsonProperty("timestamp")]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Era the block belongs to.
        /// </summary>
        [JsonProperty("era_id")]
        public uint? EraId { get; set; }

        /// <summary>
        /// Gas price in the block.
        /// </summary>
        [JsonProperty("current_gas_price")]
        public uint? CurrentGasPrice { get; set; }
    }
}

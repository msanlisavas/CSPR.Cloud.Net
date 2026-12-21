using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Objects.Swap
{
    /// <summary>
    /// Trading volume of a token pair over the last 24 hours.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/pair-24h-volume">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class Pair24hVolumeData
    {
        /// <summary>
        /// Pair contract package hash.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public string ContractPackageHash { get; set; }

        /// <summary>
        /// Token 0 contract package hash.
        /// </summary>
        [JsonProperty("token0_contract_package_hash")]
        public string Token0ContractPackageHash { get; set; }

        /// <summary>
        /// Token 1 contract package hash.
        /// </summary>
        [JsonProperty("token1_contract_package_hash")]
        public string Token1ContractPackageHash { get; set; }

        /// <summary>
        /// Volume in the requested currency. A string because it carries more decimals than <see cref="decimal"/> can hold.
        /// </summary>
        [JsonProperty("volume")]
        public string Volume { get; set; }

        /// <summary>
        /// Currency <see cref="Volume"/> is expressed in.
        /// </summary>
        [JsonProperty("currency_id")]
        public int? CurrencyId { get; set; }

        /// <summary>
        /// DEXes whose trades are included.
        /// </summary>
        [JsonProperty("dex_ids")]
        public List<int> DexIds { get; set; }

        /// <summary>
        /// Traded amount of token 0 in whole tokens, with the decimals already applied. A string because it carries more decimals than <see cref="decimal"/> can hold.
        /// </summary>
        [JsonProperty("token0_volume")]
        public string Token0Volume { get; set; }

        /// <summary>
        /// Traded amount of token 1 in whole tokens, with the decimals already applied. A string because it carries more decimals than <see cref="decimal"/> can hold.
        /// </summary>
        [JsonProperty("token1_volume")]
        public string Token1Volume { get; set; }

        /// <summary>
        /// Time of the latest swap included.
        /// </summary>
        [JsonProperty("timestamp")]
        public DateTime? Timestamp { get; set; }
    }
}

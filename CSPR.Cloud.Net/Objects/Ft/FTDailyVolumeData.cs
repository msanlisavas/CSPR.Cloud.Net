using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Objects.Ft
{
    /// <summary>
    /// Trading volume of a fungible token on one calendar day.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/fungible-token-daily-volume">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class FTDailyVolumeData
    {
        /// <summary>
        /// Token contract package hash.
        /// </summary>
        [JsonProperty("token_contract_package_hash")]
        public string TokenContractPackageHash { get; set; }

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
        /// Volume in the requested currency. A string because it carries more decimals than <see cref="decimal"/> can hold.
        /// </summary>
        [JsonProperty("volume")]
        public string Volume { get; set; }

        /// <summary>
        /// Volume in whole tokens, with the decimals already applied. A string because it carries more decimals than <see cref="decimal"/> can hold.
        /// </summary>
        [JsonProperty("token_volume")]
        public string TokenVolume { get; set; }

        /// <summary>
        /// The day.
        /// </summary>
        [JsonProperty("date")]
        public DateTime? Date { get; set; }
    }
}

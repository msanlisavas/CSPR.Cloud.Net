using CSPR.Cloud.Net.Objects.Optional;
using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.OptionalParameters.Ft
{
    public class FTDailyDexRateOptionalParameters
    {
        [System.Obsolete("Ignored by the API, which needs a currency and a DEX. Use FtDailyRateOnDex.")]
        [JsonProperty("ft_daily_rate")]
        public int? FtDailyRate { get; set; } = 0;

        /// <summary>
        /// Include the daily rate of the token in a currency on a DEX, returned as <c>FtDailyRate</c>.
        /// </summary>
        [JsonProperty("ft_daily_rate")]
        public CurrencyDexIncluder FtDailyRateOnDex { get; set; }
    }
}

using System;

namespace CSPR.Cloud.Net.Objects.Optional
{
    /// <summary>
    /// The arguments of an includer that needs both a currency and a DEX, such as
    /// <c>ft_rate(currency_id,dex_id)</c>. The API answers without the rate, and without an error,
    /// when either argument is missing.
    /// </summary>
    public class CurrencyDexIncluder
    {
        /// <param name="currencyId">Currency identifier, see <c>Rate.GetCurrenciesAsync</c>.</param>
        /// <param name="dexId">DEX identifier, see <c>Dex.GetDexesAsync</c>.</param>
        public CurrencyDexIncluder(int currencyId, int dexId)
        {
            if (currencyId < 1) throw new ArgumentOutOfRangeException(nameof(currencyId));
            if (dexId < 1) throw new ArgumentOutOfRangeException(nameof(dexId));
            CurrencyId = currencyId;
            DexId = dexId;
        }

        /// <summary>Currency identifier.</summary>
        public int CurrencyId { get; }

        /// <summary>DEX identifier.</summary>
        public int DexId { get; }
    }
}

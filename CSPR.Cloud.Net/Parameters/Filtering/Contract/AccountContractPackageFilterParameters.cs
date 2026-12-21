using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Filtering.Contract
{
    /// <summary>
    /// Filters for the contract packages of an account.
    /// </summary>
    public class AccountContractPackageFilterParameters
    {
        /// <summary>
        /// Only packages flagged, or not flagged, as suspicious. Null returns both.
        /// </summary>
        [JsonProperty("is_suspicious")]
        public bool? IsSuspicious { get; set; }
    }
}

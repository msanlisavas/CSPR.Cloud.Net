using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Filtering.Dapp
{
    /// <summary>
    /// Filters for the dApp list.
    /// </summary>
    public class DappsFilterParameters
    {
        /// <summary>
        /// Free-text search by dApp name or website URL. The API accepts 3 to 256 characters.
        /// </summary>
        [JsonProperty("search")]
        public string Search { get; set; }
    }
}

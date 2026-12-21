using Newtonsoft.Json;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Parameters.Filtering.Account
{
    /// <summary>
    /// Represents filtering parameters
    /// <para>For more information, see <see href="https://docs.cspr.cloud/documentation/overview/filtering">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class AccountInfosFilterParameters
    {
        /// <summary>
        /// List of account hashes
        /// </summary>
        [JsonProperty("account_hash")]
        public List<string> AccountHashes { get; set; } // Comma-seperated list of account hashes

        /// <summary>
        /// Free-text search by account info URL, owner name or owner website. The API accepts 3 to 256 characters.
        /// </summary>
        [JsonProperty("search")]
        public string Search { get; set; }
    }
}

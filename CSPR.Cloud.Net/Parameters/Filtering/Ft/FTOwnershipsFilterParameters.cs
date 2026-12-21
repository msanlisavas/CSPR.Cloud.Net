using CSPR.Cloud.Net.Enums;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Parameters.Filtering.Ft
{
    /// <summary>
    /// Filters for token ownerships across owners and tokens.
    /// </summary>
    public class FTOwnershipsFilterParameters
    {
        /// <summary>
        /// Owner account hash or contract package hash.
        /// </summary>
        [JsonProperty("owner_hash")]
        public string OwnerHash { get; set; }

        /// <summary>
        /// Owner type.
        /// </summary>
        [JsonProperty("owner_type")]
        public OwnerType? OwnerType { get; set; }

        /// <summary>
        /// Token contract package hashes.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public List<string> ContractPackageHashes { get; set; } = new List<string>();
    }
}

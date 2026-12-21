using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Parameters.Filtering.Contract
{
    /// <summary>
    /// Filters for entry points. The API requires <see cref="ContractPackageHash"/> or <see cref="ContractHash"/>.
    /// </summary>
    public class EntryPointsFilterParameters
    {
        /// <summary>
        /// Contract package hash.
        /// </summary>
        [JsonProperty("contract_package_hash")]
        public string ContractPackageHash { get; set; }

        /// <summary>
        /// Contract hash.
        /// </summary>
        [JsonProperty("contract_hash")]
        public string ContractHash { get; set; }

        /// <summary>
        /// Entry point name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}

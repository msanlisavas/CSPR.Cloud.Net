using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CSPR.Cloud.Net.Objects.AwaitingDeploy
{
    public class CreateAwaitingDeployRequest
    {
        /// <summary>
        /// The raw legacy deploy, with or without an enclosing <c>deploy</c> property.
        /// </summary>
        [JsonProperty("deploy")]
        public JObject Deploy { get; set; }
    }
}

using Newtonsoft.Json;

namespace CSPR.Cloud.Net.Objects.Nft
{
    /// <summary>
    /// A preparation status of NFT preview images.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/non-fungible-token/get-token-preview-images-preparation-statuses">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class NFTPreviewImagesPreparationStatusData
    {
        /// <summary>
        /// Identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}

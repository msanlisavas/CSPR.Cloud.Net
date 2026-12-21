using Newtonsoft.Json;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Objects.Nft
{
    /// <summary>
    /// Original media of an NFT and its preview images.
    /// <para>For more information, see <see href="https://docs.cspr.cloud/rest-api/non-fungible-token#nft-media">CSPR.Cloud API documentation</see>.</para>
    /// </summary>
    public class NFTMediaData
    {
        /// <summary>
        /// Original media URI resolved from the NFT metadata. The file stays with the NFT project.
        /// </summary>
        [JsonProperty("uri")]
        public string Uri { get; set; }

        /// <summary>
        /// Detected MIME type.
        /// </summary>
        [JsonProperty("content_type")]
        public string ContentType { get; set; }

        /// <summary>
        /// Preview image URLs by preview type, e.g. <c>icon</c> and <c>medium</c>. Empty for media that is not an image.
        /// </summary>
        [JsonProperty("preview_images_uri")]
        public Dictionary<string, string> PreviewImagesUri { get; set; }
    }
}

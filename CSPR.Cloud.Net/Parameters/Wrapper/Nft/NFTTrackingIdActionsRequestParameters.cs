using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Nft;
using CSPR.Cloud.Net.Parameters.Sorting.Nft;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Nft
{
    /// <summary>
    /// Request parameters for the actions of an NFT found by its tracking identifier.
    /// </summary>
    public class NFTTrackingIdActionsRequestParameters : Paginated
    {
        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public NFTTrackingIdActionsSortingParameters SortingParameters { get; set; }

        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public NFTContractPackageTokenActionsOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public NFTTrackingIdActionsRequestParameters()
        {
            SortingParameters = new NFTTrackingIdActionsSortingParameters();
            OptionalParameters = new NFTContractPackageTokenActionsOptionalParameters();
        }
    }
}

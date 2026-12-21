using CSPR.Cloud.Net.Parameters.Filtering.Ft;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Ft;
using CSPR.Cloud.Net.Parameters.Sorting.Ft;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Ft
{
    /// <summary>
    /// Request parameters for token ownerships across owners and tokens.
    /// </summary>
    public class FTOwnershipsRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public FTOwnershipsFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public FTOwnershipSortingParameters SortingParameters { get; set; }

        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public FTOwnershipsOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public FTOwnershipsRequestParameters()
        {
            FilterParameters = new FTOwnershipsFilterParameters();
            SortingParameters = new FTOwnershipSortingParameters();
            OptionalParameters = new FTOwnershipsOptionalParameters();
        }
    }
}

using CSPR.Cloud.Net.Parameters.Filtering.Contract;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.Sorting.Contract;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Contract
{
    /// <summary>
    /// Request parameters for the entry point search.
    /// </summary>
    public class EntryPointsRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public EntryPointsFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public EntryPointsSortingParameters SortingParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public EntryPointsRequestParameters()
        {
            FilterParameters = new EntryPointsFilterParameters();
            SortingParameters = new EntryPointsSortingParameters();
        }
    }
}

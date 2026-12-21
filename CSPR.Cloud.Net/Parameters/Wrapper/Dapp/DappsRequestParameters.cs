using CSPR.Cloud.Net.Parameters.Filtering.Dapp;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Dapp;
using CSPR.Cloud.Net.Parameters.Sorting.Dapp;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Dapp
{
    /// <summary>
    /// Request parameters for the dApp list.
    /// </summary>
    public class DappsRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public DappsFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public DappsSortingParameters SortingParameters { get; set; }

        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public DappOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public DappsRequestParameters()
        {
            FilterParameters = new DappsFilterParameters();
            SortingParameters = new DappsSortingParameters();
            OptionalParameters = new DappOptionalParameters();
        }
    }
}

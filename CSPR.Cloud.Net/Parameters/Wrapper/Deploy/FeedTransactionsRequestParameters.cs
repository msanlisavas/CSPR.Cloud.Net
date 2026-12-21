using CSPR.Cloud.Net.Parameters.Filtering.Deploy;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Deploy;
using CSPR.Cloud.Net.Parameters.Sorting.Deploy;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Deploy
{
    /// <summary>
    /// Request parameters for account and dApp transaction feeds.
    /// </summary>
    public class FeedTransactionsRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public FeedTransactionsFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public DeploysSortingParameters SortingParameters { get; set; }

        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public DeployOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public FeedTransactionsRequestParameters()
        {
            FilterParameters = new FeedTransactionsFilterParameters();
            SortingParameters = new DeploysSortingParameters();
            OptionalParameters = new DeployOptionalParameters();
        }
    }
}

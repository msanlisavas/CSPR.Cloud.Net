using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Account;
using CSPR.Cloud.Net.Parameters.Sorting.Account;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Accounts
{
    /// <summary>
    /// Request parameters for associated accounts.
    /// </summary>
    public class AssociatedAccountsRequestParameters : Paginated
    {
        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public AssociatedAccountsSortingParameters SortingParameters { get; set; }

        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public AssociatedAccountsOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public AssociatedAccountsRequestParameters()
        {
            SortingParameters = new AssociatedAccountsSortingParameters();
            OptionalParameters = new AssociatedAccountsOptionalParameters();
        }
    }
}

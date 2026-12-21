using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.Sorting.Contract;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Contract
{
    /// <summary>
    /// Request parameters for the entry points of one contract.
    /// </summary>
    public class ContractEntryPointsRequestParameters : Paginated
    {
        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public EntryPointsSortingParameters SortingParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public ContractEntryPointsRequestParameters()
        {
            SortingParameters = new EntryPointsSortingParameters();
        }
    }
}

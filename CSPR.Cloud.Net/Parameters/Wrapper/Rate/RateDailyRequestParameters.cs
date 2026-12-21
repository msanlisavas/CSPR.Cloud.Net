using CSPR.Cloud.Net.Parameters.Filtering.Rate;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.Sorting.Rate;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Rate
{
    /// <summary>
    /// Request parameters for daily CSPR rates.
    /// </summary>
    public class RateDailyRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public RateDailyFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public RateDailySortingParameters SortingParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public RateDailyRequestParameters()
        {
            FilterParameters = new RateDailyFilterParameters();
            SortingParameters = new RateDailySortingParameters();
        }
    }
}

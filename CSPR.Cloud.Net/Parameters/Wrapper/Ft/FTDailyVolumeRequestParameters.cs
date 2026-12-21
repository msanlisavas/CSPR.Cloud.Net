using CSPR.Cloud.Net.Parameters.Filtering.Ft;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.Sorting.Ft;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Ft
{
    /// <summary>
    /// Request parameters for daily token volumes.
    /// </summary>
    public class FTDailyVolumeRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public FTDailyVolumeFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public FTDailyVolumeSortingParameters SortingParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public FTDailyVolumeRequestParameters()
        {
            FilterParameters = new FTDailyVolumeFilterParameters();
            SortingParameters = new FTDailyVolumeSortingParameters();
        }
    }
}

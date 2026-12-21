using CSPR.Cloud.Net.Parameters.Filtering.Swap;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.Sorting.Swap;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Swap
{
    /// <summary>
    /// Request parameters for pair volumes.
    /// </summary>
    public class Pair24hVolumesRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public Pair24hVolumesFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public Pair24hVolumesSortingParameters SortingParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public Pair24hVolumesRequestParameters()
        {
            FilterParameters = new Pair24hVolumesFilterParameters();
            SortingParameters = new Pair24hVolumesSortingParameters();
        }
    }
}

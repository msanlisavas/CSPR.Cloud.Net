using CSPR.Cloud.Net.Parameters.Filtering.Delegate;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Delegate;
using CSPR.Cloud.Net.Parameters.Sorting.Delegate;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Delegate
{
    /// <summary>
    /// Request parameters for era delegation rewards.
    /// </summary>
    public class EraDelegationRewardsRequestParameters : Paginated
    {
        /// <summary>
        /// Filters for the request.
        /// </summary>
        public EraDelegationRewardsFilterParameters FilterParameters { get; set; }

        /// <summary>
        /// Sorting for the request.
        /// </summary>
        public EraDelegationRewardsSortingParameters SortingParameters { get; set; }

        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public EraDelegationRewardsOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public EraDelegationRewardsRequestParameters()
        {
            FilterParameters = new EraDelegationRewardsFilterParameters();
            SortingParameters = new EraDelegationRewardsSortingParameters();
            OptionalParameters = new EraDelegationRewardsOptionalParameters();
        }
    }
}

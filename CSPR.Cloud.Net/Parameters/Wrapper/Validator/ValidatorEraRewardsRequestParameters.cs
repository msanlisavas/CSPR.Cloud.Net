using CSPR.Cloud.Net.Parameters.Filtering.Validator;
using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Validator;
using CSPR.Cloud.Net.Parameters.Sorting.Validator;

namespace CSPR.Cloud.Net.Parameters.Wrapper.Validator
{
    public class ValidatorEraRewardsRequestParameters : Paginated
    {
        public ValidatorRewardsSortingParameters SortingParameters { get; set; }
        public ValidatorRewardsOptionalParameters OptionalParameters { get; set; }

        /// <summary>
        /// Era-range filter (v2.4.0+).
        /// </summary>
        [System.Obsolete("Ignored by the API, which returns every era. Page through the rewards, or use ValidatorRewardsRequestParameters, whose era range works.")]
        public ValidatorRewardsFilterParameters FilterParameters { get; set; }

        public ValidatorEraRewardsRequestParameters()
        {
            SortingParameters = new ValidatorRewardsSortingParameters();
            OptionalParameters = new ValidatorRewardsOptionalParameters();
#pragma warning disable CS0618
            FilterParameters = new ValidatorRewardsFilterParameters();
#pragma warning restore CS0618
        }
    }
}

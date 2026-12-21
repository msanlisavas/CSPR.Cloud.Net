using CSPR.Cloud.Net.Parameters.General;
using CSPR.Cloud.Net.Parameters.OptionalParameters.CsprName;

namespace CSPR.Cloud.Net.Parameters.Wrapper.CsprName
{
    /// <summary>
    /// Request parameters for the CSPR.names of an account.
    /// </summary>
    public class AccountCsprNameResolutionsRequestParameters : Paginated
    {
        /// <summary>
        /// Additional data to include in the response.
        /// </summary>
        public CsprNameResolutionOptionalParameters OptionalParameters { get; set; }

        /// <summary>Creates the request with no filters, sorting or includers set.</summary>
        public AccountCsprNameResolutionsRequestParameters()
        {
            OptionalParameters = new CsprNameResolutionOptionalParameters();
        }
    }
}

using CSPR.Cloud.Net.Helpers;
using CSPR.Cloud.Net.Objects.Filter;
using CSPR.Cloud.Net.Objects.Optional;
using CSPR.Cloud.Net.Objects.Pagination;
using CSPR.Cloud.Net.Objects.Sorting;
using CSPR.Cloud.Net.Parameters.Filtering.Ft;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Account;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Block;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Contract;
using CSPR.Cloud.Net.Parameters.OptionalParameters.CsprName;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Dapp;
using CSPR.Cloud.Net.Parameters.Wrapper.Accounts;
using CSPR.Cloud.Net.Parameters.Wrapper.Bidder;
using CSPR.Cloud.Net.Parameters.Wrapper.Block;
using CSPR.Cloud.Net.Parameters.Wrapper.CentralizedAccountInfo;
using CSPR.Cloud.Net.Parameters.Wrapper.Contract;
using CSPR.Cloud.Net.Parameters.Wrapper.CsprName;
using CSPR.Cloud.Net.Parameters.Wrapper.Dapp;
using CSPR.Cloud.Net.Parameters.Wrapper.Delegate;
using CSPR.Cloud.Net.Parameters.Wrapper.Deploy;
using CSPR.Cloud.Net.Parameters.Wrapper.Ft;
using CSPR.Cloud.Net.Parameters.Wrapper.Nft;
using CSPR.Cloud.Net.Parameters.Wrapper.Rate;
using CSPR.Cloud.Net.Parameters.Wrapper.Swap;
using CSPR.Cloud.Net.Parameters.Wrapper.Transfer;
using CSPR.Cloud.Net.Parameters.Wrapper.Validator;
using System;
using System.Collections.Generic;

namespace CSPR.Cloud.Net.Clients.Api
{
    public static class Endpoints
    {
        public static class BaseUrls
        {
            public static string Mainnet { get; } = "https://api.cspr.cloud";
            public static string Testnet { get; } = "https://api.testnet.cspr.cloud";
            public static string GetAccount { get; } = "/accounts/";
            public static string GetAccounts { get; } = "/accounts";
            public static string GetAccountInfo { get; } = "/account-info/{0}";
            public static string GetAccountInfos { get; } = "/account-info";
            public static string GetBlock { get; } = "/blocks/";
            public static string GetBlocks { get; } = "/blocks";
            public static string GetValidatorBlocks { get; } = "/validators/{0}/blocks";
            public static string GetBidder { get; } = "/bidders/";
            public static string GetBidders { get; } = "/bidders";
            public static string GetCentralizedAccountInfo { get; } = "/centralized-account-info/";
            public static string GetCentralizedAccounts { get; } = "/centralized-account-info";
            public static string GetContract { get; } = "/contracts/";
            public static string GetContracts { get; } = "/contracts";
            public static string GetContractsByContractPackage { get; } = "/contract-packages/{0}/contracts";
            public static string GetContractTypes { get; } = "/contract-types";
            public static string GetContractEntryPoints { get; } = "/contracts/{0}/entry-points";
            public static string GetContractEntryPointCosts { get; } = "/contracts/{0}/entry-points/{1}/costs";
            public static string GetContractPackage { get; } = "/contract-packages/";
            public static string GetContractPackages { get; } = "/contract-packages";
            public static string GetAccountContractPackages { get; } = "/accounts/{0}/contract-packages";
            public static string GetAccountDelegations { get; } = "/accounts/{0}/delegations";
            public static string GetAccountUndelegations { get; } = "/accounts/{0}/undelegations";
            public static string GetValidatorDelegations { get; } = "/validators/{0}/delegations";
            public static string GetAccountDelegatorRewards { get; } = "/accounts/{0}/delegation-rewards";
            public static string GetTotalAccountDelegationRewards { get; } = "/accounts/{0}/total-delegation-rewards";
            public static string GetTotalValidatorDelegatorsRewards { get; } = "/validators/{0}/total-delegator-rewards";
            public static string GetDeploy { get; } = "/deploys/{0}";
            public static string GetDeploys { get; } = "/deploys";
            public static string GetAccountDeploys { get; } = "/accounts/{0}/deploys";
            public static string GetBlockDeploys { get; } = "/blocks/{0}/deploys";
            public static string GetDeployExecutionTypes { get; } = "/deploy-execution-types";
            public static string GetFungibleTokenActions { get; } = "/ft-token-actions";
            public static string GetAccountFungibleTokenActions { get; } = "/accounts/{0}/ft-token-actions";
            public static string GetContractPackageFungibleTokenActions { get; } = "/contract-packages/{0}/ft-token-actions";
            public static string GetAccountFungibleTokenOwnership { get; } = "/accounts/{0}/ft-token-ownership";
            public static string GetContractPackageFungibleTokenOwnership { get; } = "/contract-packages/{0}/ft-token-ownership";
            public static string GetNFT { get; } = "/contract-packages/{0}/nft-tokens/{1}";
            public static string GetNFTs { get; } = "/nft-tokens";
            public static string GetAccountNFTs { get; } = "/accounts/{0}/nft-tokens";
            public static string GetContractPackageNFTs { get; } = "/contract-packages/{0}/nft-tokens";
            public static string GetNFTStandards { get; } = "/nft-token-standards";
            public static string GetOffchainNFTMetadataStatuses { get; } = "/nft-token-offchain-metadata-statuses";
            public static string GetContractPackageNFTActionsForAToken { get; } = "/contract-packages/{0}/nft-tokens/{1}/nft-token-actions";
            public static string GetAccountNFTActions { get; } = "/accounts/{0}/nft-token-actions";
            public static string GetContractPackageNFTActions { get; } = "/contract-packages/{0}/nft-token-actions";
            public static string GetNFTTokenActionTypes { get; } = "/nft-token-action-types";
            public static string GetContractPackageNFTOwnership { get; } = "/contract-packages/{0}/nft-token-ownership";
            public static string GetAccountNFTOwnership { get; } = "/accounts/{0}/nft-token-ownership";
            public static string GetCurrentCurrencyRate { get; } = "/rates/{0}/latest";
            public static string GetHistoricalCurrencyRates { get; } = "/currencies/{0}/rates";
            public static string GetCurrencies { get; } = "/currencies";
            public static string GetSupply { get; } = "/supply";
            public static string GetAccountTransfers { get; } = "/accounts/{0}/transfers";
            public static string GetDeployTransfers { get; } = "/deploys/{0}/transfers";
            public static string GetValidator { get; } = "/validators/{0}";
            public static string GetValidators { get; } = "/validators";
            public static string GetHistoricalValidatorPerformance { get; } = "/validators/{0}/relative-performances";
            public static string GetHistoricalValidatorAveragePerformance { get; } = "/validators/{0}/relative-average-performances";
            public static string GetHistoricalValidatorsAveragePerformance { get; } = "/relative-average-validator-performances";
            public static string GetValidatorRewards { get; } = "/validators/{0}/rewards";
            public static string GetValidatorTotalRewards { get; } = "/validators/{0}/total-rewards";
            public static string GetAuctionMetrics { get; } = "/auction-metrics";

            // DEX
            public static string GetDexes { get; } = "/dexes";

            // FT Action Types
            public static string GetFTTokenActionTypes { get; } = "/ft-token-action-types";

            // CSPR.name Resolution
            public static string GetCsprNameResolution { get; } = "/cspr-name-resolutions/{0}";

            // Purse endpoints
            public static string GetPurseTransfers { get; } = "/purse-urefs/{0}/transfers";
            public static string GetPurseDelegations { get; } = "/purse-urefs/{0}/delegations";
            public static string GetPurseDelegationRewards { get; } = "/purse-urefs/{0}/delegation-rewards";
            public static string GetTotalPurseDelegationRewards { get; } = "/purse-urefs/{0}/total-delegation-rewards";

            // Validator Era Rewards
            public static string GetValidatorEraRewards { get; } = "/validators/{0}/era-rewards";

            // FT Rates
            public static string GetFTRateLatest { get; } = "/ft/{0}/rates/latest";
            public static string GetFTRates { get; } = "/ft/{0}/rates";
            public static string GetFTDailyRateLatest { get; } = "/ft/{0}/daily-rates/latest";
            public static string GetFTDailyRates { get; } = "/ft/{0}/daily-rates";
            public static string GetFTDexRateLatest { get; } = "/ft/{0}/dex-rates/latest";
            public static string GetFTDexRates { get; } = "/ft/{0}/dex-rates";
            public static string GetFTDailyDexRateLatest { get; } = "/ft/{0}/daily-dex-rates/latest";
            public static string GetFTDailyDexRates { get; } = "/ft/{0}/daily-dex-rates";

            // Swap
            public static string GetSwaps { get; } = "/swaps";

            // Awaiting Deploy
            public static string CreateAwaitingDeploy { get; } = "/awaiting-deploys";
            public static string AddAwaitingDeployApprovals { get; } = "/awaiting-deploys/{0}/approvals";
            public static string GetAwaitingDeploy { get; } = "/awaiting-deploys/{0}";

            // Added in v4.4.0 (CSPR.cloud API 2.15)
            public static string GetDapps { get; } = "/dapps";
            public static string GetDapp { get; } = "/dapps/{0}";
            public static string GetDappFeedTransactions { get; } = "/dapps/{0}/feed-transactions";
            public static string GetNetworkState { get; } = "/network-state";
            public static string GetAssociatedAccounts { get; } = "/accounts/{0}/associated-to-accounts";
            public static string GetEntryPoints { get; } = "/contract-entry-points";
            public static string GetAccountCsprNameResolutions { get; } = "/accounts/{0}/cspr-name-resolutions";
            public static string GetDailyCurrencyRates { get; } = "/currencies/{0}/daily-rates";
            public static string GetAccountEraDelegationRewards { get; } = "/accounts/{0}/era-delegation-rewards";
            public static string GetPurseEraDelegationRewards { get; } = "/purse-urefs/{0}/era-delegation-rewards";
            public static string GetTransactionRuntimeTypes { get; } = "/transaction-runtime-types";
            public static string GetAccountFeedTransactions { get; } = "/accounts/{0}/feed-transactions";
            public static string GetFTOwnerships { get; } = "/ft-token-ownerships";
            public static string GetFTDailyVolumes { get; } = "/ft/{0}/daily-volumes";
            public static string GetFTDailyVolumeLatest { get; } = "/ft/{0}/daily-volumes/latest";
            public static string GetNFTActionsByTrackingId { get; } = "/nft-tokens/{0}/nft-token-actions";
            public static string GetNFTPreviewImagesPreparationStatuses { get; } = "/nft-token-preview-images-preparation-statuses";
            public static string GetPair24hVolumes { get; } = "/pair-24h-volumes";
            public static string CreateAwaitingTransaction { get; } = "/awaiting-transactions";
            public static string AddAwaitingTransactionApprovals { get; } = "/awaiting-transactions/{0}/approvals";
            public static string GetAwaitingTransaction { get; } = "/awaiting-transactions/{0}";

            // Streaming (WebSocket) Base URLs
            public static string StreamingMainnet { get; } = "wss://streaming.cspr.cloud";
            public static string StreamingTestnet { get; } = "wss://streaming.testnet.cspr.cloud";

            // x402 Facilitator Base URL — one host serves every network; the CAIP-2 network id
            // travels inside the payment objects.
            public static string X402Facilitator { get; } = "https://x402-facilitator.cspr.cloud";

            // Streaming channels
            public static string StreamAccountBalances { get; } = "/account-balances";
            public static string StreamBlocks { get; } = "/blocks";
            public static string StreamContracts { get; } = "/contracts";
            public static string StreamContractPackages { get; } = "/contract-packages";
            public static string StreamContractEvents { get; } = "/contract-events";
            public static string StreamDeploys { get; } = "/deploys";
            public static string StreamFTTokenActions { get; } = "/ft-token-actions";
            public static string StreamNFTTokens { get; } = "/nft-tokens";
            public static string StreamNFTTokenActions { get; } = "/nft-token-actions";
            public static string StreamTransfers { get; } = "/transfers";
        }
        public static string FormatUrlWithParameter(string baseUrl, string urlTemplate, params object[] parameters)
        {
            var formattedPath = string.Format(urlTemplate, parameters);
            return $"{baseUrl}{formattedPath}";
        }
        private static string AppendQuery
            (
            string url,
            List<FilteringCriterion> filteringCriteria = null,
            List<SortingParameter> sortingParameters = null,
            List<OptionalInclusion> optionalParameters = null,
            PaginationParameters paginationParameters = null
            )
        {
            var queryString = CasperHelpers.BuildQueryString(optionalParameters, sortingParameters, filteringCriteria, paginationParameters);
            return string.IsNullOrEmpty(queryString) ? url : $"{url}?{queryString}";
        }
        public static class Account
        {
            public static string GetAccount(string baseUrl, string publicKey, AccountsOptionalParameters optParameters = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetAccount}{publicKey}";

                if (optParameters != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(optParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                         optionalParameters: optionalParameters
                        );

                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }




                return url;
            }
            public static string GetAccounts(string baseUrl, AccountsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetAccounts}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    if (requestParams.SortingParameters.OrderByBalance && requestParams.SortingParameters.OrderByTotalBalance)
                    {
                        throw new InvalidOperationException("Both OrderByBalance and OrderByTotalBalance cannot be true at the same time. Choose only one to sort.");
                    }
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);

                    var queryString = CasperHelpers.BuildQueryString
                        (
                            optionalParameters: optionalParameters,
                            sortingParameters: sortingParameters,
                            filteringCriteria: filterParameters,
                            paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }



                return url;
            }
            public static string GetAccountInfo(string baseUrl, string accountHash)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountInfo, accountHash);
                return url;
            }
            public static string GetAccountInfos(string baseUrl, AccountInfosRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetAccountInfos}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

            public static string GetAssociatedAccounts(string baseUrl, string accountIdentifier, AssociatedAccountsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAssociatedAccounts, accountIdentifier);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetAccountInfosByAccountHashes(string baseUrl, int pageNumber, int pageSize)
            {
                return AppendQuery($"{baseUrl}{BaseUrls.GetAccountInfos}",
                    paginationParameters: CasperHelpers.CreatePaginationParameters(pageNumber, pageSize));
            }
        }
        public static class Auction
        {
            public static string GetAuctionMetrics(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetAuctionMetrics}";
                return url;
            }
        }
        public static class Block
        {
            public static string GetBlock(string baseUrl, string blockIdentifier, BlockOptionalParameters parameters = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetBlock}{blockIdentifier}";
                if (parameters != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(parameters);
                    var queryString = CasperHelpers.BuildQueryString(optionalParameters: optionalParameters);
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }

                }
                return url;
            }
            public static string GetBlocks(string baseUrl, BlockRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetBlocks}";

                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.Sorting);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);

                    var queryString = CasperHelpers.BuildQueryString
                        (
                         optionalParameters: optionalParameters,
                         sortingParameters: sortingParameters,
                         filteringCriteria: filterParameters,
                         paginationParameters: paginationParameters
                        );

                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetValidatorBlocks(string baseUrl, string validatorPublicKey, BlockRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetValidatorBlocks, validatorPublicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.Sorting);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);

                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );

                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

        }
        public static class Bidder
        {
            public static string GetBidder(string baseUrl, string publicKey, BidderRequestParameters requestParams)
            {
                var url = $"{baseUrl}{BaseUrls.GetBidder}{publicKey}";
                if (requestParams != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetBidders(string baseUrl, BiddersRequestParameters requestParams)
            {
                var url = $"{baseUrl}{BaseUrls.GetBidders}";
                if (requestParams != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters,
                        paginationParameters: paginationParameters,
                        sortingParameters: sortingParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
        }
        public static class CentralizedAccountInfo
        {
            public static string GetCentralizedAccountInfo(string baseUrl, string accountHash)
            {
                var url = $"{baseUrl}{BaseUrls.GetCentralizedAccountInfo}{accountHash}";
                return url;
            }
            public static string GetCentralizedInfos(string baseUrl, CentralizedAccountInfoRequestParameters requestParams)
            {
                var url = $"{baseUrl}{BaseUrls.GetCentralizedAccounts}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
        }
        public static class Contract
        {
            public static string GetContract(string baseUrl, string contractHash, ContractRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetContract}{contractHash}";
                if (requestParams != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContracts(string baseUrl, ContractsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetContracts}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContractsByContractPackage(string baseUrl, string contractPackageHash, ByContractRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractsByContractPackage, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContractTypes(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetContractTypes}";
                return url;
            }
            public static string GetContractEntryPoints(string baseUrl, string contractHash)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractEntryPoints, contractHash);
                return url;
            }
            public static string GetContractEntryPointCosts(string baseUrl, string contractHash, string entryPoint)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractEntryPointCosts, contractHash, entryPoint);
                return url;
            }
            public static string GetContractPackage(string baseUrl, string contractPackageHash)
            {
                var url = $"{baseUrl}{BaseUrls.GetContractPackage}{contractPackageHash}";
                return url;
            }
            public static string GetContractPackages(string baseUrl, ContractPackageRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetContractPackages}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountContractPackages(string baseUrl, string publicKey, AccountContractPackageRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountContractPackages, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

            public static string GetEntryPoints(string baseUrl, EntryPointsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetEntryPoints}";
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetContractEntryPoints(string baseUrl, string contractHash, ContractEntryPointsRequestParameters requestParams)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractEntryPoints, contractHash);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetContractPackage(string baseUrl, string contractPackageHash, ContractPackageOptionalParameters requestParams)
            {
                var url = $"{baseUrl}{BaseUrls.GetContractPackage}{contractPackageHash}";
                if (requestParams == null) return url;
                return AppendQuery(url,
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams));
            }
        }
        public static class Delegate
        {
            public static string GetAccountDelegations(string baseUrl, string publicKey, DelegationRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountDelegations, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountUndelegations(string baseUrl, string publicKey, DelegationRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountUndelegations, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetValidatorDelegations(string baseUrl, string publicKey, DelegationRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetValidatorDelegations, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountDelegatorRewards(string baseUrl, string publicKey, AccountDelegatorRewardRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountDelegatorRewards, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetTotalAccountDelegationRewards(string baseUrl, string publicKey)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetTotalAccountDelegationRewards, publicKey);
                return url;
            }
            public static string GetTotalValidatorDelegatorsRewards(string baseUrl, string publicKey)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetTotalValidatorDelegatorsRewards, publicKey);
                return url;
            }
            public static string GetPurseDelegations(string baseUrl, string purseUref, DelegationRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetPurseDelegations, purseUref);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetPurseDelegationRewards(string baseUrl, string purseUref, AccountDelegatorRewardRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetPurseDelegationRewards, purseUref);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetTotalPurseDelegationRewards(string baseUrl, string purseUref)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetTotalPurseDelegationRewards, purseUref);
                return url;
            }

            public static string GetAccountEraDelegationRewards(string baseUrl, string publicKey, EraDelegationRewardsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountEraDelegationRewards, publicKey);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetPurseEraDelegationRewards(string baseUrl, string purseUref, EraDelegationRewardsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetPurseEraDelegationRewards, purseUref);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
        }
        public static class Deploy
        {
            public static string GetDeploy(string baseUrl, string deployHash, DeployRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetDeploy, deployHash);
                if (requestParams != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetDeploys(string baseUrl, DeploysRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetDeploys}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountDeploys(string baseUrl, string publicKey, AccountDeploysRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountDeploys, publicKey);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;


            }
            public static string GetBlockDeploys(string baseUrl, string blockIdentifier, BlockDeploysRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetBlockDeploys, blockIdentifier);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;

            }
            public static string GetDeployExecutionTypes(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetDeployExecutionTypes}";
                return url;
            }

            public static string GetTransactionRuntimeTypes(string baseUrl)
            {
                return $"{baseUrl}{BaseUrls.GetTransactionRuntimeTypes}";
            }
            public static string GetAccountFeedTransactions(string baseUrl, string accountIdentifier, FeedTransactionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountFeedTransactions, accountIdentifier);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
        }
        public static class FT
        {
            public static string GetFungibleTokenActions(string baseUrl, FTActionRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetFungibleTokenActions}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountFungibleTokenActions(string baseUrl, string accountIdentifier, FTAccountActionRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountFungibleTokenActions, accountIdentifier);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContractPackageFungibleTokenActions(string baseUrl, string contractPackageHash, FTContractPackageActionRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractPackageFungibleTokenActions, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountFungibleTokenOwnership(string baseUrl, string accountIdentifier, FTAccountOwnershipRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountFungibleTokenOwnership, accountIdentifier);
                if (requestParams != null)
                {
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContractPackageFungibleTokenOwnership(string baseUrl, string contractPackageHash, FTContractPackageOwnershipRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractPackageFungibleTokenOwnership, contractPackageHash);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTTokenActionTypes(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetFTTokenActionTypes}";
                return url;
            }
            public static string GetFTRateLatest(string baseUrl, string contractPackageHash, FTRateFilterParameters filterParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTRateLatest, contractPackageHash);
                if (filterParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(filterParams);
                    var queryString = CasperHelpers.BuildQueryString(filteringCriteria: filterParameters);
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTRates(string baseUrl, string contractPackageHash, FTRateRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTRates, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTDailyRateLatest(string baseUrl, string contractPackageHash, FTRateFilterParameters filterParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDailyRateLatest, contractPackageHash);
                if (filterParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(filterParams);
                    var queryString = CasperHelpers.BuildQueryString(filteringCriteria: filterParameters);
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTDailyRates(string baseUrl, string contractPackageHash, FTDailyRateRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDailyRates, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTDexRateLatest(string baseUrl, string contractPackageHash, FTDexRateFilterParameters filterParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDexRateLatest, contractPackageHash);
                if (filterParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(filterParams);
                    var queryString = CasperHelpers.BuildQueryString(filteringCriteria: filterParameters);
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTDexRates(string baseUrl, string contractPackageHash, FTDexRateRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDexRates, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTDailyDexRateLatest(string baseUrl, string contractPackageHash, FTDexRateFilterParameters filterParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDailyDexRateLatest, contractPackageHash);
                if (filterParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(filterParams);
                    var queryString = CasperHelpers.BuildQueryString(filteringCriteria: filterParameters);
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetFTDailyDexRates(string baseUrl, string contractPackageHash, FTDailyDexRateRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDailyDexRates, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

            public static string GetFTOwnerships(string baseUrl, FTOwnershipsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetFTOwnerships}";
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetFTDailyVolumes(string baseUrl, string contractPackageHash, FTDailyVolumeRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDailyVolumes, contractPackageHash);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetFTDailyVolumeLatest(string baseUrl, string contractPackageHash, FTDailyVolumeFilterParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetFTDailyVolumeLatest, contractPackageHash);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams));
            }
        }
        public static class NFT
        {
            public static string GetNonFungibleToken(string baseUrl, string contractPackageHash, string tokenId, NFTRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetNFT, contractPackageHash, tokenId);
                if (requestParams != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }

                }
                return url;
            }
            public static string GetAccountNFTs(string baseUrl, string accountIdentifier, NFTAccountRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountNFTs, accountIdentifier);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContractPackageNFTs(string baseUrl, string contractPackageHash, NFTContractPackageRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractPackageNFTs, contractPackageHash);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetNFTs(string baseUrl, NFTsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetNFTs}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetNFTStandards(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetNFTStandards}";
                return url;
            }
            public static string GetOffchainNFTMetadataStatuses(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetOffchainNFTMetadataStatuses}";
                return url;
            }
            public static string GetContractPackageActionsForAToken(string baseUrl, string contractPackageHash, string tokenId, NFTContractPackageTokenActionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractPackageNFTActionsForAToken, contractPackageHash, tokenId);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountNFTActions(string baseUrl, string accountIdentifier, NFTAccountActionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountNFTActions, accountIdentifier);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetContractPackageNFTActions(string baseUrl, string contractPackageHash, NFTContractPackageActionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractPackageNFTActions, contractPackageHash);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetNFTActionTypes(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetNFTTokenActionTypes}";
                return url;
            }
            public static string GetContractPackageNFTOwnership(string baseUrl, string contractPackageHash, NFTContractPackageOwnershipRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetContractPackageNFTOwnership, contractPackageHash);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetAccountNFTOwnership(string baseUrl, string accountIdentifier, NFTAccountOwnershipRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountNFTOwnership, accountIdentifier);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

            public static string GetNFTActionsByTrackingId(string baseUrl, string trackingId, NFTTrackingIdActionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetNFTActionsByTrackingId, trackingId);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetNFTPreviewImagesPreparationStatuses(string baseUrl)
            {
                return $"{baseUrl}{BaseUrls.GetNFTPreviewImagesPreparationStatuses}";
            }
        }
        public static class Rate
        {
            public static string GetCurrentCurrencyRate(string baseUrl, string currencyId)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetCurrentCurrencyRate, currencyId);
                return url;
            }
            public static string GetHistoricalCurrencyRates(string baseUrl, string currencyId, RateHistoricalRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetHistoricalCurrencyRates, currencyId);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;

            }
            public static string GetCurrencies(string baseUrl, RateCurrenciesRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetCurrencies}";
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

            public static string GetDailyCurrencyRates(string baseUrl, string currencyId, RateDailyRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetDailyCurrencyRates, currencyId);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
        }
        public static class Supply
        {
            public static string GetSupply(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetSupply}";
                return url;
            }
        }
        public static class Transfer
        {
            public static string GetAccountTransfers(string baseUrl, string accountIdentifier, TransferAccountRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountTransfers, accountIdentifier);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetDeployTransfers(string baseUrl, string deployHash, TransferDeployRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetDeployTransfers, deployHash);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetPurseTransfers(string baseUrl, string purseUref, TransferAccountRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetPurseTransfers, purseUref);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
        }
        public static class Validator
        {
            public static string GetValidator(string baseUrl, string publicKey, ValidatorRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetValidator, publicKey);
                if (requestParams != null)
                {
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetValidators(string baseUrl, ValidatorsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetValidators}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetHistoricalValidatorPerformance(string baseUrl, string publicKey, ValidatorHistoricalPerformanceRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetHistoricalValidatorPerformance, publicKey);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetHistoricalAverageValidatorPerformance(string baseUrl, string publicKey, ValidatorHistoricalAveragePerformanceRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetHistoricalValidatorAveragePerformance, publicKey);
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetHistoricalAverageValidatorsPerformance(string baseUrl, ValidatorsHistoricalAveragePerformanceRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetHistoricalValidatorsAveragePerformance}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetValidatorRewards(string baseUrl, string publicKey, ValidatorRewardsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetValidatorRewards, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }
            public static string GetValidatorTotalRewards(string baseUrl, string publicKey)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetValidatorTotalRewards, publicKey);
                return url;
            }
            public static string GetValidatorEraRewards(string baseUrl, string publicKey, ValidatorEraRewardsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetValidatorEraRewards, publicKey);
                if (requestParams != null)
                {
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
#pragma warning disable CS0618
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
#pragma warning restore CS0618
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters,
                        filteringCriteria: filterParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

        }
        public static class Dex
        {
            public static string GetDexes(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.GetDexes}";
                return url;
            }
        }
        public static class CsprName
        {
            public static string GetCsprNameResolution(string baseUrl, string name)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetCsprNameResolution, name);
                return url;
            }

            public static string GetAccountCsprNameResolutions(string baseUrl, string accountIdentifier, AccountCsprNameResolutionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAccountCsprNameResolutions, accountIdentifier);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetCsprNameResolution(string baseUrl, string name, CsprNameResolutionOptionalParameters requestParams)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetCsprNameResolution, name);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams));
            }
        }
        public static class Swap
        {
            public static string GetSwaps(string baseUrl, SwapRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetSwaps}";
                if (requestParams != null)
                {
                    var filterParameters = CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters);
                    var sortingParameters = CasperHelpers.CreateSortingParameters(requestParams.SortingParameters);
                    var paginationParameters = CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize);
                    var optionalParameters = CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters);
                    var queryString = CasperHelpers.BuildQueryString
                        (
                        filteringCriteria: filterParameters,
                        sortingParameters: sortingParameters,
                        paginationParameters: paginationParameters,
                        optionalParameters: optionalParameters
                        );
                    if (!string.IsNullOrEmpty(queryString))
                    {
                        url = $"{url}?{queryString}";
                    }
                }
                return url;
            }

            public static string GetPair24hVolumes(string baseUrl, Pair24hVolumesRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetPair24hVolumes}";
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
        }
        public static class AwaitingDeploy
        {
            public static string CreateAwaitingDeploy(string baseUrl)
            {
                var url = $"{baseUrl}{BaseUrls.CreateAwaitingDeploy}";
                return url;
            }
            public static string AddAwaitingDeployApprovals(string baseUrl, string deployHash)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.AddAwaitingDeployApprovals, deployHash);
                return url;
            }
            public static string GetAwaitingDeploy(string baseUrl, string deployHash)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetAwaitingDeploy, deployHash);
                return url;
            }
        }

        public static class Dapp
        {
            public static string GetDapps(string baseUrl, DappsRequestParameters requestParams = null)
            {
                var url = $"{baseUrl}{BaseUrls.GetDapps}";
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
            public static string GetDapp(string baseUrl, string dappId, DappOptionalParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetDapp, dappId);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams));
            }
            public static string GetDappFeedTransactions(string baseUrl, string dappId, FeedTransactionsRequestParameters requestParams = null)
            {
                var url = FormatUrlWithParameter(baseUrl, BaseUrls.GetDappFeedTransactions, dappId);
                if (requestParams == null) return url;
                return AppendQuery(url,
                    filteringCriteria: CasperHelpers.CreateFilteringParameters(requestParams.FilterParameters),
                    sortingParameters: CasperHelpers.CreateSortingParameters(requestParams.SortingParameters),
                    optionalParameters: CasperHelpers.CreateOptionalParameters(requestParams.OptionalParameters),
                    paginationParameters: CasperHelpers.CreatePaginationParameters(requestParams.PageNumber, requestParams.PageSize));
            }
        }
        public static class Network
        {
            public static string GetNetworkState(string baseUrl)
            {
                return $"{baseUrl}{BaseUrls.GetNetworkState}";
            }
        }
        public static class AwaitingTransaction
        {
            public static string CreateAwaitingTransaction(string baseUrl)
            {
                return $"{baseUrl}{BaseUrls.CreateAwaitingTransaction}";
            }
            public static string AddAwaitingTransactionApprovals(string baseUrl, string transactionHash)
            {
                return FormatUrlWithParameter(baseUrl, BaseUrls.AddAwaitingTransactionApprovals, transactionHash);
            }
            public static string GetAwaitingTransaction(string baseUrl, string transactionHash)
            {
                return FormatUrlWithParameter(baseUrl, BaseUrls.GetAwaitingTransaction, transactionHash);
            }
        }
        public static class X402
        {
            public static string GetSupported(string baseUrl)
            {
                return $"{baseUrl}/supported";
            }

            public static string PostVerify(string baseUrl)
            {
                return $"{baseUrl}/verify";
            }

            public static string PostSettle(string baseUrl)
            {
                return $"{baseUrl}/settle";
            }
        }
    }
}
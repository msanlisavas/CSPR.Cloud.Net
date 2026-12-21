using CSPR.Cloud.Net.Clients;
using CSPR.Cloud.Net.Enums;
using CSPR.Cloud.Net.Objects.Account;
using CSPR.Cloud.Net.Objects.AccountInfo;
using CSPR.Cloud.Net.Objects.Config;
using CSPR.Cloud.Net.Objects.Contract;
using CSPR.Cloud.Net.Objects.CsprName;
using CSPR.Cloud.Net.Objects.Dapp;
using CSPR.Cloud.Net.Objects.Delegate;
using CSPR.Cloud.Net.Objects.Deploy;
using CSPR.Cloud.Net.Objects.Ft;
using CSPR.Cloud.Net.Objects.Network;
using CSPR.Cloud.Net.Objects.Nft;
using CSPR.Cloud.Net.Objects.Optional;
using CSPR.Cloud.Net.Objects.Rate;
using CSPR.Cloud.Net.Objects.Swap;
using CSPR.Cloud.Net.Objects.Transfer;
using CSPR.Cloud.Net.Parameters.Filtering.Ft;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Contract;
using CSPR.Cloud.Net.Parameters.OptionalParameters.CsprName;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Dapp;
using CSPR.Cloud.Net.Parameters.Wrapper.Accounts;
using CSPR.Cloud.Net.Parameters.Wrapper.Contract;
using CSPR.Cloud.Net.Parameters.Wrapper.CsprName;
using CSPR.Cloud.Net.Parameters.Wrapper.Dapp;
using CSPR.Cloud.Net.Parameters.Wrapper.Delegate;
using CSPR.Cloud.Net.Parameters.Wrapper.Deploy;
using CSPR.Cloud.Net.Parameters.Wrapper.Ft;
using CSPR.Cloud.Net.Parameters.Wrapper.Nft;
using CSPR.Cloud.Net.Parameters.Wrapper.Rate;
using CSPR.Cloud.Net.Parameters.Wrapper.Swap;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using Xunit;

namespace CSPR.Cloud.Net.Tests
{
    /// <summary>
    /// Offline tests that replay payloads captured from the live API on 2026-12-21 (Fixtures/*.json,
    /// trimmed to one row) through the real client. Each checks the URL that was requested and what
    /// the caller gets back.
    /// </summary>
    public class CSPRCloudNetLivePayloadTests
    {
        private const string Base = "https://api.cspr.cloud";
        private const string Hash = "8df5d26790e18cf0404502c62ce5dc9025800ad6975c97466e20506c39c505b6";
        private static readonly DateTime Aug1 = new DateTime(2026, 8, 1, 0, 0, 0, DateTimeKind.Utc);

        private static string Fixture(string name) =>
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name + ".json"));

        private sealed class ReplayHandler : HttpMessageHandler
        {
            private readonly string _body;
            public string Url = "";
            public HttpMethod? Method;
            public string? RequestBody;

            public ReplayHandler(string body) => _body = body;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Url = Uri.UnescapeDataString(request.RequestUri!.OriginalString);
                Method = request.Method;
                RequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_body, Encoding.UTF8, "application/json") };
            }
        }

        private static (INetworkEndpoint Api, ReplayHandler Http) Replay(string fixture, bool tolerant = false)
        {
            var handler = new ReplayHandler(Fixture(fixture));
            var client = new CasperCloudRestClient(
                new CasperCloudClientConfig("test-key") { TolerateMalformedRows = tolerant }, new HttpClient(handler));
            return (client.Mainnet, handler);
        }

        // ---- every key on the wire has a property -------------------------------------------------

        [Theory]
        [InlineData("dapp", typeof(DappData))]
        [InlineData("dapps", typeof(DappData))]
        [InlineData("associated-accounts", typeof(AccountData))]
        [InlineData("account-cspr-names", typeof(CsprNameResolutionData))]
        [InlineData("cspr-name", typeof(CsprNameResolutionData))]
        [InlineData("era-delegation-rewards", typeof(EraDelegationRewardData))]
        [InlineData("entry-points", typeof(EntryPointData))]
        [InlineData("entry-point-costs", typeof(EntryPointCostData))]
        [InlineData("daily-rates", typeof(RateData))]
        [InlineData("ft-daily-volumes", typeof(FTDailyVolumeData))]
        [InlineData("ft-daily-volume-latest", typeof(FTDailyVolumeData))]
        [InlineData("pair-24h-volumes", typeof(Pair24hVolumeData))]
        [InlineData("ft-token-ownerships", typeof(FTOwnershipData))]
        [InlineData("account-ft-ownership", typeof(FTOwnershipData))]
        [InlineData("ft-actions", typeof(FTTokenActionData))]
        [InlineData("nft-actions", typeof(NFTTokenActionData))]
        [InlineData("nft-actions-by-tracking-id", typeof(NFTTokenActionData))]
        [InlineData("nft-preview-statuses", typeof(NFTPreviewImagesPreparationStatusData))]
        [InlineData("nfts", typeof(NFTTokenData))]
        [InlineData("account-nft-ownership", typeof(NFTTokenOwnershipData))]
        [InlineData("package-nft-ownership", typeof(NFTTokenOwnershipData))]
        [InlineData("transaction-runtime-types", typeof(TransactionRuntimeTypeData))]
        [InlineData("network-state", typeof(NetworkStateData))]
        [InlineData("account-feed", typeof(DeployData))]
        [InlineData("contract-package", typeof(ContractPackageData))]
        [InlineData("contract-packages", typeof(ContractPackageData))]
        [InlineData("swaps", typeof(SwapData))]
        [InlineData("account-transfers", typeof(TransferData))]
        [InlineData("account-infos-post", typeof(AccountInfoData))]
        [InlineData("ft-daily-dex-rates", typeof(FTDailyDexRateData))]
        [InlineData("contract-packages-market-data", typeof(ContractPackageData))]
        public void LivePayload_EveryKey_IsBoundByTheModel(string fixture, Type model)
        {
            var data = JObject.Parse(Fixture(fixture))["data"]!;

            Assert.NotEmpty(data);
            Assert.Equal("", string.Join(", ", UnboundKeys(data, model, "").Distinct()));
            Assert.NotNull((data is JArray rows ? rows[0] : data).ToObject(model));
        }

        // Follows nested models and lists. Raw JSON members, free-form metadata and custom converters keep
        // every key by design.
        private static IEnumerable<string> UnboundKeys(JToken token, Type model, string path)
        {
            model = Nullable.GetUnderlyingType(model) ?? model;
            if (token is JArray rows)
                return model.IsGenericType && typeof(System.Collections.IList).IsAssignableFrom(model)
                    ? rows.SelectMany(r => UnboundKeys(r, model.GetGenericArguments()[0], path))
                    : rows.SelectMany(r => UnboundKeys(r, model, path));
            if (!(token is JObject row) || model.Assembly != typeof(DappData).Assembly || model.GetCustomAttribute<JsonConverterAttribute>() != null
                || model.GetProperties().Any(p => p.GetCustomAttribute<JsonExtensionDataAttribute>() != null))
                return Array.Empty<string>();

            var bound = model.GetProperties()
                .Select(p => (Name: p.GetCustomAttribute<JsonPropertyAttribute>()?.PropertyName, p.PropertyType))
                .Where(p => p.Name != null)
                .ToDictionary(p => p.Name!, p => p.PropertyType);
            return row.Properties().SelectMany(p => bound.TryGetValue(p.Name, out var type)
                ? UnboundKeys(p.Value, type, $"{path}{p.Name}.")
                : new[] { path + p.Name });
        }

        // ---- found by the release review ----------------------------------------------------------

        [Fact]
        public async Task GetFTDailyDexRates_WithDailyRateOnDex_SendsBothArgumentsAndReadsTheRate()
        {
            var (api, http) = Replay("ft-daily-dex-rates");
            var parameters = new FTDailyDexRateRequestParameters { PageSize = 1 };
            parameters.OptionalParameters.FtDailyRateOnDex = new CurrencyDexIncluder(1, 1);

            var result = await api.FT.GetFTDailyDexRatesAsync(Hash, parameters);

            Assert.Equal($"{Base}/ft/{Hash}/daily-dex-rates?includes=ft_daily_rate(1,1)&page=1&page_size=1", http.Url);
            Assert.True(Assert.Single(result!.Data).FtDailyRate > 0);
        }

        [Fact]
        public async Task RawMarketData_InTolerantMode_IsReadAsInStrictMode()
        {
            var strict = (await Replay("contract-packages-market-data").Api.Contract.GetContractPackagesAsync())!.Data[0].TokenMarketData[0]["timestamp"]!;
            var tolerant = (await Replay("contract-packages-market-data", tolerant: true).Api.Contract.GetContractPackagesAsync())!.Data[0].TokenMarketData[0]["timestamp"]!;

            Assert.Equal(strict.Type, tolerant.Type);
            Assert.Equal(DateTimeKind.Utc, tolerant.Value<DateTime>().Kind);
            Assert.Equal(strict.Value<DateTime>(), tolerant.Value<DateTime>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task GetAccountUndelegations_WithNoMatches_GivesAnEmptyListNotNull(bool tolerant)
        {
            var (api, _) = Replay("undelegations-empty", tolerant);
            Assert.Empty((await api.Delegate.GetAccountUndelegationsAsync("0203"))!.Data);
        }

        // ---- dApps --------------------------------------------------------------------------------

        [Fact]
        public async Task GetDapps_SendsEveryOptionAndReadsTheRow()
        {
            var (api, http) = Replay("dapps");
            var parameters = new DappsRequestParameters { PageSize = 2 };
            parameters.FilterParameters.Search = "cspr & co";
            parameters.SortingParameters.OrderByActivityNumber = true;
            parameters.OptionalParameters.ActivityNum = 30;
            parameters.OptionalParameters.PrimaryContractOwner = true;
            parameters.OptionalParameters.PrimaryContractPackage = true;
            parameters.OptionalParameters.PrimaryContractOwnerPublicKey = true;
            parameters.OptionalParameters.PrimaryContractOwnerCsprName = true;
            parameters.OptionalParameters.PrimaryContractOwnerAccountInfo = true;
            parameters.OptionalParameters.PrimaryContractOwnerCentralizedAccountInfo = true;

            var result = await api.Dapp.GetDappsAsync(parameters);

            Assert.StartsWith($"{Base}/dapps?order_by=activity_number&order_direction=DESC&includes=activity_num(30),primary_contract_owner,", http.Url);
            Assert.Contains("primary_contract_package,primary_contract_owner_public_key,primary_contract_owner_cspr_name,primary_contract_owner_account_info,primary_contract_owner_centralized_account_info", http.Url);
            Assert.EndsWith("&search=cspr & co&page=1&page_size=2", http.Url);
            var dapp = Assert.Single(result!.Data);
            Assert.Equal(48092, dapp.ActivityNumber);
            Assert.Equal("Wise", dapp.PrimaryContractOwnerCentralizedAccountInfo.Name);
            Assert.Equal(dapp.PrimaryContractOwnerHash, dapp.PrimaryContractOwner.AccountHash);
            Assert.Equal(dapp.PrimaryContractPackageHash, dapp.PrimaryContractPackage.ContractPackageHash);
        }

        [Fact]
        public async Task GetDapp_ReturnsTheDapp()
        {
            var (api, http) = Replay("dapp");
            var result = await api.Dapp.GetDappAsync("0078", new DappOptionalParameters { PrimaryContractPackage = true });
            Assert.Equal($"{Base}/dapps/0078?includes=primary_contract_package", http.Url);
            Assert.Equal("CasperVote", result!.Name);
            Assert.Equal(new DateTime(2026, 12, 12, 14, 0, 37, DateTimeKind.Utc), result.CreatedAt);
        }

        // ---- transaction feeds --------------------------------------------------------------------

        [Fact]
        public async Task GetAccountFeedTransactions_SendsFiltersAndReadsTheTransaction()
        {
            var (api, http) = Replay("account-feed");
            var parameters = new FeedTransactionsRequestParameters { PageSize = 1 };
            parameters.FilterParameters.ContractPackageHash = Hash;
            parameters.FilterParameters.FromBlockHeight = 10;
            parameters.FilterParameters.ToBlockHeight = 20;
            parameters.SortingParameters.OrderByTimestamp = true;
            parameters.OptionalParameters.ContractPackage = true;

            var result = await api.Deploy.GetAccountFeedTransactionsAsync("b8a5", parameters);

            Assert.Equal($"{Base}/accounts/b8a5/feed-transactions?order_by=timestamp&order_direction=DESC&includes=contract_package" +
                $"&contract_package_hash={Hash}&from_block_height=10&to_block_height=20&page=1&page_size=1", http.Url);
            Assert.NotNull(Assert.Single(result!.Data).ContractPackage);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task FeedTransactions_WithNoMatches_GiveAnEmptyListNotNull(bool tolerant)
        {
            // The API answers "data": null here, where most lists answer [].
            var (dappApi, dappHttp) = Replay("feed-empty", tolerant);
            var (accountApi, _) = Replay("feed-empty", tolerant);

            Assert.Empty((await dappApi.Dapp.GetDappFeedTransactionsAsync("7ba7"))!.Data);
            Assert.Empty((await accountApi.Deploy.GetAccountFeedTransactionsAsync("b8a5"))!.Data);
            Assert.Equal($"{Base}/dapps/7ba7/feed-transactions", dappHttp.Url);
        }

        // ---- network, runtime types ---------------------------------------------------------------

        [Fact]
        public async Task GetNetworkState_ReadsBlockAndBuild()
        {
            var (api, http) = Replay("network-state");
            var state = await api.Network.GetNetworkStateAsync();
            Assert.Equal($"{Base}/network-state", http.Url);
            Assert.Equal("2.2.4-37153d5", state!.BuildVersion);
            Assert.Equal(9982764UL, state.LastAddedBlock.Height);
            Assert.Equal(25015u, state.LastAddedBlock.EraId);
            Assert.Equal(1u, state.LastAddedBlock.CurrentGasPrice);
            Assert.Equal(new DateTime(2026, 12, 21, 5, 42, 23, DateTimeKind.Utc), state.LastSwitchBlock.Timestamp);
        }

        [Fact]
        public async Task GetTransactionRuntimeTypes_ReadsTheList()
        {
            var (api, http) = Replay("transaction-runtime-types");
            var result = await api.Deploy.GetTransactionRuntimeTypesAsync();
            Assert.Equal($"{Base}/transaction-runtime-types", http.Url);
            Assert.Contains(result!.Data, t => t.Id == 1 && t.Name == "VmCasperV1");
        }

        // ---- accounts and names -------------------------------------------------------------------

        [Fact]
        public async Task GetAssociatedAccounts_ReadsThresholds()
        {
            var (api, http) = Replay("associated-accounts");
            var parameters = new AssociatedAccountsRequestParameters();
            parameters.SortingParameters.OrderByBalance = true;
            parameters.OptionalParameters.AccountInfo = true;
            parameters.OptionalParameters.CentralizedAccountInfo = true;
            parameters.OptionalParameters.CsprName = true;

            var result = await api.Account.GetAssociatedAccountsAsync("0203", parameters);

            Assert.Equal($"{Base}/accounts/0203/associated-to-accounts?order_by=balance&order_direction=DESC" +
                "&includes=account_info,centralized_account_info,cspr_name&page=1&page_size=10", http.Url);
            var account = Assert.Single(result!.Data);
            Assert.Equal(1UL, account.DeploymentThreshold);
            Assert.Equal(1UL, account.KeyManagementThreshold);
            Assert.Null(account.GenesisBalance);
        }

        [Fact]
        public async Task GetAccountInfosByAccountHashes_PostsTheHashesInTheBody()
        {
            // The API ignores a body keyed "account_hash" and answers with every account info.
            var (api, http) = Replay("account-infos-post");
            var result = await api.Account.GetAccountInfosByAccountHashesAsync(new[] { "aa", "bb" }, pageNumber: 2, pageSize: 50);

            Assert.Equal(HttpMethod.Post, http.Method);
            Assert.Equal($"{Base}/account-info?page=2&page_size=50", http.Url);
            Assert.Equal("{\"account_hashes\":[\"aa\",\"bb\"]}", http.RequestBody);
            Assert.Single(result!.Data);
        }

        [Fact]
        public async Task GetAccountCsprNameResolutions_ReadsTheNameToken()
        {
            var (api, http) = Replay("account-cspr-names");
            var parameters = new AccountCsprNameResolutionsRequestParameters();
            parameters.OptionalParameters.NameToken = true;

            var result = await api.CsprName.GetAccountCsprNameResolutionsAsync("d977", parameters);

            Assert.Equal($"{Base}/accounts/d977/cspr-name-resolutions?includes=name_token&page=1&page_size=10", http.Url);
            var name = Assert.Single(result!.Data);
            Assert.Equal("joer.cspr", name.Name);
            Assert.True(name.IsRoot);
            Assert.Equal(name.NameTokenId, name.NameToken.TokenId);
        }

        [Fact]
        public async Task GetCsprNameResolution_WithIncluders_ReadsTheAccount()
        {
            var (api, http) = Replay("cspr-name");
            var result = await api.CsprName.GetCsprNameResolutionAsync("joer.cspr", new CsprNameResolutionOptionalParameters
            {
                ResolvedPublicKey = true,
                Account = true,
                AccountInfo = true,
                CentralizedAccountInfo = true
            });
            Assert.Equal($"{Base}/cspr-name-resolutions/joer.cspr?includes=resolved_public_key,account,account_info,centralized_account_info", http.Url);
            Assert.Equal(result!.ResolvedPublicKey, result.Account.PublicKey);
        }

        // ---- contracts ----------------------------------------------------------------------------

        [Fact]
        public async Task GetEntryPoints_SendsFiltersAndSort()
        {
            var (api, http) = Replay("entry-points");
            var parameters = new EntryPointsRequestParameters();
            parameters.FilterParameters.ContractPackageHash = Hash;
            parameters.FilterParameters.ContractHash = "10ce";
            parameters.FilterParameters.Name = "allowance";
            parameters.SortingParameters.OrderByName = true;

            var result = await api.Contract.GetEntryPointsAsync(parameters);

            Assert.Equal($"{Base}/contract-entry-points?order_by=name&order_direction=DESC&contract_package_hash={Hash}&contract_hash=10ce&name=allowance&page=1&page_size=10", http.Url);
            Assert.Equal("allowance", Assert.Single(result!.Data).Name);
        }

        [Fact]
        public async Task GetContractEntryPoints_CanBePaged()
        {
            var (api, http) = Replay("entry-points");
            await api.Contract.GetContractEntryPointsAsync("10ce", new ContractEntryPointsRequestParameters { PageNumber = 2, PageSize = 100 });
            Assert.Equal($"{Base}/contracts/10ce/entry-points?page=2&page_size=100", http.Url);

            await api.Contract.GetContractEntryPointsAsync("10ce");
            Assert.Equal($"{Base}/contracts/10ce/entry-points", http.Url);
        }

        [Fact]
        public async Task GetContractEntryPointCosts_ReadsFractionalConsumedGas()
        {
            var (api, _) = Replay("entry-point-costs");
            var costs = (await api.Contract.GetContractEntryPointCostsAsync("aeda", "transfer"))!.Data;
            Assert.Equal(457372920.3333m, costs.AvgConsumedGas);
            Assert.Equal(453608192m, costs.MinConsumedGas);
            Assert.Equal(460488809m, costs.MaxConsumedGas);
        }

        [Fact]
        public async Task GetContractPackage_WithIncluders_ReadsTheDapp()
        {
            var (api, http) = Replay("contract-package");
            var package = (await api.Contract.GetContractPackageAsync(Hash, new ContractPackageOptionalParameters
            {
                AccountInfo = true,
                CentralizedAccountInfo = true,
                CsprName = true,
                Dapp = true
            }))!.Data;
            Assert.Equal($"{Base}/contract-packages/{Hash}?includes=account_info,centralized_account_info,cspr_name,dapp", http.Url);
            Assert.False(package.IsSuspicious);
            Assert.Equal(package.DappId, package.Dapp.Id);
        }

        [Fact]
        public async Task GetContractPackages_SendsNewFiltersAndActivitySort()
        {
            var (api, http) = Replay("contract-packages");
            var parameters = new ContractPackageRequestParameters();
            parameters.FilterParameters.OwnerHash = "aa";
            parameters.FilterParameters.DappId = "bb";
            parameters.FilterParameters.Search = "wrapped";
            parameters.FilterParameters.IsSuspicious = false;
            parameters.FilterParameters.LatestVersionContractTypeId = 2;
            parameters.SortingParameters.OrderByActivityNumber = true;
            parameters.OptionalParameters.ActivityNum = 30;

            var result = await api.Contract.GetContractPackagesAsync(parameters);

            Assert.Contains("order_by=activity_number&order_direction=DESC&includes=activity_num(30)", http.Url);
            foreach (var expected in new[] { "&owner_hash=aa", "&dapp_id=bb", "&search=wrapped", "&is_suspicious=false", "&latest_version_contract_type_id=2" })
                Assert.Contains(expected, http.Url);
            Assert.Equal(48108, Assert.Single(result!.Data).ActivityNumber);
        }

        [Fact]
        public async Task GetAccountContractPackages_FiltersSuspiciousOnlyWhenAsked()
        {
            var (api, http) = Replay("contract-packages");
            var parameters = new AccountContractPackageRequestParameters();
            await api.Contract.GetAccountContractPackagesAsync("aa", parameters);
            Assert.DoesNotContain("is_suspicious", http.Url);
            parameters.FilterParameters.IsSuspicious = true;
            await api.Contract.GetAccountContractPackagesAsync("aa", parameters);
            Assert.Contains("is_suspicious=true", http.Url);
        }

        // ---- rates, rewards, volumes --------------------------------------------------------------

        [Fact]
        public async Task GetDailyCurrencyRates_SendsTheRange()
        {
            var (api, http) = Replay("daily-rates");
            var parameters = new RateDailyRequestParameters();
            parameters.FilterParameters.From = Aug1;
            parameters.FilterParameters.To = Aug1.AddDays(1);
            parameters.SortingParameters.OrderByTrackedAt = true;

            var result = await api.Rate.GetDailyCurrencyRatesAsync("1", parameters);

            Assert.Equal($"{Base}/currencies/1/daily-rates?order_by=tracked_at&order_direction=DESC" +
                "&from=2026-08-01T00:00:00.0000000Z&to=2026-08-02T00:00:00.0000000Z&page=1&page_size=10", http.Url);
            Assert.NotNull(Assert.Single(result!.Data).Amount);
        }

        [Fact]
        public async Task GetEraDelegationRewards_ForAccountAndPurse_SendTheSameOptions()
        {
            var parameters = new EraDelegationRewardsRequestParameters();
            parameters.FilterParameters.ValidatorPublicKey = "01aa";
            parameters.FilterParameters.FromEraId = "100";
            parameters.FilterParameters.ToEraId = "200";
            parameters.SortingParameters.OrderByEraId = true;
            parameters.OptionalParameters.Rate = 1;
            const string query = "?order_by=era_id&order_direction=DESC&includes=rate(1)&validator_public_key=01aa&from_era_id=100&to_era_id=200&page=1&page_size=10";

            var (accountApi, accountHttp) = Replay("era-delegation-rewards");
            var reward = Assert.Single((await accountApi.Delegate.GetAccountEraDelegationRewardsAsync("0203", parameters))!.Data);
            Assert.Equal($"{Base}/accounts/0203/era-delegation-rewards{query}", accountHttp.Url);
            Assert.Equal("17779254973474", reward.Amount);
            Assert.Equal(25014u, reward.EraId);
            Assert.Equal(0.00142446m, reward.Rate);

            var (purseApi, purseHttp) = Replay("era-delegation-rewards");
            await purseApi.Delegate.GetPurseEraDelegationRewardsAsync("uref-aa-007", parameters);
            Assert.Equal($"{Base}/purse-urefs/uref-aa-007/era-delegation-rewards{query}", purseHttp.Url);
        }

        [Fact]
        public async Task GetFTDailyVolumes_KeepsEveryDecimal()
        {
            var (api, http) = Replay("ft-daily-volumes");
            var parameters = new FTDailyVolumeRequestParameters();
            parameters.FilterParameters.CurrencyId = "1";
            parameters.FilterParameters.DexIds.AddRange(new[] { "1", "2" });
            parameters.FilterParameters.From = Aug1;
            parameters.SortingParameters.OrderByDate = true;

            var result = await api.FT.GetFTDailyVolumesAsync(Hash, parameters);

            Assert.Equal($"{Base}/ft/{Hash}/daily-volumes?order_by=date&order_direction=DESC&currency_id=1&dex_id=1,2&from=2026-08-01T00:00:00.0000000Z&page=1&page_size=10", http.Url);
            var volume = Assert.Single(result!.Data);
            Assert.Equal("52.491066433752969074279935239925", volume.Volume);
            Assert.Equal(new[] { 1 }, volume.DexIds);
        }

        [Fact]
        public async Task GetFTDailyVolumeLatest_ReadsTheVolume()
        {
            var (api, http) = Replay("ft-daily-volume-latest");
            var result = await api.FT.GetFTDailyVolumeLatestAsync(Hash, new FTDailyVolumeFilterParameters { CurrencyId = "1" });
            Assert.Equal($"{Base}/ft/{Hash}/daily-volumes/latest?currency_id=1", http.Url);
            Assert.Equal(Hash, result!.TokenContractPackageHash);
        }

        [Fact]
        public async Task GetPair24hVolumes_SendsRequiredFilters()
        {
            var (api, http) = Replay("pair-24h-volumes");
            var parameters = new Pair24hVolumesRequestParameters();
            parameters.FilterParameters.ContractPackageHashes.Add("9922");
            parameters.FilterParameters.CurrencyId = "1";
            parameters.FilterParameters.DexIds.Add("1");
            parameters.SortingParameters.OrderByTimestamp = true;

            var result = await api.Swap.GetPair24hVolumesAsync(parameters);

            Assert.Equal($"{Base}/pair-24h-volumes?order_by=timestamp&order_direction=DESC&contract_package_hash=9922&currency_id=1&dex_id=1&page=1&page_size=10", http.Url);
            Assert.Equal("166.101636315410640000", Assert.Single(result!.Data).Volume);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task GetSwaps_ReadsRatesRouteAndTransaction(bool tolerant)
        {
            var (api, http) = Replay("swaps", tolerant);
            var parameters = new SwapRequestParameters();
            parameters.FilterParameters.InitiatorHashes.Add("b8a5");
            parameters.OptionalParameters.FtRate = new CurrencyDexIncluder(1, 2);
            parameters.OptionalParameters.Transaction = true;

            var swap = Assert.Single((await api.Swap.GetSwapsAsync(parameters))!.Data);

            Assert.Contains("initiator_hash=b8a5", http.Url);
            Assert.Contains("ft_rate(1,2)", http.Url);
            Assert.Contains("transaction", http.Url);
            Assert.True(swap.Token0FtRate > 0);
            Assert.True(swap.Token1FtRate > 0);
            Assert.Equal(swap.TransactionHash, swap.Transaction.DeployHash);
            Assert.NotNull(swap.SwapRouteId);
            Assert.NotNull(swap.Token0OwnerHash);
            // The timestamp is a string property: it must come back as the API wrote it.
            Assert.Contains($"\"timestamp\": \"{swap.Timestamp}\"", Fixture("swaps"));
        }

        // ---- token ownership and actions ----------------------------------------------------------

        [Fact]
        public async Task GetFTOwnerships_SendsFiltersAndReadsTheOwner()
        {
            var (api, http) = Replay("ft-token-ownerships");
            var parameters = new FTOwnershipsRequestParameters();
            parameters.FilterParameters.OwnerHash = "aa";
            parameters.FilterParameters.OwnerType = OwnerType.Account;
            parameters.FilterParameters.ContractPackageHashes.AddRange(new[] { "bb", "cc" });
            parameters.SortingParameters.OrderByBalance = true;
            parameters.OptionalParameters.OwnerPublicKey = true;

            var result = await api.FT.GetFTOwnershipsAsync(parameters);

            Assert.Equal($"{Base}/ft-token-ownerships?order_by=balance&order_direction=DESC&includes=owner_public_key&owner_hash=aa&owner_type=0&contract_package_hash=bb,cc&page=1&page_size=10", http.Url);
            var ownership = Assert.Single(result!.Data);
            Assert.NotNull(ownership.OwnerPublicKey);
            Assert.Equal(OwnerType.Account, ownership.OwnerType);
        }

        [Fact]
        public async Task GetAccountFTOwnershipByContractPackages_PostsTheBodyAndKeepsTheOptions()
        {
            var (api, http) = Replay("account-ft-ownership");
            var parameters = new FTAccountOwnershipRequestParameters { PageSize = 50 };
            parameters.SortingParameters.OrderByBalance = true;
            parameters.OptionalParameters.OwnerPublicKey = true;

            var result = await api.FT.GetAccountFTOwnershipByContractPackagesAsync("1dba", new[] { "bb" }, parameters);

            Assert.Equal(HttpMethod.Post, http.Method);
            Assert.Equal($"{Base}/accounts/1dba/ft-token-ownership?order_by=balance&order_direction=DESC&includes=owner_public_key&page=1&page_size=50", http.Url);
            Assert.Equal("{\"contract_package_hashes\":[\"bb\"]}", http.RequestBody);
            Assert.Equal(OwnerType.Contract, Assert.Single(result!.Data).OwnerType);
        }

        [Fact]
        public async Task GetNFTActionsByTrackingId_SendsOptionsAndReadsTheRate()
        {
            var (api, http) = Replay("nft-actions-by-tracking-id");
            var parameters = new NFTTrackingIdActionsRequestParameters();
            parameters.SortingParameters.OrderByContractPackageHash = true;
            parameters.OptionalParameters.FromAccountInfo = true;
            parameters.OptionalParameters.ToCentralizedAccountInfo = true;
            parameters.OptionalParameters.Rate = 1;

            var result = await api.NFT.GetNFTActionsByTrackingIdAsync("457450", parameters);

            Assert.Equal($"{Base}/nft-tokens/457450/nft-token-actions?order_by=contract_package_hash&order_direction=DESC" +
                "&includes=from_account_info,to_centralized_account_info,rate(1)&page=1&page_size=10", http.Url);
            Assert.Equal(0.00144552m, Assert.Single(result!.Data).Rate);
        }

        [Fact]
        public async Task GetContractPackageNFTActions_ReadsBothCsprNames()
        {
            var (api, http) = Replay("nft-actions");
            var parameters = new NFTContractPackageActionsRequestParameters();
            parameters.FilterParameters.DeployHashes.AddRange(new[] { "aa", "bb" });
            var action = Assert.Single((await api.NFT.GetContractPackageNFTActionsAsync("50d4", parameters))!.Data);
            Assert.Contains("deploy_hash=aa,bb", http.Url);
            Assert.EndsWith(".cspr", action.FromCsprName);
            Assert.EndsWith(".cspr", action.ToCsprName);
        }

        [Fact]
        public async Task GetFTActions_SendsOwnerHashAndReadsTheRate()
        {
            var (api, http) = Replay("ft-actions");
            var parameters = new FTActionRequestParameters();
            parameters.FilterParameters.OwnerHash = "aa";
            parameters.OptionalParameters.Rate = 1;
            parameters.OptionalParameters.ToAccountInfo = true;
            var action = Assert.Single((await api.FT.GetFTActionsAsync(parameters))!.Data);
            Assert.Contains("owner_hash=aa", http.Url);
            Assert.Contains("to_account_info", http.Url);
            Assert.Contains("rate(1)", http.Url);
            Assert.True(action.Rate > 0);
        }

        [Fact]
        public async Task GetNFTs_FiltersBurnedOnlyWhenAskedAndReadsMedia()
        {
            var (api, http) = Replay("nfts");
            var parameters = new NFTsRequestParameters();
            var token = Assert.Single((await api.NFT.GetNFTsAsync(parameters))!.Data);
            Assert.DoesNotContain("is_burned", http.Url);
            Assert.Equal("image/png", token.Media.ContentType);
            Assert.StartsWith("https://media.cspr.cloud/", token.Media.PreviewImagesUri["icon"]);
            Assert.NotEmpty(token.CsprNameResolutions);

            parameters.FilterParameters.IsBurned = false;
            parameters.SortingParameters.OrderByTokenId = true;
            parameters.OptionalParameters.CsprNameResolutions = true;
            await api.NFT.GetNFTsAsync(parameters);
            Assert.Contains("is_burned=false", http.Url);
            Assert.Contains("order_by=token_id", http.Url);
            Assert.Contains("includes=cspr_name_resolutions", http.Url);
        }

        [Fact]
        public async Task GetNFTPreviewImagesPreparationStatuses_ReadsTheList()
        {
            var (api, http) = Replay("nft-preview-statuses");
            var result = await api.NFT.GetNFTPreviewImagesPreparationStatusesAsync();
            Assert.Equal($"{Base}/nft-token-preview-images-preparation-statuses", http.Url);
            Assert.Contains(result!.Data, s => s.Id == 0 && s.Name == "None");
        }

        [Fact]
        public async Task GetAccountNFTOwnership_ReadsTheOwnerCsprName()
        {
            var (api, http) = Replay("account-nft-ownership");
            var parameters = new NFTAccountOwnershipRequestParameters();
            parameters.OptionalParameters.OwnerCsprName = true;
            parameters.OptionalParameters.AccountInfo = true;
            var row = Assert.Single((await api.NFT.GetAccountNFTOwnershipAsync("d977", parameters))!.Data);
            Assert.Contains("includes=owner_cspr_name,account_info", http.Url);
            Assert.Equal("joer.cspr", row.OwnerCsprName);
        }

        [Fact]
        public void CurrencyDexIncluder_RejectsIdsTheApiWouldSilentlyIgnore()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CurrencyDexIncluder(0, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CurrencyDexIncluder(1, 0));
        }
    }
}

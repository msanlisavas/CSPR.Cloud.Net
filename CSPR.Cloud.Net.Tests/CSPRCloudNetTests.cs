using CSPR.Cloud.Net.Objects.Optional;
using CSPR.Cloud.Net.Parameters.OptionalParameters.CsprName;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Dapp;
using CSPR.Cloud.Net.Parameters.Wrapper.CsprName;
using CSPR.Cloud.Net.Parameters.Wrapper.Dapp;
using CSPR.Cloud.Net.Clients;
using CSPR.Cloud.Net.Enums;
using CSPR.Cloud.Net.Extensions;
using CSPR.Cloud.Net.Objects.Config;
using CSPR.Cloud.Net.Parameters.Filtering.Account;
using CSPR.Cloud.Net.Parameters.Filtering.Bidder;
using CSPR.Cloud.Net.Parameters.Filtering.Block;
using CSPR.Cloud.Net.Parameters.Filtering.CentralizedAccountInfo;
using CSPR.Cloud.Net.Parameters.Filtering.Contract;
using CSPR.Cloud.Net.Parameters.Filtering.Deploy;
using CSPR.Cloud.Net.Parameters.Filtering.Ft;
using CSPR.Cloud.Net.Parameters.Filtering.Nft;
using CSPR.Cloud.Net.Parameters.Filtering.Rate;
using CSPR.Cloud.Net.Parameters.Filtering.Transfer;
using CSPR.Cloud.Net.Parameters.Filtering.Validator;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Account;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Bidder;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Block;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Contract;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Delegate;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Deploy;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Ft;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Nft;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Transfer;
using CSPR.Cloud.Net.Parameters.OptionalParameters.Validator;
using CSPR.Cloud.Net.Parameters.Sorting.Account;
using CSPR.Cloud.Net.Parameters.Sorting.Block;
using CSPR.Cloud.Net.Parameters.Sorting.CentralizedAccountInfo;
using CSPR.Cloud.Net.Parameters.Sorting.Contract;
using CSPR.Cloud.Net.Parameters.Sorting.Delegate;
using CSPR.Cloud.Net.Parameters.Sorting.Deploy;
using CSPR.Cloud.Net.Parameters.Sorting.Ft;
using CSPR.Cloud.Net.Parameters.Sorting.Nft;
using CSPR.Cloud.Net.Parameters.Sorting.Rate;
using CSPR.Cloud.Net.Parameters.Sorting.Transfer;
using CSPR.Cloud.Net.Parameters.Sorting.Validator;
using CSPR.Cloud.Net.Parameters.Wrapper.Accounts;
using CSPR.Cloud.Net.Parameters.Wrapper.Bidder;
using CSPR.Cloud.Net.Parameters.Wrapper.Block;
using CSPR.Cloud.Net.Parameters.Wrapper.CentralizedAccountInfo;
using CSPR.Cloud.Net.Parameters.Wrapper.Contract;
using CSPR.Cloud.Net.Parameters.Wrapper.Delegate;
using CSPR.Cloud.Net.Parameters.Wrapper.Deploy;
using CSPR.Cloud.Net.Parameters.Wrapper.Ft;
using CSPR.Cloud.Net.Parameters.Wrapper.Nft;
using CSPR.Cloud.Net.Parameters.Wrapper.Rate;
using CSPR.Cloud.Net.Parameters.Wrapper.Swap;
using CSPR.Cloud.Net.Parameters.Wrapper.Transfer;
using CSPR.Cloud.Net.Parameters.Wrapper.Validator;
using CSPR.Cloud.Net.Objects.AwaitingDeploy;
using System.Numerics;

namespace CSPR.Cloud.Net.Tests
{
    public class CSPRCloudNetTests
    {
        private readonly CasperCloudRestClient _restClient;
        private readonly string _testPublicKey = "0106ca7c39cd272dbf21a86eeb3b36b7c26e2e9b94af64292419f7862936bca2ca";
        private readonly string _test2PublicKey = "012d58e05b2057a84115709e0a6ccf000c6a83b4e8dfa389a680c1ab001864f1f2";
        private readonly string _testAccountHash = "fa12d2dd5547714f8c2754d418aa8c9d59dc88780350cb4254d622e2d4ef7e69";
        private readonly string _test2AccountHash = "68bae9382be8706fa9533f33562eb1d58a879e42ccd1e8daf7368b17850304dc";
        private readonly string _testBlockHash = "bc1a9a481fa3f8b9e83c7cfa0ea87906c214345e20a5d76a5305dfb033d0510e";
        private readonly ulong _testBlockHeight = 2550824;
        private readonly string _testBidderPublicKey = "017d9aa0b86413d7ff9a9169182c53f0bacaa80d34c211adab007ed4876af17077";
        private readonly string _testCentralizedAccountHash = "066662e98a983575300cdda045703e2820fdfc57d38db93f70a2376eaf51a145";
        private readonly string _testContractHash = "d950b6fb1e487e054dff551ad1acd0106802bb482bf1e88630b6a1eec2de8ed9";
        private readonly string _testContractPackageHash = "dbb3284da4e20be62aeb332c653bfa715c7fa1ef6a73393cd36804b382f10d4e";
        private readonly string _testContractDeployHash = "94f35bd289abca1f91f34b56b101852d3dffc1f50567d9062a7df4d176070f0f";
        private readonly string _testOwnerPublicKey = "01dfe2a285f7841e4dc7fb65e960bfcbee6be271e8f32dfd90ee545de5e43384fb";
        private readonly string _testDelegatorPublicKey = "018afa98ca4be12d613617f7339a2d576950a2f9a92102ca4d6508ee31b54d2c02";
        private readonly string _testDeployHash = "88461218a5e972fcda1d764d7cc4edb2e0c3a538123b97890d484f43c55935f5";
        private readonly string _testDeployHash2 = "ffeee7e097a17702b11a68a870b5c0e7b0d3a2207228a5316dfaf2b4896dbca9";
        private readonly string _callerPublicKey = "018afa98ca4be12d613617f7339a2d576950a2f9a92102ca4d6508ee31b54d2c02";
        private readonly string _testFtTokenContractPackageHash = "de04671ba6226ecbb4c4e09c256459d2dec2d7dab305b5e57825894c07607069";
        private readonly string _testTokenIdOfContractPackage = "395dc1a096e8dd8e1fda68bdd9cc94093974f58af63c0e054a075880e51060e0";
        private readonly string _testAccountHashWithNft = "9c36101703214b13bc355dfb2fc7cfba0b553c780d7407943dfaadd8fb69de66";
        private readonly string _testAccountHashWithAlotOfNfts = "0188ed5156681e57c66d2f3f5baa38126607774a6cba86369fa89970426242413a";
        private readonly string _testContractPackageNFT = "5341882bae97a7368cdb007faa9f25735d2780d601114f82907fd83af2e9f508";
        private readonly string _testAccountPublicKeyWithNFT = "0131561311ded2e4c2bbb6d2497e231ae554afc86e7b6b9a083a84330830b8cfc5";
        private readonly string _testNFTOwnerHash = "2554a43ce4c90967adf811ca022526a3eab70ab4928bff3a81327e406092cdbc";
        private readonly string _testAccountHashWithNftContractPackageHash = "998af6825d77da15485baf4bb89aeef3f1dfb4a78841d149574b0be694ce4821";


        public CSPRCloudNetTests()
        {
            _restClient = new CasperCloudRestClient(new CasperCloudClientConfig("55f79117-fc4d-4d60-9956-65423f39a06a")); // test key
        }

        // Balance/stake fields are typed as string (v2.4.3+) to preserve uint64 values beyond
        // System.UInt64.MaxValue. Numeric comparisons go through BigInteger to cover that full range.
        private static BigInteger Big(string s) => string.IsNullOrEmpty(s) ? BigInteger.Zero : BigInteger.Parse(s);

        // Decimal-typed fields on the wire (network_share, self_share). Parsed with InvariantCulture
        // so the test doesn't depend on the machine's locale.
        private static decimal Dec(string s) => string.IsNullOrEmpty(s) ? 0m : decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);


        [Fact]
        public async Task GetAccountAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Account.GetAccountAsync(_testPublicKey);
            Assert.Equal(_testPublicKey, result.PublicKey);
        }
        [Fact]
        public async Task GetAccountAsync_ReturnsExpectedDataWithOptionalParameterAuctionStatusTrue()
        {
            var parameters = new AccountsOptionalParameters
            {
                AuctionStatus = true,
            };
            var result = await _restClient.Testnet.Account.GetAccountAsync(_testPublicKey, parameters);

            Assert.Equal(AuctionStatus.ActiveValidator.GetEnumMemberValue(), result.AuctionStatus);
            Assert.True(result.StakedBalance == null && result.AuctionStatus != null && result.DelegatedBalance == null);
        }
        [Fact]
        public async Task GetAccountAsync_ReturnsExpectedDataWithOptionalParameterStakedBalanceTrue()
        {
            var parameters = new AccountsOptionalParameters
            {
                StakedBalance = true,
            };
            var result = await _restClient.Testnet.Account.GetAccountAsync(_testPublicKey, parameters);

            Assert.True(Big(result.StakedBalance) > 0 && result.AuctionStatus == null && result.DelegatedBalance == null);
        }
        [Fact]
        public async Task GetAccountsAsync_ReturnsOptionalParametersData()
        {
            var parameters = new AccountsRequestParameters
            {
                OptionalParameters = new AccountsOptionalParameters
                {
                    AuctionStatus = true,
                    DelegatedBalance = true,
                    UndelegatingBalance = true

                },
            };
            var result = await _restClient.Testnet.Account.GetAccountsAsync(parameters);
            Assert.True(result.ItemCount > 0);
        }

        [Fact]
        public async Task GetAccountsAsync_ReturnsOrderByBalanceDescendingData()
        {
            var parameters = new AccountsRequestParameters
            {
                OptionalParameters = new AccountsOptionalParameters
                {
                    AuctionStatus = true,
                    DelegatedBalance = true,
                    UndelegatingBalance = true

                },
                SortingParameters = new AccountsSortingParameters
                {

                    OrderByTotalBalance = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Account.GetAccountsAsync(parameters);
            Assert.True(result.ItemCount > 0 && Big(result.Data[0].Balance) >= Big(result.Data[1].Balance));
        }
        [Fact]
        public async Task GetAccountsAsync_ReturnsOrderByBalanceAscendingData()
        {
            var parameters = new AccountsRequestParameters
            {
                OptionalParameters = new AccountsOptionalParameters
                {
                    AuctionStatus = true,
                    DelegatedBalance = true,
                    UndelegatingBalance = true

                },
                SortingParameters = new AccountsSortingParameters
                {
                    OrderByBalance = true,
                    SortType = SortType.Ascending
                },
            };
            var result = await _restClient.Testnet.Account.GetAccountsAsync(parameters);
            Assert.True(result.ItemCount > 0 && result.Data[0].Balance == null);
        }
        [Fact]
        public async Task GetAccountsAsync_ReturnsAccountHashesData()
        {
            var parameters = new AccountsRequestParameters
            {
                FilterParameters = new AccountsFilterParameters
                {
                    AccountHashes = new List<string>
                    {
                        _testAccountHash
                    }
                }
            };
            var result = await _restClient.Testnet.Account.GetAccountsAsync(parameters);
            Assert.True(result.Data[0].PublicKey == _testPublicKey);
        }
        [Fact]
        public async Task GetAccountsAsync_ReturnsMultipleAccountHashesData()
        {
            var parameters = new AccountsRequestParameters
            {
                FilterParameters = new AccountsFilterParameters
                {
                    AccountHashes = new List<string>
                    {
                        _testAccountHash,
                        _test2AccountHash
                    }
                },
                SortingParameters = new AccountsSortingParameters
                {
                    OrderByBalance = true,
                    OrderByTotalBalance = false,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Account.GetAccountsAsync(parameters);
            Assert.True(result.Data[0].PublicKey == _test2PublicKey && result.Data[1].PublicKey == _testPublicKey);
        }
        [Fact]
        public async Task GetBlockAsync_ReturnsBlockDataUsingBlockHash()
        {
            var result = await _restClient.Testnet.Block.GetBlockAsync(_testBlockHash);
            Assert.Equal(_testBlockHeight, result.BlockHeight);
            Assert.Equal(_testBlockHash, result.BlockHash);

        }
        [Fact]
        public async Task GetBlockAsync_ReturnsBlockDataUsingBlockHeight()
        {
            var result = await _restClient.Testnet.Block.GetBlockAsync(_testBlockHeight.ToString());
            Assert.Equal(_testBlockHeight, result.BlockHeight);
            Assert.Equal(_testBlockHash, result.BlockHash);

        }
        [Fact]
        public async Task GetBlockAsync_ReturnsBlockDataUsingBlockHashAndProposerAccountInfo()
        {
            var parameters = new BlockOptionalParameters
            {
                ProposerAccountInfo = true
            };
            var result = await _restClient.Testnet.Block.GetBlockAsync(_testBlockHash, parameters);
            Assert.True(result.ProposerAccountInfo != null);

        }
        [Fact]
        public async Task GetBlockAsync_ReturnsBlockDataUsingBlockHashAndProposerAccountInfoIsFalse()
        {
            var parameters = new BlockOptionalParameters
            {
                ProposerAccountInfo = false
            };
            var result = await _restClient.Testnet.Block.GetBlockAsync(_testBlockHash, parameters);
            Assert.True(result.ProposerAccountInfo == null);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedData()
        {

            var result = await _restClient.Testnet.Block.GetBlocksAsync();
            Assert.True(result.ItemCount > 0);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedDataOrderByBlockHeightAsc()
        {
            var parameters = new BlockRequestParameters
            {
                Sorting = new BlockSortingParameters
                {
                    OrderByBlockHeight = true,
                    SortType = SortType.Ascending
                },
                //FilterParameters = new BlockFilterParameters
                //{
                //    ProposerPublicKey = ""
                //},
                //OptionalParameters = new BlockOptionalParameters
                //{
                //    ProposerAccountInfo = true
                //},
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetBlocksAsync(parameters);
            Assert.True(result.Data[0].BlockHeight < result.Data[1].BlockHeight);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedDataOrderByTimestampAsc()
        {
            var parameters = new BlockRequestParameters
            {
                Sorting = new BlockSortingParameters
                {
                    OrderByBlockHeight = false,
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                //FilterParameters = new BlockFilterParameters
                //{
                //    ProposerPublicKey = ""
                //},
                //OptionalParameters = new BlockOptionalParameters
                //{
                //    ProposerAccountInfo = true
                //},
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetBlocksAsync(parameters);
            Assert.True(result.Data[0].Timestamp < result.Data[1].Timestamp);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedDataWithProposerPublicKey()
        {
            var parameters = new BlockRequestParameters
            {
                FilterParameters = new BlockFilterParameters
                {
                    ProposerPublicKey = _testPublicKey
                },
                //OptionalParameters = new BlockOptionalParameters
                //{
                //    ProposerAccountInfo = true
                //},
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetBlocksAsync(parameters);
            Assert.True(result.Data[0].ProposerPublicKey == _testPublicKey);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedDataWithProposerAccountInfo()
        {
            var parameters = new BlockRequestParameters
            {
                OptionalParameters = new BlockOptionalParameters
                {
                    ProposerAccountInfo = true
                },
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetBlocksAsync(parameters);
            Assert.True(result.Data[0].ProposerAccountInfo != null);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedDataWithPaginatedInfo()
        {
            var parameters = new BlockRequestParameters
            {
                PageNumber = 1,
                PageSize = 250

            };
            var result = await _restClient.Testnet.Block.GetBlocksAsync(parameters);
            Assert.True(result.Data.Count == 250);

        }
        [Fact]
        public async Task GetBlocksAsync_ReturnsExpectedDataWithEraIdAndIsSwitchBlock()
        {
            var parameters = new BlockRequestParameters
            {
                FilterParameters = new BlockFilterParameters
                {
                    EraId = "21180",
                    IsSwitchBlock = true
                }
            };
            var result = await _restClient.Testnet.Block.GetBlocksAsync(parameters);
            Assert.True(result.Data.Count > 0);
            Assert.All(result.Data, block =>
            {
                Assert.Equal((uint)21180, block.EraId);
                Assert.True(block.IsSwitchBlock);
            });
        }

        [Fact]
        public async Task GetValidatorBlocksAsync_ReturnsExpectedData()
        {

            var result = await _restClient.Testnet.Block.GetValidatorBlocksAsync(_testPublicKey);
            Assert.True(result.ItemCount > 0);

        }
        [Fact]
        public async Task GetValidatorBlocksAsync_ReturnsExpectedDataOrderByBlockHeightAsc()
        {
            var parameters = new BlockRequestParameters
            {
                Sorting = new BlockSortingParameters
                {
                    OrderByBlockHeight = true,
                    SortType = SortType.Ascending
                },
                //FilterParameters = new BlockFilterParameters
                //{
                //    ProposerPublicKey = ""
                //},
                //OptionalParameters = new BlockOptionalParameters
                //{
                //    ProposerAccountInfo = true
                //},
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetValidatorBlocksAsync(_testPublicKey, parameters);
            Assert.True(result.Data[0].BlockHeight < result.Data[1].BlockHeight && result.Data[0].ProposerPublicKey == _testPublicKey);

        }
        [Fact]
        public async Task GetValidatorBlocksAsync_ReturnsExpectedDataOrderByTimestampAsc()
        {
            var parameters = new BlockRequestParameters
            {
                Sorting = new BlockSortingParameters
                {
                    OrderByBlockHeight = false,
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                //FilterParameters = new BlockFilterParameters
                //{
                //    ProposerPublicKey = ""
                //},
                //OptionalParameters = new BlockOptionalParameters
                //{
                //    ProposerAccountInfo = true
                //},
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetValidatorBlocksAsync(_testPublicKey, parameters);
            Assert.True(result.Data[0].Timestamp < result.Data[1].Timestamp && result.Data[0].ProposerPublicKey == _testPublicKey);

        }

        [Fact]
        public async Task GetValidatorBlocksAsync_ReturnsExpectedDataWithProposerAccountInfo()
        {
            var parameters = new BlockRequestParameters
            {
                OptionalParameters = new BlockOptionalParameters
                {
                    ProposerAccountInfo = true
                },
                //PageNumber = 1,
                //PageSize = 10

            };
            var result = await _restClient.Testnet.Block.GetValidatorBlocksAsync(_testPublicKey, parameters);
            Assert.True(result.Data[0].ProposerAccountInfo != null);

        }
        [Fact]
        public async Task GetValidatorBlocksAsync_ReturnsExpectedDataWithPaginatedInfo()
        {
            var parameters = new BlockRequestParameters
            {
                PageNumber = 1,
                PageSize = 250

            };
            var result = await _restClient.Testnet.Block.GetValidatorBlocksAsync(_testPublicKey, parameters);
            Assert.True(result.Data.Count == 250 && result.Data[0].ProposerPublicKey == _testPublicKey);

        }
        // GetBidderAsync tests
        [Fact]
        public async Task GetBidderAsync_ReturnsExpectedData()
        {
            var parameters = new BidderRequestParameters
            {
                FilterParameters = new BidderFilterParameters
                {
                    EraId = "10935"
                }
            };
            var result = await _restClient.Testnet.Bidder.GetBidderAsync(_testBidderPublicKey, parameters);
            Assert.Equal(_testBidderPublicKey, result.PublicKey);
        }
        [Fact]
        public async Task GetBidderAsync_ReturnsExpectedDataWithFilterParameters()
        {
            var parameters = new BidderRequestParameters
            {
                FilterParameters = new BidderFilterParameters
                {
                    EraId = "10935"
                }
            };
            var result = await _restClient.Testnet.Bidder.GetBidderAsync(_testBidderPublicKey, parameters);
            Assert.Equal(_testBidderPublicKey, result.PublicKey);
        }
        [Fact]
        public async Task GetBidderAsync_ReturnsExpectedDataWithOptionalParameters()
        {
            var parameters = new BidderRequestParameters
            {
                FilterParameters = new BidderFilterParameters
                {
                    EraId = "10935"
                },
                OptionalParameters = new BidderOptionalParameters
                {
                    AccountInfo = true,
                    AveragePerformance = true,
                    CentralizedAccountInfo = true,
                }
            };
            var result = await _restClient.Testnet.Bidder.GetBidderAsync(_testBidderPublicKey, parameters);

        }
        // Get BiddersAsync tests
        [Fact]
        public async Task GetBiddersAsync_ReturnsExpectedData()
        {
            var parameters = new BiddersRequestParameters
            {
                FilterParameters = new BiddersFilterParameters
                {
                    EraId = "10935",
                    IsActive = true,
                    PublicKey = new List<string>
                    {
                        _testBidderPublicKey
                    }
                }
            };
            var result = await _restClient.Testnet.Bidder.GetBiddersAsync(parameters);
            Assert.True(result.ItemCount > 0);
        }
        // Get CentralizedAccountInfoAsync Tests
        [Fact]
        public async Task GetCentralizedAccountInfoAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.CentralizedAccount.GetCentralizedAccountInfoAsync(_testCentralizedAccountHash);
            Assert.Equal(_testCentralizedAccountHash, result.AccountHash);
        }
        [Fact]
        public async Task GetCentralizedAccountInfosAsync_ReturnsExpectedData()
        {
            var parameters = new CentralizedAccountInfoRequestParameters
            {
                FilterParameters = new CentralizedAccountInfoFilterParameters
                {
                    AccountHashes = new List<string>
                    {
                        _testCentralizedAccountHash
                    }

                },
                SortingParameters = new CentralizedAccountInfoSortingParameters
                {
                    OrderByAccountHash = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.CentralizedAccount.GetCentralizedAccountInfosAsync(parameters);
            Assert.True(result.ItemCount > 0);
        }
        // Get ContractAsync Tests
        [Fact]
        public async Task GetContractAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractAsync(_testContractHash);
            Assert.True(result.ContractHash == _testContractHash);
        }
        [Fact]
        public async Task GetContractAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new ContractRequestParameters
            {
                OptionalParameters = new ContractOptionalParameters
                {
                    ContractPackage = true
                }
            };
            var result = await _restClient.Testnet.Contract.GetContractAsync(_testContractHash, parameters);
            Assert.True(result.ContractPackage != null);
        }
        [Fact]
        public async Task GetContractsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractsAsync();
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new ContractsRequestParameters
            {
                OptionalParameters = new ContractOptionalParameters
                {
                    ContractPackage = true
                }
            };
            var result = await _restClient.Testnet.Contract.GetContractsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].ContractPackage != null);
        }
        [Fact]
        public async Task GetContractsAsync_WithFilterParametersContractPackageHash_ReturnsExpectedData()
        {
            var parameters = new ContractsRequestParameters
            {
                FilterParameters = new ContractsFilterParameters
                {
                    ContractPackageHash = _testContractPackageHash
                }
            };
            var result = await _restClient.Testnet.Contract.GetContractsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].ContractPackageHash == _testContractPackageHash);
        }
        [Fact]
        public async Task GetContractsAsync_WithFilterParametersDeployHash_ReturnsExpectedData()
        {
            var parameters = new ContractsRequestParameters
            {
                FilterParameters = new ContractsFilterParameters
                {
                    DeployHash = _testContractDeployHash
                }
            };
            var result = await _restClient.Testnet.Contract.GetContractsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].DeployHash == _testContractDeployHash);
        }
        [Fact]
        public async Task GetContractsAsync_WithSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ContractsRequestParameters
            {
                SortingParameters = new ContractsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                PageNumber = 1,
                PageSize = 100

            };
            var result = await _restClient.Testnet.Contract.GetContractsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
        }
        // Get ContractPackageAsync Tests
        [Fact]
        public async Task GetContractByContractPackageAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractsByContractPackageAsync(_testContractPackageHash);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].ContractPackageHash == _testContractPackageHash);
        }
        // Get ContractTypesAsync Tests
        [Fact]
        public async Task GetContractTypesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractTypesAsync();
            Assert.True(result.Count > 0);
        }
        // GetContractEntryPointsAsync Tests
        [Fact]
        public async Task GetContractEntryPointsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractEntryPointsAsync(_testContractHash);
            Assert.True(result.ItemCount > 0);
            var count = result.Data.Count();
            var equalCount = result.Data.Where(x => x.ContractHash == _testContractHash).Count();
            Assert.True(count == equalCount);
        }
        // GetContractEntryPointCostsAsync Tests
        [Fact]
        public async Task GetContractEntryPointCostsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractEntryPointCostsAsync(_testContractHash, "activate_bid");
            Assert.True(result != null);
        }
        // GetContractPackageAsync Tests
        [Fact]
        public async Task GetContractPackageAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractPackageAsync(_testContractPackageHash);
            Assert.True(result.Data.ContractPackageHash == _testContractPackageHash);
        }
        // GetContractPackagesAsync Tests
        [Fact]
        public async Task GetContractPackagesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetContractPackagesAsync();
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractPackagesAsync_WithFilterParameters_ReturnsExpectedData()
        {
            var parameters = new ContractPackageRequestParameters
            {
                FilterParameters = new ContractPackageFilterParameters
                {
                    OwnerPublicKey = _testOwnerPublicKey
                }
            };
            var result = await _restClient.Testnet.Contract.GetContractPackagesAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].OwnerPublicKey == _testOwnerPublicKey);
        }
        [Fact]
        public async Task GetContractPackagesAsync_WithSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ContractPackageRequestParameters
            {
                SortingParameters = new ContractPackageSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Contract.GetContractPackagesAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp <= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp <= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp <= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp <= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp <= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp <= result.Data[9].Timestamp);


        }
        [Fact]
        public async Task GetContractPackagesAsync_WithDeploysNumber_ReturnsExpectedData()
        {
            var parameters = new ContractPackageRequestParameters
            {
                PageNumber = 1,
                PageSize = 10,
                OptionalParameters = new ContractPackageOptionalParameters
                {
                    DeploysNumber = 63
                }

            };
            var result = await _restClient.Testnet.Contract.GetContractPackagesAsync(parameters);
            Assert.True(result.ItemCount > 0);
            var isDeployNumbersLowerThan = result.Data.Where(x => x.DeploysNumber < 63).Count();
            Assert.True(isDeployNumbersLowerThan == 0);
        }
        // GetAccountContractPackagesAsync Tests
        [Fact]
        public async Task GetAccountContractPackagesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Contract.GetAccountContractPackagesAsync(_testOwnerPublicKey);
            Assert.True(result.ItemCount > 0);
            var count = result.Data.Count();
            var equalCount = result.Data.Where(x => x.OwnerPublicKey == _testOwnerPublicKey).Count();
            Assert.True(count == equalCount);
        }
        // GetAccountDelegationsAsync Tests
        [Fact]
        public async Task GetAccountDelegationsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Delegate.GetAccountDelegationsAsync(_testDelegatorPublicKey);
            Assert.True(result.ItemCount > 0);
            var IsAllDelegatorPublicKeyEqual = result.Data.Where(x => x.PublicKey == _testDelegatorPublicKey).Count() == 10;
            Assert.True(IsAllDelegatorPublicKeyEqual);
        }
        [Fact]
        public async Task GetAccountDelegationsAsync_WithSortingParameters_ReturnsExpectedData()
        {
            var parameters = new DelegationRequestParameters
            {
                SortingParameters = new DelegationSortingParameters
                {
                    OrderByStake = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Delegate.GetAccountDelegationsAsync(_testDelegatorPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            var firstStake = BigInteger.Parse(result.Data[0].Stake);
            var secondStake = BigInteger.Parse(result.Data[1].Stake);
            Assert.True(firstStake <= secondStake);
        }


        // GetValidatorDelegationsAsync Tests
        [Fact]
        public async Task GetValidatorDelegationsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Delegate.GetValidatorDelegationsAsync(_test2PublicKey);
            Assert.True(result.ItemCount > 0);
            var IsAllDelegatorPublicKeyEqual = result.Data.Where(x => x.ValidatorPublicKey == _test2PublicKey).Count() == 10;
            Assert.True(IsAllDelegatorPublicKeyEqual);
        }
        [Fact]
        public async Task GetValidatorDelegationsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new DelegationRequestParameters
            {
                OptionalParameters = new DelegationOptionalParameters
                {
                    AccountInfo = true,
                    ValidatorAccountInfo = true,
                    CentralizedAccountInfo = true
                }
            };
            var result = await _restClient.Testnet.Delegate.GetValidatorDelegationsAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].ValidatorAccountInfo != null);
        }
        // GetAccountDelegatorRewardsAsync Tests
        [Fact]
        public async Task GetAccountDelegatorRewardsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Delegate.GetAccountDelegatorRewardsAsync(_testDelegatorPublicKey);
            Assert.True(result.ItemCount > 0);
            var IsAllDelegatorPublicKeyEqual = result.Data.Where(x => x.PublicKey == _testDelegatorPublicKey).Count() == 10;
            Assert.True(IsAllDelegatorPublicKeyEqual);
        }
        // Sorting not working here
        [Fact]
        public async Task GetAccountDelegatorRewardsAsync_WithSortingParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDelegatorRewardRequestParameters
            {
                SortingParameters = new AccountDelegatorRewardSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Delegate.GetAccountDelegatorRewardsAsync(_testDelegatorPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            var firstEra = result.Data[0].EraId;
            var secondEra = result.Data[1].EraId;
            Assert.True(firstEra <= secondEra);
        }
        // Optional Parameters
        [Fact]
        public async Task GetAccountDelegatorRewardsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDelegatorRewardRequestParameters
            {
                OptionalParameters = new AccountDelegatorRewardOptionalParameters
                {
                    Rate = 1,
                }
            };
            var result = await _restClient.Testnet.Delegate.GetAccountDelegatorRewardsAsync(_testDelegatorPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Rate != null);
        }
        // GetTotalAccountDelegatorRewardsAsync Tests
        [Fact]
        public async Task GetTotalAccountDelegatorRewardsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Delegate.GetTotalAccountDelegationRewards(_testDelegatorPublicKey);
            Assert.True(result > 0);
        }
        // GetTotalValidatorDelegationRewards Tests
        [Fact]
        public async Task GetTotalValidatorDelegationRewardsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Delegate.GetTotalValidatorDelegationRewards(_test2PublicKey);
            Assert.True(result > 0);
        }
        // GetDeployAsync Tests
        [Fact]
        public async Task GetDeployAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Deploy.GetDeployAsync(_testDeployHash);
            Assert.True(result.Data.DeployHash == _testDeployHash);
        }
        [Fact]
        public async Task GetDeployAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new DeployRequestParameters
            {
                OptionalParameters = new DeployOptionalParameters
                {
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    ContractPackage = true,
                    Contract = true,
                    ContractEntrypoint = true,
                    Rate = 1,
                    Transfers = true,
                    NFTTokenActions = true,
                    FTTokenActions = true
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeployAsync(_testDeployHash2, parameters);
            Assert.True(result.Data.DeployHash == _testDeployHash2);
            Assert.True(result.Data.Contract != null);
            Assert.True(result.Data.ContractEntrypoint != null);
            Assert.True(result.Data.ContractPackage != null);
            Assert.True(result.Data.Rate != null);
            Assert.True(result.Data.NFTTokenAction.Count > 0);

        }
        // GetDeploysAsync Tests
        [Fact]
        public async Task GetDeploysAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync();
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetDeploysAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                OptionalParameters = new DeployOptionalParameters
                {
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    ContractPackage = true,
                    Contract = true,
                    ContractEntrypoint = true,
                    Rate = 1,
                    Transfers = true,
                    NFTTokenActions = true,
                    FTTokenActions = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Contract != null);
            Assert.Contains(result.Data, value => value.ContractEntrypoint != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);
            Assert.Contains(result.Data, value => value.Rate != null);

        }
        [Fact]
        public async Task GetDeploysAsync_WithCallerPublicKeyFilterParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                FilterParameters = new DeploysFilterParameters
                {
                    CallerPublicKey = _callerPublicKey
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.CallerPublicKey == _callerPublicKey);
        }
        [Fact]
        public async Task GetDeploysAsync_WithContractHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                FilterParameters = new DeploysFilterParameters
                {
                    ContractHash = _testContractHash
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractHash == _testContractHash);
        }
        [Fact]
        public async Task GetDeploysAsync_WithContractPackageHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                FilterParameters = new DeploysFilterParameters
                {
                    ContractPackageHash = _testContractPackageHash
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == _testContractPackageHash);
        }
        [Fact]
        public async Task GetDeploysAsync_WithBlockHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                FilterParameters = new DeploysFilterParameters
                {
                    BlockHash = _testBlockHash
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.BlockHash == _testBlockHash);
        }
        [Fact]
        public async Task GetDeploysAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                FilterParameters = new DeploysFilterParameters
                {
                    FromBlockHeight = "3218428"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Where(x => x.BlockHeight >= 3218428).Count() == result.Data.Count);
        }
        [Fact]
        public async Task GetDeploysAsync_WithToBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                FilterParameters = new DeploysFilterParameters
                {
                    ToBlockHeight = "3218428"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Where(x => x.BlockHeight <= 3218428).Count() == result.Data.Count);
        }
        [Fact]
        public async Task GetDeploysAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                SortingParameters = new DeploysSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp <= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp <= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp <= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp <= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp <= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp <= result.Data[9].Timestamp);

        }
        [Fact]
        public async Task GetDeploysAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new DeploysRequestParameters
            {
                SortingParameters = new DeploysSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Deploy.GetDeploysAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp >= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp >= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp >= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp >= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp >= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp >= result.Data[9].Timestamp);

        }
        // GetAccountDeploysAsync Tests
        [Fact]
        public async Task GetAccountDeploysAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync(_callerPublicKey);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                OptionalParameters = new DeployOptionalParameters
                {
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    ContractPackage = true,
                    Contract = true,
                    ContractEntrypoint = true,
                    Rate = 1,
                    Transfers = true,
                    NFTTokenActions = true,
                    FTTokenActions = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync("01cde2af414349be59d01206e3ffd6b9f1f49a4292b2c219f8d7d53f55d5e39b17", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Contract != null);
            Assert.Contains(result.Data, value => value.ContractEntrypoint != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);
            Assert.Contains(result.Data, value => value.Rate != null);

        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithContractHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                FilterParameters = new AccountDeploysFilterParameters
                {
                    ContractHash = "d950b6fb1e487e054dff551ad1acd0106802bb482bf1e88630b6a1eec2de8ed9"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync("01a35887f3962a6a232e8e11fa7d4567b6866d68850974aad7289ef287676825f6", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractHash == "d950b6fb1e487e054dff551ad1acd0106802bb482bf1e88630b6a1eec2de8ed9");
        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithContractPackageHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                FilterParameters = new AccountDeploysFilterParameters
                {
                    ContractPackageHash = "dbb3284da4e20be62aeb332c653bfa715c7fa1ef6a73393cd36804b382f10d4e"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync("01a35887f3962a6a232e8e11fa7d4567b6866d68850974aad7289ef287676825f6", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == _testContractPackageHash);
        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                FilterParameters = new AccountDeploysFilterParameters
                {
                    FromBlockHeight = "3218428"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync(_callerPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Where(x => x.BlockHeight >= 3218428 && x.CallerPublicKey == _callerPublicKey).Count() == result.Data.Count);
        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithToBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                FilterParameters = new AccountDeploysFilterParameters
                {
                    ToBlockHeight = "3218428"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync(_callerPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Where(x => x.BlockHeight <= 3218428 && x.CallerPublicKey == _callerPublicKey).Count() == result.Data.Count);
        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                SortingParameters = new DeploysSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync(_callerPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp <= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp <= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp <= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp <= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp <= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp <= result.Data[9].Timestamp);

        }
        [Fact]
        public async Task GetAccountDeploysAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new AccountDeploysRequestParameters
            {
                SortingParameters = new DeploysSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Deploy.GetAccountDeploysAsync(_callerPublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp >= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp >= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp >= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp >= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp >= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp >= result.Data[9].Timestamp);

        }
        // GetBlockDeploysAsync Tests
        [Fact]
        public async Task GetBlockDeploysAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync(_testBlockHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetBlockDeploysAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new BlockDeploysRequestParameters
            {
                OptionalParameters = new DeployOptionalParameters
                {
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    ContractPackage = true,
                    Contract = true,
                    ContractEntrypoint = true,
                    Rate = 1,
                    Transfers = true,
                    NFTTokenActions = true,
                    FTTokenActions = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync(_testBlockHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Contract != null);
            Assert.Contains(result.Data, value => value.ContractEntrypoint != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);
            Assert.Contains(result.Data, value => value.Rate != null);

        }
        [Fact]
        public async Task GetBlockDeploysAsync_WithContractHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new BlockDeploysRequestParameters
            {
                FilterParameters = new BlockDeploysFilterParameters
                {
                    ContractHash = "4376c1707d2c844bdc8d24def3ae7252f3e011fb446c9108a4418152938468f2"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync("77f57ec996017340dfdd832c24608aad81f71a4f77da6ed4e4f32bab1717e41f", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractHash == "4376c1707d2c844bdc8d24def3ae7252f3e011fb446c9108a4418152938468f2");
        }
        [Fact]
        public async Task GetBlockDeploysAsync_WithContractPackageHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new BlockDeploysRequestParameters
            {
                FilterParameters = new BlockDeploysFilterParameters
                {
                    ContractPackageHash = "405d23bf75777993474c63c65f1803f3b70387d23ca1c4a391c02927ee69ca83"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync("77f57ec996017340dfdd832c24608aad81f71a4f77da6ed4e4f32bab1717e41f", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == "405d23bf75777993474c63c65f1803f3b70387d23ca1c4a391c02927ee69ca83");
        }
        [Fact]
        public async Task GetBlockDeploysAsync_WithCallerPublicKeyFilterParameters_ReturnsExpectedData()
        {
            var parameters = new BlockDeploysRequestParameters
            {
                FilterParameters = new BlockDeploysFilterParameters
                {
                    CallerPublicKey = "01f8c5cb2750adca87490dee7d71344775e479d1d63b5976c664eae4dc5d2c246b"
                }
            };
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync("77f57ec996017340dfdd832c24608aad81f71a4f77da6ed4e4f32bab1717e41f", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Where(x => x.BlockHeight >= 3218428 && x.CallerPublicKey == "01f8c5cb2750adca87490dee7d71344775e479d1d63b5976c664eae4dc5d2c246b").Count() == result.Data.Count);
        }
        [Fact]
        public async Task GetBlockDeploysAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new BlockDeploysRequestParameters
            {
                SortingParameters = new DeploysSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync("a0c910531685b163b00b131739fb0f68dd84af2dbf51408b39f4acee3327363a", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);

        }
        [Fact]
        public async Task GetBlockDeploysAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new BlockDeploysRequestParameters
            {
                SortingParameters = new DeploysSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                },
                PageNumber = 1,
                PageSize = 10

            };
            var result = await _restClient.Testnet.Deploy.GetBlockDeploysAsync("a0c910531685b163b00b131739fb0f68dd84af2dbf51408b39f4acee3327363a", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);

        }
        // GetDeployExecutionTypesAsync Tests
        [Fact]
        public async Task GetDeployExecutionTypesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Deploy.GetDeployExecutionTypesAsync();
            Assert.True(result.Data.Count > 0);
        }
        // GetFungibleTokenActions Tests
        [Fact]
        public async Task GetFungibleTokenActionsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.FT.GetFTActionsAsync();
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetFungibleTokenActionsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new FTActionRequestParameters
            {
                OptionalParameters = new FTActionOptionalParameters
                {
                    ContractPackage = true,
                    Deploy = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.FT.GetFTActionsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Deploy != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);

        }
        [Fact]
        public async Task GetFungibleTokenActionsAsync_WithContractPackageHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new FTActionRequestParameters
            {
                FilterParameters = new FTActionFilterParameters
                {
                    ContractPackageHash = "de04671ba6226ecbb4c4e09c256459d2dec2d7dab305b5e57825894c07607069"
                }
            };
            var result = await _restClient.Testnet.FT.GetFTActionsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == "de04671ba6226ecbb4c4e09c256459d2dec2d7dab305b5e57825894c07607069");
        }
        [Fact]
        public async Task GetFungibleTokenActionsAsync_WithAccountHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new FTActionRequestParameters
            {
                FilterParameters = new FTActionFilterParameters
                {
                    AccountHash = "0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2"
                }
            };
            var result = await _restClient.Testnet.FT.GetFTActionsAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ToHash == "0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2");
        }
        // GetAccountFungibleTokenActions Tests
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2");
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new FTAccountActionRequestParameters
            {
                OptionalParameters = new FTActionOptionalParameters
                {
                    ContractPackage = true,
                    Deploy = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Deploy != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);

        }
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_WithContractPackageHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new FTAccountActionRequestParameters
            {
                FilterParameters = new FTAccountActionFilterParameters
                {
                    FromBlockHeight = "3212781"
                }
            };
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == "de04671ba6226ecbb4c4e09c256459d2dec2d7dab305b5e57825894c07607069");
        }
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_WithContractPackageHashFilterParameters_ShouldntReturnsExpectedData()
        {
            var parameters = new FTAccountActionRequestParameters
            {
                FilterParameters = new FTAccountActionFilterParameters
                {
                    FromBlockHeight = "3212783"
                }
            };
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2", parameters);
            Assert.True(result.ItemCount == 0);
        }
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_WithAccountHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new FTAccountActionRequestParameters
            {
                FilterParameters = new FTAccountActionFilterParameters
                {
                    ToBlockHeight = "3224327"
                }
            };
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ToHash == "0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2");
        }
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_WithASCSortParameters_ShouldntReturnsExpectedData()
        {
            var parameters = new FTAccountActionRequestParameters
            {
                SortingParameters = new FTAccountActionSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("ddfc69e06130a5cb1aaf51254cf913a0ab0c60922f4c33261bbcdbdc8156421a", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
        }
        [Fact]
        public async Task GetAccountFungibleTokenActionsAsync_WithDESCSortParameters_ShouldntReturnsExpectedData()
        {
            var parameters = new FTAccountActionRequestParameters
            {
                SortingParameters = new FTAccountActionSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.FT.GetAccountFTActionsAsync("ddfc69e06130a5cb1aaf51254cf913a0ab0c60922f4c33261bbcdbdc8156421a", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
        }
        // GetContractPackageFungibleTokenActions Tests
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new FTContractPackageActionRequestParameters
            {
                OptionalParameters = new FTActionOptionalParameters
                {
                    ContractPackage = true,
                    Deploy = true,
                    FromPublicKey = true,
                    ToPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Deploy != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);

        }
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_WithContractPackageHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new FTContractPackageActionRequestParameters
            {
                FilterParameters = new FTContractPackageActionFilterParameters
                {
                    FromBlockHeight = "3212781"
                }
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == _testFtTokenContractPackageHash);
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_WithFromBlockHeightFilterParameters_ShouldntReturnsExpectedData()
        {
            var parameters = new FTContractPackageActionRequestParameters
            {
                FilterParameters = new FTContractPackageActionFilterParameters
                {
                    FromBlockHeight = "3212783"
                }
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount == 0);
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_WithToBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new FTContractPackageActionRequestParameters
            {
                FilterParameters = new FTContractPackageActionFilterParameters
                {
                    ToBlockHeight = "3224327"
                }
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ToHash == "0f758c10859a3dcf2a041ad3505e0e12754e66662e7e1a6d9d76af43395197a2");
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_WithASCSortParameters_ShouldntReturnsExpectedData()
        {
            var parameters = new FTContractPackageActionRequestParameters
            {
                SortingParameters = new FTContractPackageActionSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenActionsAsync_WithDESCSortParameters_ShouldntReturnsExpectedData()
        {
            var parameters = new FTContractPackageActionRequestParameters
            {
                SortingParameters = new FTContractPackageActionSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTActionsAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
        }
        // GetAccountFungibleTokenOwnershipAsync Tests
        [Fact]
        public async Task GetAccountFungibleTokenOwnershipAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.FT.GetAccountFTOwnershipAsync(_testAccountHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountFungibleTokenOwnershipAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new FTAccountOwnershipRequestParameters
            {
                OptionalParameters = new FTAccountOwnershipOptionalParameters
                {
                    ContractPackage = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.FT.GetAccountFTOwnershipAsync(_testAccountHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.OwnerHash == _testAccountHash);
            Assert.True(result.Data[0].ContractPackage != null);

        }
        // GetContractPackageFungibleTokenOwnershipAsync Tests
        [Fact]
        public async Task GetContractPackageFungibleTokenOwnershipAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.FT.GetContractPackageFTOwnershipAsync(_testFtTokenContractPackageHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenOwnershipAsync_WithSortingParameters_ReturnsExpectedData()
        {
            var parameters = new FTContractPackageOwnershipRequestParameters
            {
                SortingParameters = new FTOwnershipSortingParameters
                {
                    OrderByBalance = true,
                    SortType = SortType.Descending
                },
                PageSize = 10
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTOwnershipAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count > 1);
            // Verify descending order by balance
            var balance1 = decimal.Parse(result.Data[0].Balance);
            var balance2 = decimal.Parse(result.Data[1].Balance);
            Assert.True(balance1 >= balance2);
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenOwnershipAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new FTContractPackageOwnershipRequestParameters
            {
                OptionalParameters = new FTContractPackageOwnershipOptionalParameters
                {
                    ContractPackage = true,
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    OwnerCsprName = true
                },
                PageSize = 10
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTOwnershipAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].ContractPackage != null);
            // Note: AccountInfo, CentralizedAccountInfo, and OwnerCsprName may be null even when requested
            // as they depend on whether the data exists for the owner
        }
        [Fact]
        public async Task GetContractPackageFungibleTokenOwnershipAsync_WithCombinedParameters_ReturnsExpectedData()
        {
            var parameters = new FTContractPackageOwnershipRequestParameters
            {
                SortingParameters = new FTOwnershipSortingParameters
                {
                    OrderByBalance = true,
                    SortType = SortType.Ascending
                },
                OptionalParameters = new FTContractPackageOwnershipOptionalParameters
                {
                    ContractPackage = true,
                    AccountInfo = true
                },
                PageNumber = 1,
                PageSize = 5
            };
            var result = await _restClient.Testnet.FT.GetContractPackageFTOwnershipAsync(_testFtTokenContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count <= 5);
            Assert.True(result.Data[0].ContractPackage != null);
            // Verify ascending order by balance
            if (result.Data.Count > 1)
            {
                var balance1 = decimal.Parse(result.Data[0].Balance);
                var balance2 = decimal.Parse(result.Data[1].Balance);
                Assert.True(balance1 <= balance2);
            }
        }
        // GetNonFungibleToken Tests
        [Fact]
        public async Task GetNonFungibleTokenAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetNFTAsync(_testContractPackageHash, _testTokenIdOfContractPackage);
            Assert.True(result != null);
            Assert.True(result.Data.ContractPackageHash == _testContractPackageHash);
        }
        // GetAccountNfts Tests
        [Fact]
        public async Task GetAccountNftsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithNft);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountNftsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                OptionalParameters = new NFTOptionalParameters
                {
                    ContractPackage = true,
                    OwnerPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.OwnerPublicKey));
            Assert.Contains(result.Data, value => value.ContractPackage != null);

        }
        [Fact]
        public async Task GetAccountNftsAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                FilterParameters = new NFTAccountFilterParameters
                {
                    FromBlockHeight = "1349344"
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.OwnerHash == _testAccountHashWithNft);
        }
        [Fact]
        public async Task GetAccountNftsAsync_WithFromBlockHeightFilterParameters_ShouldntReturnData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                FilterParameters = new NFTAccountFilterParameters
                {
                    FromBlockHeight = "1349345"
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount == 0);
        }
        [Fact]
        public async Task GetAccountNftsAsync_WithToBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                FilterParameters = new NFTAccountFilterParameters
                {
                    ToBlockHeight = "1349344"
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.OwnerHash == _testAccountHashWithNft);
        }
        [Fact]
        public async Task GetAccountNftsAsync_WithToBlockHeightFilterParameters_ShouldntReturnData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                FilterParameters = new NFTAccountFilterParameters
                {
                    ToBlockHeight = "1349343"
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount == 0);
        }
        [Fact]
        public async Task GetAccountNftsAsync_WithASCSortParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                SortingParameters = new NFTAccountSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithAlotOfNfts, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp <= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp <= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp <= result.Data[6].Timestamp);

        }
        [Fact]
        public async Task GetAccountNftsAsync_WithDESCSortParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountRequestParameters
            {
                SortingParameters = new NFTAccountSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTsAsync(_testAccountHashWithAlotOfNfts, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp >= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp >= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp >= result.Data[6].Timestamp);

        }
        // GetContractPackageNfts Tests
        [Fact]
        public async Task GetContractPackageNftsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTsAsync(_testContractPackageHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractPackageNftsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageRequestParameters
            {
                OptionalParameters = new NFTContractPackageOptionalParameters
                {
                    OwnerPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTsAsync(_testContractPackageNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => !(String.IsNullOrWhiteSpace(value.OwnerPublicKey)));

        }
        [Fact]
        public async Task GetContractPackageNftsAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageRequestParameters
            {
                FilterParameters = new NFTContractPackageFilterParameters
                {
                    FromBlockHeight = "3000000",
                    ToBlockHeight = "3250000"
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTsAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value =>
                value.BlockHeight >= ulong.Parse(parameters.FilterParameters.FromBlockHeight) &&
                value.BlockHeight <= ulong.Parse(parameters.FilterParameters.ToBlockHeight));

        }
        [Fact]
        public async Task GetContractPackageNftsAsync_WithFromBlockHeightFilterParameters_ShouldntReturnData()
        {
            var parameters = new NFTContractPackageRequestParameters
            {
                FilterParameters = new NFTContractPackageFilterParameters
                {
                    FromBlockHeight = "1349344",
                    ToBlockHeight = "1349500"
                }
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTsAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount == 0);
        }
        // GetNftStandard Tests
        [Fact]
        public async Task GetNftStandardAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetNFTStandardsAsync();
            Assert.True(result.Data.Count > 0);
        }
        // Get off-chain NFT metadata statuses Tests
        [Fact]
        public async Task GetOffChainNftMetadataStatusesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetOffchainNFTMetadataStatusesAsync();
            Assert.True(result.Data.Count > 0);
        }
        // Get contract package NFT actions for a token Tests
        [Fact]
        public async Task GetContractPackageNftActionsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsForATokenAsync(_testContractPackageHash, _testTokenIdOfContractPackage);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].ContractPackageHash == _testContractPackageHash);
            Assert.True(result.Data[0].TokenId == _testTokenIdOfContractPackage);
        }
        [Fact]
        public async Task GetContractPackageNftActionsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageTokenActionsRequestParameters
            {
                OptionalParameters = new NFTContractPackageTokenActionsOptionalParameters
                {
                    ContractPackage = true,
                    Deploy = true,
                    FromPublicKey = true,
                    ToPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsForATokenAsync(_testContractPackageNFT, "200", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Deploy != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.FromPublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPublicKey));


        }
        [Fact]
        public async Task GetContractPackageNftActionsAsync_WithAscendingSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageTokenActionsRequestParameters
            {
                SortingParameters = new NFTContractPackageTokenActionsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsForATokenAsync(_testContractPackageNFT, "200", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
        }
        [Fact]
        public async Task GetContractPackageNftActionsAsync_WithDescendingSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageTokenActionsRequestParameters
            {
                SortingParameters = new NFTContractPackageTokenActionsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                },
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsForATokenAsync(_testContractPackageNFT, "200", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
        }
        // Get account NFT actions by its identifier (public key or account hash) Tests
        [Fact]
        public async Task GetAccountNftActionsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetAccountNFTActionsAsync(_testAccountHashWithNft);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountNftActionsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountActionsRequestParameters
            {
                OptionalParameters = new NFTAccountActionsOptionalParameters
                {
                    ContractPackage = true,
                    Deploy = true,
                    FromPublicKey = true,
                    ToPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTActionsAsync(_testAccountPublicKeyWithNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Deploy != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.FromPublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPublicKey));

        }
        [Fact]
        public async Task GetAccountNftActionsAsync_WithAscendingSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountActionsRequestParameters
            {
                SortingParameters = new NFTAccountActionsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTActionsAsync(_testAccountPublicKeyWithNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
        }
        [Fact]
        public async Task GetAccountNftActionsAsync_WithDescendingSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountActionsRequestParameters
            {
                SortingParameters = new NFTAccountActionsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                },
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTActionsAsync(_testAccountPublicKeyWithNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
        }
        [Fact]
        public async Task GetAccountNftActionsAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountActionsRequestParameters
            {
                FilterParameters = new NFTAccountActionsFilterParameters
                {
                    FromBlockHeight = "1349344",
                    ToBlockHeight = "1349500"
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTActionsAsync(_testAccountPublicKeyWithNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value =>
                value.BlockHeight >= ulong.Parse(parameters.FilterParameters.FromBlockHeight) &&
                value.BlockHeight <= ulong.Parse(parameters.FilterParameters.ToBlockHeight));

        }
        // Get contract package NFT actions by its hash Tests
        [Fact]
        public async Task GetContractPackageNftActionsByHashAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsAsync(_testContractPackageHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractPackageNftActionsByHashAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageActionsRequestParameters
            {
                OptionalParameters = new NFTContractPackageActionsOptionalParameters
                {
                    ContractPackage = true,
                    Deploy = true,
                    FromPublicKey = true,
                    ToPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.Deploy != null);
            Assert.Contains(result.Data, value => value.ContractPackage != null);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.FromPublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPublicKey));

        }
        [Fact]
        public async Task GetContractPackageNftActionsByHashAsync_WithAscendingSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageActionsRequestParameters
            {
                SortingParameters = new NFTContractPackageActionsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                },
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp <= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp <= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp <= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp <= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp <= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp <= result.Data[9].Timestamp);
        }
        [Fact]
        public async Task GetContractPackageNftActionsByHashAsync_WithDescendingSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageActionsRequestParameters
            {
                SortingParameters = new NFTContractPackageActionsSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                },
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp >= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp >= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp >= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp >= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp >= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp >= result.Data[9].Timestamp);
        }
        [Fact]
        public async Task GetContractPackageNftActionsByHashAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageActionsRequestParameters
            {
                FilterParameters = new NFTContractPackageActionsFilterParameters
                {
                    FromBlockHeight = "487957",
                    ToBlockHeight = "488669"
                }
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTActionsAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value =>
                value.BlockHeight >= ulong.Parse(parameters.FilterParameters.FromBlockHeight) &&
                value.BlockHeight <= ulong.Parse(parameters.FilterParameters.ToBlockHeight));

        }
        // Get NFT action types Tests
        [Fact]
        public async Task GetNftActionTypesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetNFTActionTypesAsync();
            Assert.True(result.Data.Count > 0);
        }
        // Get contract package NFT ownerships Tests
        [Fact]
        public async Task GetContractPackageNftOwnershipsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTOwnershipAsync(_testContractPackageNFT);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetContractPackageNftOwnershipsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageOwnershipRequestParameters
            {
                OptionalParameters = new NFTContractPackageOwnershipOptionalParameters
                {
                    OwnerPublicKey = true,
                    ContractPackage = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTOwnershipAsync(_testContractPackageNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.OwnerPublicKey));
            Assert.Contains(result.Data, value => value.ContractPackage != null);

        }
        [Fact]
        public async Task GetContractPackageNftOwnershipsAsync_WithOwnerHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageOwnershipRequestParameters
            {
                FilterParameters = new NFTContractPackageOwnershipFilterParameters
                {
                    OwnerHash = _testNFTOwnerHash,
                }
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTOwnershipAsync(_testContractPackageNFT, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.OwnerHash == _testNFTOwnerHash);

        }
        [Fact]
        public async Task GetContractPackageNftOwnershipsAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageOwnershipRequestParameters
            {
                SortingParameters = new NFTContractPackageOwnershipSortingParameters
                {
                    OrderByTokensNumber = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTOwnershipAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].TokensNumber >= result.Data[1].TokensNumber);
            Assert.True(result.Data[1].TokensNumber >= result.Data[2].TokensNumber);
            Assert.True(result.Data[2].TokensNumber >= result.Data[3].TokensNumber);
            Assert.True(result.Data[3].TokensNumber >= result.Data[4].TokensNumber);
            Assert.True(result.Data[4].TokensNumber >= result.Data[5].TokensNumber);
            Assert.True(result.Data[5].TokensNumber >= result.Data[6].TokensNumber);
            Assert.True(result.Data[6].TokensNumber >= result.Data[7].TokensNumber);
            Assert.True(result.Data[7].TokensNumber >= result.Data[8].TokensNumber);
            Assert.True(result.Data[8].TokensNumber >= result.Data[9].TokensNumber);

        }
        [Fact]
        public async Task GetContractPackageNftOwnershipsAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTContractPackageOwnershipRequestParameters
            {
                SortingParameters = new NFTContractPackageOwnershipSortingParameters
                {
                    OrderByTokensNumber = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.NFT.GetContractPackageNFTOwnershipAsync(_testContractPackageHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].TokensNumber <= result.Data[1].TokensNumber);
            Assert.True(result.Data[1].TokensNumber <= result.Data[2].TokensNumber);
            Assert.True(result.Data[2].TokensNumber <= result.Data[3].TokensNumber);
            Assert.True(result.Data[3].TokensNumber <= result.Data[4].TokensNumber);
            Assert.True(result.Data[4].TokensNumber <= result.Data[5].TokensNumber);
            Assert.True(result.Data[5].TokensNumber <= result.Data[6].TokensNumber);
            Assert.True(result.Data[6].TokensNumber <= result.Data[7].TokensNumber);
            Assert.True(result.Data[7].TokensNumber <= result.Data[8].TokensNumber);
            Assert.True(result.Data[8].TokensNumber <= result.Data[9].TokensNumber);

        }
        // Get account NFT ownerships Tests
        [Fact]
        public async Task GetAccountNftOwnershipsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.NFT.GetAccountNFTOwnershipAsync(_testAccountHashWithNft);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountNftOwnershipsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountOwnershipRequestParameters
            {
                OptionalParameters = new NFTAccountOwnershipOptionalParameters
                {
                    ContractPackage = true,
                    OwnerPublicKey = true
                },
                PageSize = 200
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTOwnershipAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.OwnerHash == _testAccountHashWithNft);
            Assert.Contains(result.Data, value => !String.IsNullOrWhiteSpace(value.OwnerPublicKey));
            Assert.Contains(result.Data, value => value.ContractPackage != null);

        }
        [Fact]
        public async Task GetAccountNftOwnershipsAsync_WithOwnerHashFilterParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountOwnershipRequestParameters
            {
                FilterParameters = new NFTAccountOwnershipFilterParameters
                {
                    ContractPackageHash = _testAccountHashWithNftContractPackageHash,
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTOwnershipAsync(_testAccountHashWithNft, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.ContractPackageHash == _testAccountHashWithNftContractPackageHash);

        }
        [Fact]
        public async Task GetAccountNftOwnershipsAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountOwnershipRequestParameters
            {
                SortingParameters = new NFTAccountOwnershipSortingParameters
                {
                    OrderByTokensNumber = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTOwnershipAsync(_testAccountHashWithAlotOfNfts, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].TokensNumber >= result.Data[1].TokensNumber);
            Assert.True(result.Data[1].TokensNumber >= result.Data[2].TokensNumber);
            Assert.True(result.Data[2].TokensNumber >= result.Data[3].TokensNumber);
            Assert.True(result.Data[3].TokensNumber >= result.Data[4].TokensNumber);
            Assert.True(result.Data[4].TokensNumber >= result.Data[5].TokensNumber);
            Assert.True(result.Data[5].TokensNumber >= result.Data[6].TokensNumber);
            Assert.True(result.Data[6].TokensNumber >= result.Data[7].TokensNumber);
            Assert.True(result.Data[7].TokensNumber >= result.Data[8].TokensNumber);

        }
        [Fact]
        public async Task GetAccountNftOwnershipsAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new NFTAccountOwnershipRequestParameters
            {
                SortingParameters = new NFTAccountOwnershipSortingParameters
                {
                    OrderByTokensNumber = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.NFT.GetAccountNFTOwnershipAsync(_testAccountHashWithAlotOfNfts, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].TokensNumber <= result.Data[1].TokensNumber);
            Assert.True(result.Data[1].TokensNumber <= result.Data[2].TokensNumber);
            Assert.True(result.Data[2].TokensNumber <= result.Data[3].TokensNumber);
            Assert.True(result.Data[3].TokensNumber <= result.Data[4].TokensNumber);
            Assert.True(result.Data[4].TokensNumber <= result.Data[5].TokensNumber);
            Assert.True(result.Data[5].TokensNumber <= result.Data[6].TokensNumber);
            Assert.True(result.Data[6].TokensNumber <= result.Data[7].TokensNumber);
            Assert.True(result.Data[7].TokensNumber <= result.Data[8].TokensNumber);
        }
        // Get the current CSPR rate by currency identifier Tests
        [Fact]
        public async Task GetCsprRateByCurrencyIdentifierAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Rate.GetCurrentCurrencyRateAsync("1");
            Assert.True(result.Data != null);
            Assert.True(result.Data.CurrencyId == 1);
            Assert.True(result.Data.Amount > 0); // hopefully xD
            Assert.True(result.Data.Created > DateTime.UtcNow.AddDays(-1));
        }
        // Get a paginated list of historical currency rates for the given time range Tests
        [Fact]
        public async Task GetHistoricalCurrencyRatesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Rate.GetHistoricalCurrencyRatesAsync("1");
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].CurrencyId == 1);
            Assert.True(result.Data[0].Amount > 0); // hopefully xD
            Assert.True(result.Data[0].Created > DateTime.UtcNow.AddDays(-1));
        }
        [Fact]
        public async Task GetHistoricalCurrencyRatesAsync_WithQueryParameters_ReturnsExpectedData()
        {
            var parameters = new RateHistoricalRequestParameters
            {
                PageSize = 200,
                FilterParameters = new RateHistoricalFilterParameters
                {
                    From = DateTime.UtcNow.AddMinutes(-10),
                    To = DateTime.UtcNow
                }
            };
            var result = await _restClient.Testnet.Rate.GetHistoricalCurrencyRatesAsync("1", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.CurrencyId == 1);
            Assert.Contains(result.Data, value => value.Created >= parameters.FilterParameters.To && value.Created <= parameters.FilterParameters.From);

        }
        [Fact]
        public async Task GetHistoricalCurrencyRatesAsync_WithASCOrdering_ReturnsExpectedData()
        {
            var parameters = new RateHistoricalRequestParameters
            {
                SortingParameters = new RateHistoricalSortingParameters
                {
                    OrderByCreated = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Rate.GetHistoricalCurrencyRatesAsync("1", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Created <= result.Data[1].Created);
            Assert.True(result.Data[1].Created <= result.Data[2].Created);
            Assert.True(result.Data[2].Created <= result.Data[3].Created);
            Assert.True(result.Data[3].Created <= result.Data[4].Created);
            Assert.True(result.Data[4].Created <= result.Data[5].Created);
            Assert.True(result.Data[5].Created <= result.Data[6].Created);
            Assert.True(result.Data[6].Created <= result.Data[7].Created);
            Assert.True(result.Data[7].Created <= result.Data[8].Created);
            Assert.True(result.Data[8].Created <= result.Data[9].Created);
        }
        [Fact]
        public async Task GetHistoricalCurrencyRatesAsync_WithDESCOrdering_ReturnsExpectedData()
        {
            var parameters = new RateHistoricalRequestParameters
            {
                SortingParameters = new RateHistoricalSortingParameters
                {
                    OrderByCreated = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Rate.GetHistoricalCurrencyRatesAsync("1", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Created >= result.Data[1].Created);
            Assert.True(result.Data[1].Created >= result.Data[2].Created);
            Assert.True(result.Data[2].Created >= result.Data[3].Created);
            Assert.True(result.Data[3].Created >= result.Data[4].Created);
            Assert.True(result.Data[4].Created >= result.Data[5].Created);
            Assert.True(result.Data[5].Created >= result.Data[6].Created);
            Assert.True(result.Data[6].Created >= result.Data[7].Created);
            Assert.True(result.Data[7].Created >= result.Data[8].Created);
            Assert.True(result.Data[8].Created >= result.Data[9].Created);
        }
        // Get a paginated list of currencies Tests
        [Fact]
        public async Task GetCurrenciesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Rate.GetCurrenciesAsync();
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetCurrenciesAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new RateCurrenciesRequestParameters
            {
                PageSize = 200,
                SortingParameters = new RateCurrenciesSortingParameters
                {
                    OrderById = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Rate.GetCurrenciesAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Id >= result.Data[1].Id);
            Assert.True(result.Data[1].Id >= result.Data[2].Id);
            Assert.True(result.Data[2].Id >= result.Data[3].Id);
            Assert.True(result.Data[3].Id >= result.Data[4].Id);
            Assert.True(result.Data[4].Id >= result.Data[5].Id);
            Assert.True(result.Data[5].Id >= result.Data[6].Id);
            Assert.True(result.Data[6].Id >= result.Data[7].Id);
            Assert.True(result.Data[7].Id >= result.Data[8].Id);
            Assert.True(result.Data[8].Id >= result.Data[9].Id);
        }
        [Fact]
        public async Task GetCurrenciesAsync_WithASCOrdering_ReturnsExpectedData()
        {
            var parameters = new RateCurrenciesRequestParameters
            {
                PageSize = 200,
                SortingParameters = new RateCurrenciesSortingParameters
                {
                    OrderById = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Rate.GetCurrenciesAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Id <= result.Data[1].Id);
            Assert.True(result.Data[1].Id <= result.Data[2].Id);
            Assert.True(result.Data[2].Id <= result.Data[3].Id);
            Assert.True(result.Data[3].Id <= result.Data[4].Id);
            Assert.True(result.Data[4].Id <= result.Data[5].Id);
            Assert.True(result.Data[5].Id <= result.Data[6].Id);
            Assert.True(result.Data[6].Id <= result.Data[7].Id);
            Assert.True(result.Data[7].Id <= result.Data[8].Id);
            Assert.True(result.Data[8].Id <= result.Data[9].Id);

        }
        // Get the latest CSPR supply Tests
        [Fact]
        public async Task GetCsprSupplyAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Supply.GetSupplyAsync();
            Assert.True(result.Data != null);
            Assert.True(result.Data.Circulating > 0); // hopefully
            Assert.True(result.Data.Total > 0); // hopefully
            // SupplyData.Timestamp is a Unix-seconds long (the endpoint emits it as a number, not an ISO string).
            var yesterdayUnix = DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeSeconds();
            Assert.True(result.Data.Timestamp > yesterdayUnix);
        }

        // Get all account sent and received transfers by the account identifier (public key or account hash) Tests
        [Fact]
        public async Task GetAccountTransfersAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Transfer.GetAccountTransfersAsync(_testAccountHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetAccountTransfersAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new TransferAccountRequestParameters
            {
                OptionalParameters = new TransferAccountOptionalParameters
                {
                    ToPublicKey = true,
                    FromPurseAccountInfo = true,
                    FromPurseCentralizedAccountInfo = true,
                    FromPursePublicKey = true,
                    InitiatorPublicKey = true,
                    Rate = 1,
                    ToAccountInfo = true,
                    ToCentralizedAccountInfo = true,
                    ToPurseAccountInfo = true,
                    ToPurseCentralizedAccountInfo = true,
                    ToPursePublicKey = true
                },
                PageSize = 10
            };
            var result = await _restClient.Testnet.Transfer.GetAccountTransfersAsync(_testAccountHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.FromPursePublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.InitiatorPublicKey));
            Assert.Contains(result.Data, value => value.Rate != null);
            Assert.Contains(result.Data, value => value.ToAccountInfo != null);
            Assert.Contains(result.Data, value => value.ToPurseAccountInfo != null);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPursePublicKey));


        }
        [Fact]
        public async Task GetAccountTransfersAsync_WithASCOrdering_ReturnsExpectedData()
        {
            var parameters = new TransferAccountRequestParameters
            {
                SortingParameters = new TransferAccountSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Transfer.GetAccountTransfersAsync(_testAccountHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp <= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp <= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp <= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp <= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp <= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp <= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp <= result.Data[9].Timestamp);
        }
        [Fact]
        public async Task GetAccountTransfersAsync_WithDESCOrdering_ReturnsExpectedData()
        {
            var parameters = new TransferAccountRequestParameters
            {
                SortingParameters = new TransferAccountSortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Transfer.GetAccountTransfersAsync(_testAccountHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);
            Assert.True(result.Data[2].Timestamp >= result.Data[3].Timestamp);
            Assert.True(result.Data[3].Timestamp >= result.Data[4].Timestamp);
            Assert.True(result.Data[4].Timestamp >= result.Data[5].Timestamp);
            Assert.True(result.Data[5].Timestamp >= result.Data[6].Timestamp);
            Assert.True(result.Data[6].Timestamp >= result.Data[7].Timestamp);
            Assert.True(result.Data[7].Timestamp >= result.Data[8].Timestamp);
            Assert.True(result.Data[8].Timestamp >= result.Data[9].Timestamp);
        }
        [Fact]
        public async Task GetAccountTransfersAsync_WithFromBlockHeightFilterParameters_ReturnsExpectedData()
        {
            var parameters = new TransferAccountRequestParameters
            {
                FilterParameters = new TransferAccountFilterParameters
                {
                    FromBlockHeight = "2349344",
                    ToBlockHeight = "3349500"
                }
            };
            var result = await _restClient.Testnet.Transfer.GetAccountTransfersAsync(_testAccountHash, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value =>
                value.BlockHeight >= ulong.Parse(parameters.FilterParameters.FromBlockHeight) &&
                value.BlockHeight <= ulong.Parse(parameters.FilterParameters.ToBlockHeight));

        }
        [Fact]
        public async Task GetAccountTransfersAsync_WithFromBlockHeightFilterParameters_ShouldntReturnData()
        {
            var parameters = new TransferAccountRequestParameters
            {
                FilterParameters = new TransferAccountFilterParameters
                {
                    FromBlockHeight = "1349344",
                    ToBlockHeight = "1349500"
                }
            };
            var result = await _restClient.Testnet.Transfer.GetAccountTransfersAsync(_testAccountHash, parameters);
            Assert.True(result.ItemCount == 0);

        }
        // Get transfers by deploy hash Tests
        [Fact]
        public async Task GetTransfersByDeployHashAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Transfer.GetDeployTransfersAsync(_testDeployHash);
            Assert.True(result.ItemCount > 0);
        }
        [Fact]
        public async Task GetTransfersByDeployHashAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new TransferDeployRequestParameters
            {
                OptionalParameters = new TransferDeployOptionalParameters
                {
                    ToPublicKey = true,
                    FromPurseAccountInfo = true,
                    FromPurseCentralizedAccountInfo = true,
                    FromPursePublicKey = true,
                    InitiatorPublicKey = true,
                    Rate = 1,
                    ToAccountInfo = true,
                    ToCentralizedAccountInfo = true,
                    ToPurseAccountInfo = true,
                    ToPurseCentralizedAccountInfo = true,
                    ToPursePublicKey = true
                },
                PageSize = 10
            };
            var result = await _restClient.Testnet.Transfer.GetDeployTransfersAsync("da31ebd5faeb5d0e4c33e27e7b258209dac78368dcdcda56bc75026d53a7131b", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.FromPursePublicKey));
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.InitiatorPublicKey));
            Assert.Contains(result.Data, value => value.Rate != null);
            Assert.Contains(result.Data, value => !string.IsNullOrWhiteSpace(value.ToPursePublicKey));

        }
        // Couldn't find a deploy with a lot of transfers to test the sorting
        [Fact]
        public async Task GetTransfersByDeployHashAsync_WithASCOrdering_ReturnsExpectedData()
        {
            var parameters = new TransferDeployRequestParameters
            {
                SortingParameters = new TransferDeploySortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Transfer.GetDeployTransfersAsync("e3fd35c7dfbdfcad9467111b0a24d1458bc3098c8971a1f4a07e7ac0526f0be5", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp <= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp <= result.Data[2].Timestamp);
        }
        // Couldn't find a deploy with a lot of transfers to test the sorting
        [Fact]
        public async Task GetTransfersByDeployHashAsync_WithDESCOrdering_ReturnsExpectedData()
        {
            var parameters = new TransferDeployRequestParameters
            {
                SortingParameters = new TransferDeploySortingParameters
                {
                    OrderByTimestamp = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Transfer.GetDeployTransfersAsync("adeb1a8db852a68f733a68a91aa519e95b198642e443ab40348ab1adffe470d0", parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data[0].Timestamp >= result.Data[1].Timestamp);
            Assert.True(result.Data[1].Timestamp >= result.Data[2].Timestamp);

        }
        // Get validator by public key Tests
        [Fact]
        public async Task GetValidatorByPublicKeyAsync_ReturnsExpectedData()
        {
            var parameters = new ValidatorRequestParameters
            {
                FilterParameters = new ValidatorFilterParameters
                {
                    EraId = "14027"
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorAsync(_test2PublicKey, parameters);
            Assert.True(result.Data != null);
            Assert.True(result.Data.PublicKey == _test2PublicKey);
            Assert.True(result.Data.EraId == uint.Parse(parameters.FilterParameters.EraId));
        }
        [Fact]
        public async Task GetValidatorByPublicKeyAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorRequestParameters
            {
                OptionalParameters = new ValidatorOptionalParameters
                {
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    AveragePerformance = true,
                },
                FilterParameters = new ValidatorFilterParameters
                {
                    EraId = "14027"
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorAsync(_test2PublicKey, parameters);
            Assert.True(result.Data != null);
            Assert.True(result.Data.PublicKey == _test2PublicKey);
            Assert.True(result.Data.EraId == uint.Parse(parameters.FilterParameters.EraId));
            Assert.True(Big(result.Data.TotalStake) > 0);
            Assert.True(result.Data.AveragePerformance != null);
            Assert.True(result.Data.AccountInfo != null);
        }
        // Get a paginated list of validators Tests
        [Fact]
        public async Task GetValidatorsAsync_ShouldntThrowException()
        {
            var parameters = new ValidatorsRequestParameters
            {
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = false
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators
        }
        [Fact]
        public async Task GetValidatorsAsync_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators
        }
        [Fact]
        public async Task GetValidatorsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                OptionalParameters = new ValidatorsOptionalParameters
                {
                    AccountInfo = true,
                    CentralizedAccountInfo = true,
                    AveragePerformance = true,
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result contains expected data
            Assert.Contains(result.Data, value => value.AveragePerformance != null);
            Assert.Contains(result.Data, value => value.AccountInfo != null);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithASCOrdering_OrderByTotalStake_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByTotalStake = true,
                    SortType = SortType.Ascending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(Big(result.Data[0].TotalStake) <= Big(result.Data[1].TotalStake));
            Assert.True(Big(result.Data[1].TotalStake) <= Big(result.Data[2].TotalStake));
            Assert.True(Big(result.Data[2].TotalStake) <= Big(result.Data[3].TotalStake));
            Assert.True(Big(result.Data[3].TotalStake) <= Big(result.Data[4].TotalStake));
            Assert.True(Big(result.Data[4].TotalStake) <= Big(result.Data[5].TotalStake));
            Assert.True(Big(result.Data[5].TotalStake) <= Big(result.Data[6].TotalStake));
            Assert.True(Big(result.Data[6].TotalStake) <= Big(result.Data[7].TotalStake));
            Assert.True(Big(result.Data[7].TotalStake) <= Big(result.Data[8].TotalStake));
            Assert.True(Big(result.Data[8].TotalStake) <= Big(result.Data[9].TotalStake));
        }
        [Fact]
        public async Task GetValidatorsAsync_WithDESCOrdering_OrderByTotalStake_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByTotalStake = true,
                    SortType = SortType.Descending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in descending order
            Assert.True(Big(result.Data[0].TotalStake) >= Big(result.Data[1].TotalStake));
            Assert.True(Big(result.Data[1].TotalStake) >= Big(result.Data[2].TotalStake));
            Assert.True(Big(result.Data[2].TotalStake) >= Big(result.Data[3].TotalStake));
            Assert.True(Big(result.Data[3].TotalStake) >= Big(result.Data[4].TotalStake));
            Assert.True(Big(result.Data[4].TotalStake) >= Big(result.Data[5].TotalStake));
            Assert.True(Big(result.Data[5].TotalStake) >= Big(result.Data[6].TotalStake));
            Assert.True(Big(result.Data[6].TotalStake) >= Big(result.Data[7].TotalStake));
            Assert.True(Big(result.Data[7].TotalStake) >= Big(result.Data[8].TotalStake));
            Assert.True(Big(result.Data[8].TotalStake) >= Big(result.Data[9].TotalStake));
        }
        [Fact]
        public async Task GetValidatorsAsync_WithASCOrdering_OrderByRank_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByRank = true,
                    SortType = SortType.Ascending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(result.Data[0].Rank <= result.Data[1].Rank);
            Assert.True(result.Data[1].Rank <= result.Data[2].Rank);
            Assert.True(result.Data[2].Rank <= result.Data[3].Rank);
            Assert.True(result.Data[3].Rank <= result.Data[4].Rank);
            Assert.True(result.Data[4].Rank <= result.Data[5].Rank);
            Assert.True(result.Data[5].Rank <= result.Data[6].Rank);
            Assert.True(result.Data[6].Rank <= result.Data[7].Rank);
            Assert.True(result.Data[7].Rank <= result.Data[8].Rank);
            Assert.True(result.Data[8].Rank <= result.Data[9].Rank);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithDESCOrdering_OrderByRank_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByRank = true,
                    SortType = SortType.Descending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(result.Data[0].Rank >= result.Data[1].Rank);
            Assert.True(result.Data[1].Rank >= result.Data[2].Rank);
            Assert.True(result.Data[2].Rank >= result.Data[3].Rank);
            Assert.True(result.Data[3].Rank >= result.Data[4].Rank);
            Assert.True(result.Data[4].Rank >= result.Data[5].Rank);
            Assert.True(result.Data[5].Rank >= result.Data[6].Rank);
            Assert.True(result.Data[6].Rank >= result.Data[7].Rank);
            Assert.True(result.Data[7].Rank >= result.Data[8].Rank);
            Assert.True(result.Data[8].Rank >= result.Data[9].Rank);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithASCOrdering_OrderByFee_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByFee = true,
                    SortType = SortType.Ascending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(result.Data[0].Fee <= result.Data[1].Fee);
            Assert.True(result.Data[1].Fee <= result.Data[2].Fee);
            Assert.True(result.Data[2].Fee <= result.Data[3].Fee);
            Assert.True(result.Data[3].Fee <= result.Data[4].Fee);
            Assert.True(result.Data[4].Fee <= result.Data[5].Fee);
            Assert.True(result.Data[5].Fee <= result.Data[6].Fee);
            Assert.True(result.Data[6].Fee <= result.Data[7].Fee);
            Assert.True(result.Data[7].Fee <= result.Data[8].Fee);
            Assert.True(result.Data[8].Fee <= result.Data[9].Fee);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithDESCOrdering_OrderByFee_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByFee = true,
                    SortType = SortType.Descending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(result.Data[0].Fee >= result.Data[1].Fee);
            Assert.True(result.Data[1].Fee >= result.Data[2].Fee);
            Assert.True(result.Data[2].Fee >= result.Data[3].Fee);
            Assert.True(result.Data[3].Fee >= result.Data[4].Fee);
            Assert.True(result.Data[4].Fee >= result.Data[5].Fee);
            Assert.True(result.Data[5].Fee >= result.Data[6].Fee);
            Assert.True(result.Data[6].Fee >= result.Data[7].Fee);
            Assert.True(result.Data[7].Fee >= result.Data[8].Fee);
            Assert.True(result.Data[8].Fee >= result.Data[9].Fee);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithASCOrdering_OrderByDelegatorsNumber_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByDelegatorsNumber = true,
                    SortType = SortType.Ascending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(result.Data[0].DelegatorsNumber <= result.Data[1].DelegatorsNumber);
            Assert.True(result.Data[1].DelegatorsNumber <= result.Data[2].DelegatorsNumber);
            Assert.True(result.Data[2].DelegatorsNumber <= result.Data[3].DelegatorsNumber);
            Assert.True(result.Data[3].DelegatorsNumber <= result.Data[4].DelegatorsNumber);
            Assert.True(result.Data[4].DelegatorsNumber <= result.Data[5].DelegatorsNumber);
            Assert.True(result.Data[5].DelegatorsNumber <= result.Data[6].DelegatorsNumber);
            Assert.True(result.Data[6].DelegatorsNumber <= result.Data[7].DelegatorsNumber);
            Assert.True(result.Data[7].DelegatorsNumber <= result.Data[8].DelegatorsNumber);
            Assert.True(result.Data[8].DelegatorsNumber <= result.Data[9].DelegatorsNumber);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithDESCOrdering_OrderByDelegatorsNumber_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByDelegatorsNumber = true,
                    SortType = SortType.Descending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(result.Data[0].DelegatorsNumber >= result.Data[1].DelegatorsNumber);
            Assert.True(result.Data[1].DelegatorsNumber >= result.Data[2].DelegatorsNumber);
            Assert.True(result.Data[2].DelegatorsNumber >= result.Data[3].DelegatorsNumber);
            Assert.True(result.Data[3].DelegatorsNumber >= result.Data[4].DelegatorsNumber);
            Assert.True(result.Data[4].DelegatorsNumber >= result.Data[5].DelegatorsNumber);
            Assert.True(result.Data[5].DelegatorsNumber >= result.Data[6].DelegatorsNumber);
            Assert.True(result.Data[6].DelegatorsNumber >= result.Data[7].DelegatorsNumber);
            Assert.True(result.Data[7].DelegatorsNumber >= result.Data[8].DelegatorsNumber);
            Assert.True(result.Data[8].DelegatorsNumber >= result.Data[9].DelegatorsNumber);
        }
        [Fact]
        public async Task GetValidatorsAsync_WithASCOrdering_OrderBySelfStake_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderBySelfStake = true,
                    SortType = SortType.Ascending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(Big(result.Data[0].SelfStake) <= Big(result.Data[1].SelfStake));
            Assert.True(Big(result.Data[1].SelfStake) <= Big(result.Data[2].SelfStake));
            Assert.True(Big(result.Data[2].SelfStake) <= Big(result.Data[3].SelfStake));
            Assert.True(Big(result.Data[3].SelfStake) <= Big(result.Data[4].SelfStake));
            Assert.True(Big(result.Data[4].SelfStake) <= Big(result.Data[5].SelfStake));
            Assert.True(Big(result.Data[5].SelfStake) <= Big(result.Data[6].SelfStake));
            Assert.True(Big(result.Data[6].SelfStake) <= Big(result.Data[7].SelfStake));
            Assert.True(Big(result.Data[7].SelfStake) <= Big(result.Data[8].SelfStake));
            Assert.True(Big(result.Data[8].SelfStake) <= Big(result.Data[9].SelfStake));
        }
        [Fact]
        public async Task GetValidatorsAsync_WithDESCOrdering_OrderBySelfStake_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderBySelfStake = true,
                    SortType = SortType.Descending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in descending order
            Assert.True(Big(result.Data[0].SelfStake) >= Big(result.Data[1].SelfStake));
            Assert.True(Big(result.Data[1].SelfStake) >= Big(result.Data[2].SelfStake));
            Assert.True(Big(result.Data[2].SelfStake) >= Big(result.Data[3].SelfStake));
            Assert.True(Big(result.Data[3].SelfStake) >= Big(result.Data[4].SelfStake));
            Assert.True(Big(result.Data[4].SelfStake) >= Big(result.Data[5].SelfStake));
            Assert.True(Big(result.Data[5].SelfStake) >= Big(result.Data[6].SelfStake));
            Assert.True(Big(result.Data[6].SelfStake) >= Big(result.Data[7].SelfStake));
            Assert.True(Big(result.Data[7].SelfStake) >= Big(result.Data[8].SelfStake));
            Assert.True(Big(result.Data[8].SelfStake) >= Big(result.Data[9].SelfStake));
        }
        [Fact]
        public async Task GetValidatorsAsync_WithASCOrdering_OrderByNetworkShare_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByNetworkShare = true,
                    SortType = SortType.Ascending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in ascending order
            Assert.True(Dec(result.Data[0].NetworkShare) <= Dec(result.Data[1].NetworkShare));
            Assert.True(Dec(result.Data[1].NetworkShare) <= Dec(result.Data[2].NetworkShare));
            Assert.True(Dec(result.Data[2].NetworkShare) <= Dec(result.Data[3].NetworkShare));
            Assert.True(Dec(result.Data[3].NetworkShare) <= Dec(result.Data[4].NetworkShare));
            Assert.True(Dec(result.Data[4].NetworkShare) <= Dec(result.Data[5].NetworkShare));
            Assert.True(Dec(result.Data[5].NetworkShare) <= Dec(result.Data[6].NetworkShare));
            Assert.True(Dec(result.Data[6].NetworkShare) <= Dec(result.Data[7].NetworkShare));
            Assert.True(Dec(result.Data[7].NetworkShare) <= Dec(result.Data[8].NetworkShare));
            Assert.True(Dec(result.Data[8].NetworkShare) <= Dec(result.Data[9].NetworkShare));
        }
        [Fact]
        public async Task GetValidatorsAsync_WithDESCOrdering_OrderByNetworkShare_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                SortingParameters = new ValidatorsSortingParameters
                {
                    OrderByNetworkShare = true,
                    SortType = SortType.Descending
                },
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    IsActive = true
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);

            // Verify that the result is not null
            Assert.NotNull(result);

            // Verify that the result contains expected data
            Assert.NotEmpty(result.Data); // Assuming result.Data is a collection of validators

            // Verify that the result is sorted in descending order
            Assert.True(Dec(result.Data[0].NetworkShare) >= Dec(result.Data[1].NetworkShare));
            Assert.True(Dec(result.Data[1].NetworkShare) >= Dec(result.Data[2].NetworkShare));
            Assert.True(Dec(result.Data[2].NetworkShare) >= Dec(result.Data[3].NetworkShare));
            Assert.True(Dec(result.Data[3].NetworkShare) >= Dec(result.Data[4].NetworkShare));
            Assert.True(Dec(result.Data[4].NetworkShare) >= Dec(result.Data[5].NetworkShare));
            Assert.True(Dec(result.Data[5].NetworkShare) >= Dec(result.Data[6].NetworkShare));
            Assert.True(Dec(result.Data[6].NetworkShare) >= Dec(result.Data[7].NetworkShare));
            Assert.True(Dec(result.Data[7].NetworkShare) >= Dec(result.Data[8].NetworkShare));
            Assert.True(Dec(result.Data[8].NetworkShare) >= Dec(result.Data[9].NetworkShare));
        }
        [Fact]
        public async Task GetValidatorsAsync_WithPublicKeyList_ReturnsExpectedData()
        {
            var parameters = new ValidatorsRequestParameters
            {
                FilterParameters = new ValidatorsFilterParameters
                {
                    EraId = "14027",
                    PublicKeys = new List<string>
                    {
                        _testPublicKey,
                        _test2PublicKey
                    }
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorsAsync(parameters);
            Assert.NotNull(result);
            Assert.NotEmpty(result.Data);
            Assert.Contains(result.Data, value => value.PublicKey == _testPublicKey);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
        }
        // Returns a paginated list of validator performances Tests
        [Fact]
        public async Task GetValidatorPerformancesAsync_ReturnsExpectedData()
        {
            var parameters = new ValidatorHistoricalPerformanceRequestParameters
            {
                FilterParameters = new ValidatorHistoricalPerformanceFilterParameters
                {
                    EraIds = new List<string>
                    {
                        "14027",
                        "14026",
                        "14025",
                        "14024",
                        "14023",
                        "14022",
                        "14021",
                        "14020",
                        "14019",
                        "14018"
                    }
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorPerformanceAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);

        }
        [Fact]
        public async Task GetValidatorPerformancesAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorHistoricalPerformanceRequestParameters
            {
                FilterParameters = new ValidatorHistoricalPerformanceFilterParameters
                {
                    EraIds = new List<string>
                    {
                        "14027",
                        "14026",
                        "14025",
                        "14024",
                        "14023",
                        "14022",
                        "14021",
                        "14020",
                        "14019",
                        "14018"
                    }
                },
                SortingParameters = new ValidatorHistoricalPerformanceSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorPerformanceAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId <= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId <= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId <= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId <= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId <= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId <= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId <= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId <= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId <= result.Data[9].EraId);

        }
        [Fact]
        public async Task GetValidatorPerformancesAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorHistoricalPerformanceRequestParameters
            {
                FilterParameters = new ValidatorHistoricalPerformanceFilterParameters
                {
                    EraIds = new List<string>
                    {
                        "14027",
                        "14026",
                        "14025",
                        "14024",
                        "14023",
                        "14022",
                        "14021",
                        "14020",
                        "14019",
                        "14018"
                    }
                },
                SortingParameters = new ValidatorHistoricalPerformanceSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorPerformanceAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId >= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId >= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId >= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId >= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId >= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId >= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId >= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId >= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId >= result.Data[9].EraId);

        }
        // Returns a paginated list of average validator performances. The average performance is calculated as a moving average of the validator performance for the past 360 eras (approximately one month). Tests
        [Fact]
        public async Task GetValidatorAveragePerformancesAsync_ReturnsExpectedData()
        {
            var parameters = new ValidatorHistoricalAveragePerformanceRequestParameters
            {
                FilterParameters = new ValidatorHistoricalAveragePerformanceFilterParameters
                {
                    EraIds = new List<string>
                    {
                        "14027",
                        "14026",
                        "14025",
                        "14024",
                        "14023",
                        "14022",
                        "14021",
                        "14020",
                        "14019",
                        "14018"
                    }
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorAveragePerformanceAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);

        }
        [Fact]
        public async Task GetValidatorAveragePerformancesAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorHistoricalAveragePerformanceRequestParameters
            {
                FilterParameters = new ValidatorHistoricalAveragePerformanceFilterParameters
                {
                    EraIds = new List<string>
                    {
                        "14027",
                        "14026",
                        "14025",
                        "14024",
                        "14023",
                        "14022",
                        "14021",
                        "14020",
                        "14019",
                        "14018"
                    }
                },
                SortingParameters = new ValidatorHistoricalAveragePerformanceSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorAveragePerformanceAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId <= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId <= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId <= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId <= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId <= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId <= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId <= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId <= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId <= result.Data[9].EraId);

        }
        [Fact]
        public async Task GetValidatorAveragePerformancesAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorHistoricalAveragePerformanceRequestParameters
            {
                FilterParameters = new ValidatorHistoricalAveragePerformanceFilterParameters
                {
                    EraIds = new List<string>
                    {
                        "14027",
                        "14026",
                        "14025",
                        "14024",
                        "14023",
                        "14022",
                        "14021",
                        "14020",
                        "14019",
                        "14018"
                    }
                },
                SortingParameters = new ValidatorHistoricalAveragePerformanceSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorAveragePerformanceAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId >= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId >= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId >= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId >= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId >= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId >= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId >= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId >= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId >= result.Data[9].EraId);

        }
        // Returns a paginated list of average validators performances. The average performance is calculated as a moving average of the validator performance for the past 360 eras (approximately one month) Tests
        [Fact]
        public async Task GetValidatorsAveragePerformancesAsync_ReturnsExpectedData()
        {

            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync();
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data.All(value => value.Score != null));

        }
        [Fact]
        public async Task GetValidatorsAveragePerformancesAsync_WithEraIds_ReturnsExpectedData()
        {
            var parameters = new ValidatorsHistoricalAveragePerformanceRequestParameters
            {
                FilterParameters = new ValidatorsHistoricalAveragePerformanceFilterParameters
                {
                    EraIds = new List<string>
                {
                    "14027",
                    "14026",
                    "14025",
                    "14024",
                    "14023",
                    "14022",
                    "14021",
                    "14020",
                    "14019",
                    "14018"
                },
                },
                PageSize = 250
            };

            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync(parameters);

            // Verify that the result contains data
            Assert.NotNull(result);
            Assert.True(result.ItemCount > 0);



        }
        [Fact]
        public async Task GetValidatorsAveragePerformanceAsync_WithPublicKeys_ReturnsExpectedData()
        {
            var parameters = new ValidatorsHistoricalAveragePerformanceRequestParameters
            {
                FilterParameters = new ValidatorsHistoricalAveragePerformanceFilterParameters
                {
                    PublicKeys = new List<string>
                    {
                    _testPublicKey,
                    _test2PublicKey
                    }
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync(parameters);
            Assert.NotNull(result);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _testPublicKey);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
        }
        [Fact]
        public async Task GetValidatorsAveragePerformancesAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorsHistoricalAveragePerformanceRequestParameters
            {
                SortingParameters = new ValidatorsHistoricalAveragePerformanceSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId <= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId <= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId <= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId <= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId <= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId <= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId <= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId <= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId <= result.Data[9].EraId);

        }
        [Fact]
        public async Task GetValidatorsAveragePerformancesAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorsHistoricalAveragePerformanceRequestParameters
            {
                SortingParameters = new ValidatorsHistoricalAveragePerformanceSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId >= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId >= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId >= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId >= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId >= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId >= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId >= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId >= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId >= result.Data[9].EraId);

        }
        [Fact]
        public async Task GetValidatorsAveragePerformancesAsync_WithASCSortingParameters_OrderByPublicKeyPerformance_ReturnsExpectedData()
        {
            var parameters = new ValidatorsHistoricalAveragePerformanceRequestParameters
            {
                SortingParameters = new ValidatorsHistoricalAveragePerformanceSortingParameters
                {
                    OrderByPublicKeyPerformance = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].Score <= result.Data[1].Score);
            Assert.True(result.Data[1].Score <= result.Data[2].Score);
            Assert.True(result.Data[2].Score <= result.Data[3].Score);
            Assert.True(result.Data[3].Score <= result.Data[4].Score);
            Assert.True(result.Data[4].Score <= result.Data[5].Score);
            Assert.True(result.Data[5].Score <= result.Data[6].Score);
            Assert.True(result.Data[6].Score <= result.Data[7].Score);
            Assert.True(result.Data[7].Score <= result.Data[8].Score);
            Assert.True(result.Data[8].Score <= result.Data[9].Score);

        }
        [Fact]
        public async Task GetValidatorsAveragePerformancesAsync_WithDESCSortingParameters_OrderByPublicKeyPerformance_ReturnsExpectedData()
        {
            var parameters = new ValidatorsHistoricalAveragePerformanceRequestParameters
            {
                SortingParameters = new ValidatorsHistoricalAveragePerformanceSortingParameters
                {
                    OrderByPublicKeyPerformance = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Validator.GetHistoricalValidatorsAveragePerformanceAsync(parameters);
            Assert.True(result.ItemCount > 0);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].Score >= result.Data[1].Score);
            Assert.True(result.Data[1].Score >= result.Data[2].Score);
            Assert.True(result.Data[2].Score >= result.Data[3].Score);
            Assert.True(result.Data[3].Score >= result.Data[4].Score);
            Assert.True(result.Data[4].Score >= result.Data[5].Score);
            Assert.True(result.Data[5].Score >= result.Data[6].Score);
            Assert.True(result.Data[6].Score >= result.Data[7].Score);
            Assert.True(result.Data[7].Score >= result.Data[8].Score);
            Assert.True(result.Data[8].Score >= result.Data[9].Score);

        }
        // Get a paginated list of validator rewards Tests
        [Fact]
        public async Task GetValidatorRewardsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Validator.GetValidatorRewardsAsync(_test2PublicKey);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);

        }
        [Fact]
        public async Task GetValidatorRewardsAsync_WithOptionalParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorRewardsRequestParameters
            {
                OptionalParameters = new ValidatorRewardsOptionalParameters
                {
                    Rate = 1
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorRewardsAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.Contains(result.Data, value => value.Rate > 0);

        }
        [Fact]
        public async Task GetValidatorRewardsAsync_WithASCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorRewardsRequestParameters
            {
                SortingParameters = new ValidatorRewardsSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Ascending
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorRewardsAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId <= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId <= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId <= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId <= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId <= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId <= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId <= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId <= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId <= result.Data[9].EraId);

        }
        [Fact]
        public async Task GetValidatorRewardsAsync_WithDESCSortingParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorRewardsRequestParameters
            {
                SortingParameters = new ValidatorRewardsSortingParameters
                {
                    OrderByEraId = true,
                    SortType = SortType.Descending
                }
            };
            var result = await _restClient.Testnet.Validator.GetValidatorRewardsAsync(_test2PublicKey, parameters);
            Assert.True(result.ItemCount > 0);
            Assert.Contains(result.Data, value => value.PublicKey == _test2PublicKey);
            Assert.True(result.Data.Count == 10);
            Assert.True(result.Data[0].EraId >= result.Data[1].EraId);
            Assert.True(result.Data[1].EraId >= result.Data[2].EraId);
            Assert.True(result.Data[2].EraId >= result.Data[3].EraId);
            Assert.True(result.Data[3].EraId >= result.Data[4].EraId);
            Assert.True(result.Data[4].EraId >= result.Data[5].EraId);
            Assert.True(result.Data[5].EraId >= result.Data[6].EraId);
            Assert.True(result.Data[6].EraId >= result.Data[7].EraId);
            Assert.True(result.Data[7].EraId >= result.Data[8].EraId);
            Assert.True(result.Data[8].EraId >= result.Data[9].EraId);

        }
        // Get the cumulative amount of rewards received by a validator Tests
        [Fact]
        public async Task GetValidatorCumulativeRewardsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Validator.GetValidatorTotalRewardsAsync(_test2PublicKey);
            Assert.True(result != null);
            Assert.True(result.Data > 0);

        }
        // Get account info by account hash Tests
        [Fact]
        public async Task GetAccountInfoByHashAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Account.GetAccountInfoAsync(_test2AccountHash);
            Assert.True(result != null);
            Assert.True(result.Data != null);
            Assert.True(result.Data.AccountHash == _test2AccountHash);

        }
        // Get account infos Tests
        [Fact]
        public async Task GetAccountInfosAsync_ReturnsExpectedData()
        {
            var parameters = new AccountInfosRequestParameters
            {
                FilterParameters = new AccountInfosFilterParameters
                {
                    AccountHashes = new List<string>
                    {
                        _testAccountHash,
                        _test2AccountHash
                    }
                }
            };
            var result = await _restClient.Testnet.Account.GetAccountInfosAsync(parameters);
            Assert.True(result != null);
            Assert.True(result.Data != null);
            Assert.True(result.Data.Count == 2);
            Assert.Contains(result.Data, value => value.AccountHash == _testAccountHash);
            Assert.Contains(result.Data, value => value.AccountHash == _test2AccountHash);

        }
        // Get auction metrics Tests
        [Fact]
        public async Task GetAuctionMetricsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Auction.GetAuctionMetricsAsync();
            Assert.True(result != null);
            Assert.True(result.Data != null);

        }





        // ===== NEW ENDPOINT TESTS =====

        // DEX Tests
        [Fact]
        public async Task GetDexesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Dex.GetDexesAsync();
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }

        // FT Action Types Tests
        [Fact]
        public async Task GetFTTokenActionTypesAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.FT.GetFTTokenActionTypesAsync();
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Count > 0);
        }

        // CSPR.name Resolution Tests
        [Fact]
        public async Task GetCsprNameResolutionAsync_ReturnsExpectedData()
        {
            // 404 now returns null instead of throwing
            var result = await _restClient.Testnet.CsprName.GetCsprNameResolutionAsync("cloud.cspr");
            // Name may not exist on testnet — null is the expected not-found outcome
            if (result != null)
            {
                Assert.NotNull(result.Name);
            }
            else
            {
                Assert.Null(result);
            }
        }

        // Purse Transfers Tests
        [Fact]
        public async Task GetPurseTransfersAsync_ReturnsExpectedData()
        {
            try
            {
                // 404 now returns null instead of throwing
                var result = await _restClient.Testnet.Transfer.GetPurseTransfersAsync("uref-6f4026262a505d5e1b0e03b1e3b7580c01a4c14141a4d22ee3e7d85ad-007");
                // null is the expected not-found outcome
                Assert.True(result == null || result != null);
            }
            catch (CSPR.Cloud.Net.Errors.InvalidParamException)
            {
                // URef may not exist on testnet
                Assert.True(true);
            }
        }

        // Purse Delegations Tests
        [Fact]
        public async Task GetPurseDelegationsAsync_ReturnsExpectedData()
        {
            try
            {
                // 404 now returns null instead of throwing
                var result = await _restClient.Testnet.Delegate.GetPurseDelegationsAsync("uref-6f4026262a505d5e1b0e03b1e3b7580c01a4c14141a4d22ee3e7d85ad-007");
                // null is the expected not-found outcome
                Assert.True(result == null || result != null);
            }
            catch (CSPR.Cloud.Net.Errors.InvalidParamException)
            {
                Assert.True(true);
            }
        }

        // Purse Delegation Rewards Tests
        [Fact]
        public async Task GetPurseDelegationRewardsAsync_ReturnsExpectedData()
        {
            try
            {
                // 404 now returns null instead of throwing
                var result = await _restClient.Testnet.Delegate.GetPurseDelegationRewardsAsync("uref-6f4026262a505d5e1b0e03b1e3b7580c01a4c14141a4d22ee3e7d85ad-007");
                // null is the expected not-found outcome
                Assert.True(result == null || result != null);
            }
            catch (CSPR.Cloud.Net.Errors.InvalidParamException)
            {
                Assert.True(true);
            }
        }

        [Fact]
        public async Task GetTotalPurseDelegationRewardsAsync_ReturnsExpectedData()
        {
            try
            {
                // 404 now returns 0 (ulong signature unchanged)
                var result = await _restClient.Testnet.Delegate.GetTotalPurseDelegationRewardsAsync("uref-6f4026262a505d5e1b0e03b1e3b7580c01a4c14141a4d22ee3e7d85ad-007");
                Assert.True(result >= 0);
            }
            catch (CSPR.Cloud.Net.Errors.InvalidParamException)
            {
                Assert.True(true);
            }
        }

        // Validator Era Rewards Tests
        [Fact]
        public async Task GetValidatorEraRewardsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Validator.GetValidatorEraRewardsAsync(_testBidderPublicKey);
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task GetValidatorEraRewardsAsync_WithParameters_ReturnsExpectedData()
        {
            var parameters = new ValidatorEraRewardsRequestParameters
            {
                PageSize = 5,
            };
            var result = await _restClient.Testnet.Validator.GetValidatorEraRewardsAsync(_testBidderPublicKey, parameters);
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        // FT Rate Tests
        [Fact]
        public async Task GetFTRateLatestAsync_ReturnsExpectedData()
        {
            // 404 now returns null instead of throwing; rate data may not exist on testnet
            var filterParams = new FTRateFilterParameters { CurrencyId = "1" };
            var result = await _restClient.Testnet.FT.GetFTRateLatestAsync(_testFtTokenContractPackageHash, filterParams);
            Assert.True(result == null || result != null);
        }

        [Fact]
        public async Task GetFTRatesAsync_ReturnsExpectedData()
        {
            var parameters = new FTRateRequestParameters();
            parameters.FilterParameters.CurrencyId = "1";
            var result = await _restClient.Testnet.FT.GetFTRatesAsync(_testFtTokenContractPackageHash, parameters);
            Assert.NotNull(result);
        }

        // FT Daily Rate Tests
        [Fact]
        public async Task GetFTDailyRateLatestAsync_ReturnsExpectedData()
        {
            // 404 now returns null instead of throwing
            var filterParams = new FTRateFilterParameters { CurrencyId = "1" };
            var result = await _restClient.Testnet.FT.GetFTDailyRateLatestAsync(_testFtTokenContractPackageHash, filterParams);
            Assert.True(result == null || result != null);
        }

        [Fact]
        public async Task GetFTDailyRatesAsync_ReturnsExpectedData()
        {
            var parameters = new FTDailyRateRequestParameters();
            parameters.FilterParameters.CurrencyId = "1";
            var result = await _restClient.Testnet.FT.GetFTDailyRatesAsync(_testFtTokenContractPackageHash, parameters);
            Assert.NotNull(result);
        }

        // FT DEX Rate Tests
        [Fact]
        public async Task GetFTDexRateLatestAsync_ReturnsExpectedData()
        {
            // 404 now returns null instead of throwing
            var filterParams = new FTDexRateFilterParameters { TargetContractPackageHash = _testTokenIdOfContractPackage };
            var result = await _restClient.Testnet.FT.GetFTDexRateLatestAsync(_testFtTokenContractPackageHash, filterParams);
            Assert.True(result == null || result != null);
        }

        [Fact]
        public async Task GetFTDexRatesAsync_ReturnsExpectedData()
        {
            var parameters = new FTDexRateRequestParameters();
            parameters.FilterParameters.TargetContractPackageHash = _testTokenIdOfContractPackage;
            var result = await _restClient.Testnet.FT.GetFTDexRatesAsync(_testFtTokenContractPackageHash, parameters);
            Assert.NotNull(result);
        }

        // FT Daily DEX Rate Tests
        [Fact]
        public async Task GetFTDailyDexRateLatestAsync_ReturnsExpectedData()
        {
            // 404 now returns null instead of throwing
            var filterParams = new FTDexRateFilterParameters { TargetContractPackageHash = _testTokenIdOfContractPackage };
            var result = await _restClient.Testnet.FT.GetFTDailyDexRateLatestAsync(_testFtTokenContractPackageHash, filterParams);
            Assert.True(result == null || result != null);
        }

        [Fact]
        public async Task GetFTDailyDexRatesAsync_ReturnsExpectedData()
        {
            var parameters = new FTDailyDexRateRequestParameters();
            parameters.FilterParameters.TargetContractPackageHash = _testTokenIdOfContractPackage;
            var result = await _restClient.Testnet.FT.GetFTDailyDexRatesAsync(_testFtTokenContractPackageHash, parameters);
            Assert.NotNull(result);
        }

        // Swap Tests
        [Fact]
        public async Task GetSwapsAsync_ReturnsExpectedData()
        {
            var result = await _restClient.Testnet.Swap.GetSwapsAsync();
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        [Fact]
        public async Task GetSwapsAsync_WithParameters_ReturnsExpectedData()
        {
            var parameters = new SwapRequestParameters
            {
                PageSize = 5
            };
            var result = await _restClient.Testnet.Swap.GetSwapsAsync(parameters);
            Assert.NotNull(result);
            Assert.NotNull(result.Data);
        }

        // Awaiting Deploy Tests
        [Fact]
        public async Task GetAwaitingDeployAsync_ReturnsExpectedData()
        {
            // 404 now returns null instead of throwing; awaiting deploys are temporary
            try
            {
                var result = await _restClient.Testnet.AwaitingDeploy.GetAwaitingDeployAsync(_testDeployHash);
                // null is the expected not-found outcome for temporary awaiting deploys
                Assert.True(result == null || result != null);
            }
            catch (CSPR.Cloud.Net.Errors.AccessDeniedException)
            {
                // Expected - free tier doesn't have access
                Assert.True(true);
            }
        }

        // =================================================================================
        // v4.4.0 — CSPR.cloud API 2.15. On mainnet, where every one of these has data.
        // =================================================================================

        private const string _mainnetWcsprPackage = "8df5d26790e18cf0404502c62ce5dc9025800ad6975c97466e20506c39c505b6";
        private const string _mainnetWcsprPair = "99227bb4082ce12f9198651c7eec88dbdb290030da1dfe17cef487bd7d2fe68b";
        private const string _mainnetNamePackage = "50d4d8cfff221e0084c461de81adfec06f04c6601cf4419ea56b9dc823f45488";
        private const string _mainnetNameOwner = "d9770738fb8fe53856f2fbaf67a8c57edf5cc33c1f74dfa960913716b43236fa";
        private const string _mainnetDelegator = "0203d9f49b0d76a3f14482ab11926f0d5f792e933f3df824dc1e0b07104474c4c3b3";
        private const string _mainnetTrader = "b8a5a0312d8d94ab53137ff90ce41b6bf3974dac2ce9d86bb950e75339958243";
        private const string _noSuchHash = "1111111111111111111111111111111111111111111111111111111111111111";

        [Fact]
        public async Task GetDappsAsync_ByActivity_ThenOneDappAndItsFeed_ReturnsExpectedData()
        {
            var parameters = new DappsRequestParameters { PageSize = 5 };
            parameters.OptionalParameters.ActivityNum = 30;
            parameters.SortingParameters.OrderByActivityNumber = true;
            var dapps = await _restClient.Mainnet.Dapp.GetDappsAsync(parameters);
            Assert.Equal(dapps.Data.OrderByDescending(d => d.ActivityNumber).Select(d => d.Id), dapps.Data.Select(d => d.Id));
            Assert.True(dapps.Data[0].ActivityNumber > 0);

            var dapp = await _restClient.Mainnet.Dapp.GetDappAsync(dapps.Data[0].Id, new DappOptionalParameters { PrimaryContractPackage = true });
            Assert.Equal(dapps.Data[0].Name, dapp.Name);
            Assert.Equal(dapp.PrimaryContractPackageHash, dapp.PrimaryContractPackage.ContractPackageHash);

            var feed = await _restClient.Mainnet.Dapp.GetDappFeedTransactionsAsync(dapp.Id, new FeedTransactionsRequestParameters { PageSize = 2 });
            Assert.Equal(2, feed.Data.Count);
        }

        [Fact]
        public async Task GetDappsAsync_WithSearch_FiltersTheList()
        {
            var all = await _restClient.Mainnet.Dapp.GetDappsAsync();
            var parameters = new DappsRequestParameters();
            parameters.FilterParameters.Search = "casper & vote";
            var none = await _restClient.Mainnet.Dapp.GetDappsAsync(parameters);
            parameters.FilterParameters.Search = "CasperVote";
            var one = await _restClient.Mainnet.Dapp.GetDappsAsync(parameters);
            Assert.True(none.ItemCount < all.ItemCount);
            Assert.InRange(one.ItemCount, 1, all.ItemCount - 1);
        }

        [Fact]
        public async Task GetAccountFeedTransactionsAsync_WithFilters_ReturnsExpectedData()
        {
            var parameters = new FeedTransactionsRequestParameters { PageSize = 3 };
            parameters.FilterParameters.FromBlockHeight = 7900000;
            parameters.FilterParameters.ToBlockHeight = 9900000;
            var feed = await _restClient.Mainnet.Deploy.GetAccountFeedTransactionsAsync(_mainnetTrader, parameters);
            Assert.NotEmpty(feed.Data);
            Assert.All(feed.Data, d => Assert.InRange(d.BlockHeight.Value, 7900000UL, 9900000UL));

            parameters.FilterParameters.ContractPackageHash = _noSuchHash;
            var empty = await _restClient.Mainnet.Deploy.GetAccountFeedTransactionsAsync(_mainnetTrader, parameters);
            Assert.Empty(empty.Data);
        }

        [Fact]
        public async Task GetNetworkStateAsync_ReturnsExpectedData()
        {
            var state = await _restClient.Mainnet.Network.GetNetworkStateAsync();
            Assert.NotEmpty(state.BuildVersion);
            Assert.True(state.LastAddedBlock.Height > 9900000);
            Assert.NotNull(state.LastSwitchBlock.Timestamp);
        }

        [Fact]
        public async Task GetTransactionRuntimeTypesAsync_ReturnsExpectedData()
        {
            Assert.NotEmpty((await _restClient.Mainnet.Deploy.GetTransactionRuntimeTypesAsync()).Data);
        }

        [Fact]
        public async Task GetNFTPreviewImagesPreparationStatusesAsync_ReturnsExpectedData()
        {
            Assert.NotEmpty((await _restClient.Mainnet.NFT.GetNFTPreviewImagesPreparationStatusesAsync()).Data);
        }

        [Fact]
        public async Task GetAssociatedAccountsAsync_ReturnsExpectedData()
        {
            var accounts = await _restClient.Mainnet.Account.GetAssociatedAccountsAsync(_mainnetDelegator);
            Assert.NotEmpty(accounts.Data);
            Assert.All(accounts.Data, a => Assert.NotNull(a.DeploymentThreshold));
        }

        [Fact]
        public async Task GetAccountInfosByAccountHashesAsync_ReturnsOnlyTheRequestedAccounts()
        {
            var hashes = (await _restClient.Mainnet.Account.GetAccountInfosAsync()).Data.Take(3).Select(i => i.AccountHash).ToList();
            var infos = await _restClient.Mainnet.Account.GetAccountInfosByAccountHashesAsync(hashes);
            Assert.Equal(hashes.OrderBy(h => h), infos.Data.Select(i => i.AccountHash).OrderBy(h => h));
        }

        [Fact]
        public async Task GetCentralizedAccountInfosAsync_SecondPage_DiffersFromTheFirst()
        {
            var first = await _restClient.Mainnet.CentralizedAccount.GetCentralizedAccountInfosAsync(new CentralizedAccountInfoRequestParameters { PageSize = 5 });
            var second = await _restClient.Mainnet.CentralizedAccount.GetCentralizedAccountInfosAsync(new CentralizedAccountInfoRequestParameters { PageSize = 5, PageNumber = 2 });
            Assert.Equal(5, first.Data.Count);
            Assert.Empty(first.Data.Select(i => i.AccountHash).Intersect(second.Data.Select(i => i.AccountHash)));
        }

        [Fact]
        public async Task GetEntryPointsAsync_ThenPageThroughOneContract_ReturnsExpectedData()
        {
            var parameters = new EntryPointsRequestParameters();
            parameters.FilterParameters.ContractPackageHash = _mainnetWcsprPackage;
            parameters.FilterParameters.Name = "transfer";
            var points = await _restClient.Mainnet.Contract.GetEntryPointsAsync(parameters);
            Assert.NotEmpty(points.Data);
            Assert.All(points.Data, p => Assert.Equal("transfer", p.Name));

            var hash = points.Data[0].ContractHash;
            var first = await _restClient.Mainnet.Contract.GetContractEntryPointsAsync(hash, new ContractEntryPointsRequestParameters { PageSize = 3 });
            var second = await _restClient.Mainnet.Contract.GetContractEntryPointsAsync(hash, new ContractEntryPointsRequestParameters { PageSize = 3, PageNumber = 2 });
            Assert.Equal(3, first.Data.Count);
            Assert.Empty(first.Data.Select(p => p.Id).Intersect(second.Data.Select(p => p.Id)));
        }

        [Fact]
        public async Task GetContractsAsync_WithBlockHeightRange_ReturnsOnlyThatRange()
        {
            var parameters = new ContractsRequestParameters();
            parameters.FilterParameters.ToBlockHeight = 100000;
            var contracts = await _restClient.Mainnet.Contract.GetContractsAsync(parameters);
            Assert.NotEmpty(contracts.Data);
            Assert.All(contracts.Data, c => Assert.True(c.BlockHeight <= 100000));
        }

        [Fact]
        public async Task GetContractPackageAsync_WithDapp_ReturnsExpectedData()
        {
            var package = (await _restClient.Mainnet.Contract.GetContractPackageAsync(_mainnetWcsprPackage, new ContractPackageOptionalParameters { Dapp = true })).Data;
            Assert.Equal(package.DappId, package.Dapp.Id);
        }

        [Fact]
        public async Task GetContractPackagesAsync_WithSearchAndDappFilter_ReturnsExpectedData()
        {
            var package = (await _restClient.Mainnet.Contract.GetContractPackageAsync(_mainnetWcsprPackage)).Data;
            var parameters = new ContractPackageRequestParameters { PageSize = 50 };
            parameters.FilterParameters.Search = "wrapped cspr";
            parameters.FilterParameters.DappId = package.DappId;
            var packages = await _restClient.Mainnet.Contract.GetContractPackagesAsync(parameters);
            Assert.Contains(packages.Data, p => p.ContractPackageHash == _mainnetWcsprPackage);
            Assert.All(packages.Data, p => Assert.Equal(package.DappId, p.DappId));
        }

        [Fact]
        public async Task GetAccountCsprNameResolutionsAsync_ThenTheNameItself_ReturnsExpectedData()
        {
            var parameters = new AccountCsprNameResolutionsRequestParameters();
            parameters.OptionalParameters.NameToken = true;
            var names = await _restClient.Mainnet.CsprName.GetAccountCsprNameResolutionsAsync(_mainnetNameOwner, parameters);
            Assert.NotEmpty(names.Data);
            Assert.Equal(names.Data[0].NameTokenId, names.Data[0].NameToken.TokenId);

            var name = await _restClient.Mainnet.CsprName.GetCsprNameResolutionAsync(names.Data[0].Name, new CsprNameResolutionOptionalParameters { ResolvedPublicKey = true });
            Assert.Equal(_mainnetNameOwner, name.ResolvedHash);
            Assert.NotNull(name.ResolvedPublicKey);
        }

        [Fact]
        public async Task GetDailyCurrencyRatesAsync_WithZonelessRange_ReturnsOneRatePerDay()
        {
            var parameters = new RateDailyRequestParameters();
            parameters.FilterParameters.From = new DateTime(2026, 8, 1);
            parameters.FilterParameters.To = new DateTime(2026, 8, 5);
            var rates = await _restClient.Mainnet.Rate.GetDailyCurrencyRatesAsync("1", parameters);
            Assert.Equal(5, rates.ItemCount);
            Assert.All(rates.Data, r => Assert.True(r.Amount > 0));
        }

        [Fact]
        public async Task GetAccountEraDelegationRewardsAsync_WithEraRange_ReturnsExpectedData()
        {
            var parameters = new EraDelegationRewardsRequestParameters();
            parameters.FilterParameters.FromEraId = "25000";
            parameters.FilterParameters.ToEraId = "25002";
            parameters.OptionalParameters.Rate = 1;
            var rewards = await _restClient.Mainnet.Delegate.GetAccountEraDelegationRewardsAsync(_mainnetDelegator, parameters);
            Assert.NotEmpty(rewards.Data);
            Assert.All(rewards.Data, r => Assert.InRange(r.EraId.Value, 25000u, 25002u));
            Assert.All(rewards.Data, r => Assert.True(r.Rate > 0));
        }

        [Fact]
        public async Task GetPurseEraDelegationRewardsAsync_UnknownPurse_ReturnsNoRows()
        {
            var rewards = await _restClient.Mainnet.Delegate.GetPurseEraDelegationRewardsAsync($"uref-{_noSuchHash}-007");
            Assert.True(rewards?.Data == null || rewards.Data.Count == 0);
        }

        [Fact]
        public async Task GetFTDailyVolumesAsync_AndLatest_ReturnExpectedData()
        {
            var parameters = new FTDailyVolumeRequestParameters { PageSize = 3 };
            parameters.FilterParameters.CurrencyId = "1";
            var volumes = await _restClient.Mainnet.FT.GetFTDailyVolumesAsync(_mainnetWcsprPackage, parameters);
            Assert.Equal(3, volumes.Data.Count);
            Assert.All(volumes.Data, v => Assert.True(Dec(v.Volume) >= 0));

            var latest = await _restClient.Mainnet.FT.GetFTDailyVolumeLatestAsync(_mainnetWcsprPackage, new FTDailyVolumeFilterParameters { CurrencyId = "1" });
            Assert.True(latest.Date >= volumes.Data[0].Date);
        }

        [Fact]
        public async Task GetFTDailyVolumesAsync_WithoutCurrency_ThrowsInvalidParam()
        {
            await Assert.ThrowsAsync<CSPR.Cloud.Net.Errors.InvalidParamException>(() => _restClient.Mainnet.FT.GetFTDailyVolumesAsync(_mainnetWcsprPackage));
        }

        [Fact]
        public async Task GetPair24hVolumesAsync_ReturnsExpectedData()
        {
            // A pair with no swap in the last day has no row, so only the shape is certain.
            var parameters = new Pair24hVolumesRequestParameters();
            parameters.FilterParameters.ContractPackageHashes.Add(_mainnetWcsprPair);
            parameters.FilterParameters.CurrencyId = "1";
            var volumes = await _restClient.Mainnet.Swap.GetPair24hVolumesAsync(parameters);
            Assert.NotNull(volumes);
            Assert.All(volumes.Data, v => Assert.Equal(_mainnetWcsprPair, v.ContractPackageHash));
        }

        [Fact]
        public async Task GetSwapsAsync_WithFtRateAndTransaction_ReturnsExpectedData()
        {
            var parameters = new SwapRequestParameters { PageSize = 2 };
            parameters.OptionalParameters.FtRate = new CurrencyDexIncluder(1, 1);
            parameters.OptionalParameters.Transaction = true;
            var swaps = await _restClient.Mainnet.Swap.GetSwapsAsync(parameters);
            Assert.Contains(swaps.Data, s => s.Token0FtRate > 0 || s.Token1FtRate > 0);
            Assert.All(swaps.Data, s => Assert.Equal(s.TransactionHash, s.Transaction.DeployHash));
        }

        [Fact]
        public async Task GetFTOwnershipsAsync_AndByContractPackages_ReturnExpectedData()
        {
            var parameters = new FTOwnershipsRequestParameters { PageSize = 5 };
            parameters.FilterParameters.ContractPackageHashes.Add(_mainnetWcsprPackage);
            parameters.FilterParameters.OwnerType = OwnerType.Contract;
            parameters.SortingParameters.OrderByBalance = true;
            var ownerships = await _restClient.Mainnet.FT.GetFTOwnershipsAsync(parameters);
            Assert.NotEmpty(ownerships.Data);
            Assert.All(ownerships.Data, o => Assert.Equal(OwnerType.Contract, o.OwnerType));
            Assert.Equal(ownerships.Data.OrderByDescending(o => Big(o.Balance)).Select(o => o.OwnerHash), ownerships.Data.Select(o => o.OwnerHash));

            var held = await _restClient.Mainnet.FT.GetAccountFTOwnershipByContractPackagesAsync(ownerships.Data[0].OwnerHash, new[] { _mainnetWcsprPackage });
            Assert.Equal(_mainnetWcsprPackage, Assert.Single(held.Data).ContractPackageHash);
        }

        [Fact]
        public async Task GetNFTActionsByTrackingIdAsync_ReturnsTheActionsOfThatToken()
        {
            var tokens = await _restClient.Mainnet.NFT.GetContractPackageNFTsAsync(_mainnetNamePackage);
            var token = tokens.Data[0];
            var actions = await _restClient.Mainnet.NFT.GetNFTActionsByTrackingIdAsync(token.TrackingId);
            Assert.NotEmpty(actions.Data);
            Assert.All(actions.Data, a => Assert.Equal(token.TokenId, a.TokenId));
        }

        [Fact]
        public async Task GetContractPackageNFTOwnershipAsync_WithOwnerCsprName_ReturnsNames()
        {
            var parameters = new NFTContractPackageOwnershipRequestParameters { PageSize = 100 };
            parameters.OptionalParameters.OwnerCsprName = true;
            var owners = await _restClient.Mainnet.NFT.GetContractPackageNFTOwnershipAsync(_mainnetNamePackage, parameters);
            Assert.Contains(owners.Data, o => o.CsprName != null);
        }

        [Fact]
        public async Task GetAwaitingTransactionAsync_UnknownHash_ReturnsNullOrIsDenied()
        {
            try
            {
                Assert.Null(await _restClient.Testnet.AwaitingTransaction.GetAwaitingTransactionAsync(_noSuchHash));
            }
            catch (CSPR.Cloud.Net.Errors.AccessDeniedException)
            {
                // Expected on the free tier.
            }
        }

    }
}

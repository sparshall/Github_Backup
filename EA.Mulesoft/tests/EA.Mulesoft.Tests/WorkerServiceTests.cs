using System;
using System.Threading.Tasks;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using Moq;
using Xunit;
using System.Linq;
using Newtonsoft.Json;
using System.IO;
using Microsoft.Extensions.Logging;

namespace EA.Mulesoft.Tests
{
    public class WorkerServiceTests : BaseTestSetup<Worker>
    {
        private readonly ICorrelationIdManager _correlationIdManager;
        private readonly IWorkerService _testObject;
        private readonly Mock<IMulesoftConfigurationProvider> _mockConfigurationProvider;
        private readonly Mock<IWorkerHttpService> _mockWrapper;
        private readonly Mock<ILoggerWrapper<IWorkerService>> _mockLogger;

        private readonly Worker[] _singleWorkerResult = new[] {
            new Worker
            {
                UniversalId = "123",
                WorkerId = "123"
            }
        };

        public WorkerServiceTests()
        {
            _correlationIdManager = new CorrelationIdManager();
            _correlationIdManager.CorrelationId = "123";
            _mockWrapper = new Mock<IWorkerHttpService>();
            _mockLogger = new Mock<ILoggerWrapper<IWorkerService>>();
            _mockConfigurationProvider = new Mock<IMulesoftConfigurationProvider>();
            _mockConfigurationProvider.Setup(x => x.GetConfiguredMulesoftOptions()).Returns(new MulesoftOptions { QueryStringListSize = 500 });

            _testObject = new WorkerService(_mockLogger.Object, _mockWrapper.Object, _correlationIdManager, _mockConfigurationProvider.Object);
        }

        [Fact]
        public async Task GetAllWorkersAsync_Returns_Valid_Workers()
        {
            var options = new WorkerRequestOptions();
            var expected = new WorkersResponse();

            _mockWrapper.Setup(x => x.GetAllWorkersAsync(options, 0, 0)).ReturnsAsync(expected);

            var actual = await _testObject.GetWorkersAsync(options);

            _mockWrapper.Verify(x => x.GetAllWorkersAsync(options, 0, 0), Times.Once);
            _mockWrapper.Verify(x => x.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), 0, 0), Times.Once);

            Assert.Same(expected, actual);
        }

        [Fact]
        public async Task GetAllWorkersAsync_Invokes_Callback_With_Valid_Results()
        {
            var isDelegateInvoked = false;
            void CallbackDelegate()
            {
                isDelegateInvoked = true;
            }

            var context = SetupDbContext();

            _mockWrapper
                .Setup(x => x.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), 0, 0))
                .ReturnsAsync((WorkerRequestOptions o, int skip, int take) => new WorkersResponse { Data = _singleWorkerResult, Meta = new Meta { PageNumber = o.Page.Value, TotalPages = 2, TotalRecords = 20 } });

            var options = new WorkerRequestOptions
            {
                DeltaFrom = DateTime.Now.AddDays(-1),
                DeltaTo = DateTime.Now,
                EntryDate = DateTime.Now,
                Page = 1,
                UseBulkEndPoint = true
            };
            await _testObject.GetWorkersAsync(options, context, CallbackDelegate);

            Assert.True(isDelegateInvoked);
        }

        [Fact]
        public async Task GetWorkersAsync_Invokes_GetWorkersFromIdListAsync_When_List_Present()
        {
            var context = SetupDbContext();

            _mockWrapper
                .Setup(x => x.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((WorkerRequestOptions o, int skip, int take) => new WorkersResponse { Data = _singleWorkerResult, Meta = new Meta { PageNumber = o.Page.Value, TotalPages = 1, TotalRecords = o.Count.Value } });

            var options = new WorkerRequestOptions
            {
                IDs = new string[] { "11111", "22222" },
                IDType = WorkerIdType.WorkerId
            };
            await _testObject.GetWorkersAsync(options, context);

            // The presence of the listSkip and listTake arguments indicates the process flow through GetWorkersFromIdListAsync. Otherwise, they'd default to zero.
            _mockWrapper.Verify(m => m.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), 0, 500), Times.Once);

            // The GetWorkersFromIdListAsync method modifies the options argument for the IDs list calls.
            Assert.Equal(500, options.Count);
            Assert.Equal(1, options.Page);
        }

        //[Fact]
        //public async Task GetAllWorkersAsync_Logs_Success_Message()
        //{
        //    await _testObject.GetWorkersAsync(new WorkerRequestOptions());

        //    _mockLogger.Verify(x => x.Information(WorkerService.MULTIPLE_WORKER_SUCCESS), Times.Once);
        //    _mockLogger.Verify(x => x.Information(It.IsAny<string>()), Times.Once);
        //}

        //[Fact]
        //public async Task GetFutureWorkersAsync_Logs_Success_Message()
        //{
        //    var context = SetupDbContext(true);

        //    _mockWrapper
        //        .Setup(x => x.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), 0, 0))
        //        .ReturnsAsync(new WorkersResponse
        //        {
        //            Meta = new Meta
        //            {
        //                ActualRecordsThisRequest = 20,
        //                PageNumber = 1,
        //                TotalPages = 2
        //            },
        //            Data = _singleWorkerResult
        //        });

        //    await _testObject.GetFutureWorkersAsync(new WorkerRequestOptions(), context, null, true);

        //    //_mockLogger.Verify(x => x.Information(_testObject.GetFutureWorkersAsync.MULTIPLE_WORKER_SUCCESS), Times.Once);
        //    _mockLogger.Verify(x => x.Information(WorkerService.MULTIPLE_WORKER_SUCCESS), Times.Once);
        //    //_mockLogger.Verify(x => x.Information(It.IsAny<string>()), Times.Once);
        //}

        [Fact]
        public async Task GetAllWorkersAsync_Logs_Message_When_DbContext_Throws_Exception()
        {
            var context = SetupDbContext(true);

            _mockWrapper
                .Setup(x => x.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), 0, 0))
                .ReturnsAsync(new WorkersResponse
                {
                    Meta = new Meta
                    {
                        ActualRecordsThisRequest = 20,
                        PageNumber = 1,
                        TotalPages = 2
                    },
                    Data = _singleWorkerResult
                });

            await _testObject.GetWorkersAsync(new WorkerRequestOptions(), context);

            _mockLogger.Verify(x => x.Warn($"{BaseService<IWorkerService>.RESULTS_DB_FAIL} {EXCEPTION}"), Times.Once);
            _mockLogger.Verify(x => x.Fatal(WorkerService.MULTIPLE_WORKER_FAIL, It.IsAny<Exception>()), Times.Once);
        }

        [Fact]
        public async Task GetAllWorkersAsync_Returns_Null_When_GetAllWorkersAsync_Throws_Exception()
        {
            var exception = new Exception("Something bad happened");
            _mockWrapper.Setup(x => x.GetAllWorkersAsync(It.IsAny<WorkerRequestOptions>(), 0, 0)).Throws(exception);

            var actual = await _testObject.GetWorkersAsync(new WorkerRequestOptions());

            _mockLogger.Verify(x => x.Fatal(WorkerService.MULTIPLE_WORKER_FAIL, exception), Times.Once);
            _mockLogger.Verify(x => x.Fatal(It.IsAny<string>(), It.IsAny<Exception>()), Times.Once);

            Assert.Null(actual);
        }
        #region RemoveDuplicateWorkers

        [Theory]  //workerIDsAsString represent workerIds already in database, workerDuplicatesAsString represents duplicate workerIds in the current request/JSON
        [InlineData("./SampleData/DuplicateWorkersResponse.json", "397331", "340979")] 
        public void RemoveDuplicateWorkers_Removes_Duplicate_Workers(string fileName, string workerIdsAsString, string workerDuplicateAsString)
        {
            //Arrange
            var workerResponse = JsonConvert.DeserializeObject<WorkersResponse>(File.ReadAllText(fileName));
            var workerIds = workerIdsAsString.Split(",");
            var workerDuplicateInFile = workerDuplicateAsString.Split(",");

            //Act
            var actual = _testObject.RemoveDuplicateWorkers(workerIds, workerResponse);

            //Assert
            foreach(var x in workerIds)
                Assert.True(actual.Where(t=>t.WorkerId==x).Count()==0);

            foreach (var x in workerDuplicateInFile)
                Assert.True(actual.Where(t => t.WorkerId == x).Count() == 1);

        }

        [Theory]
        [InlineData("./SampleData/DuplicateWorkersResponse.json", "397331", "340979")] 
        [InlineData("./SampleData/WorkersResponse/WorkersResponse1.json", "002716,002749", "002715")] //the input file has 1 dpulicate record for 002715 and one record for 002716 and 002749 which will be seen as a duplicate  because it is in the list of already in the database IDs
        public void RemoveDuplicateWorkers_Logs_Warning_When_Duplicate_Exists(string fileName, string workerIdsAsString, string workerDuplicateAsString)
        {
            //Arrange
            var workerResponse = JsonConvert.DeserializeObject<WorkersResponse>(File.ReadAllText(fileName));
            var workerIds = workerIdsAsString.Split(",");
            var workerDuplicateInFile = workerDuplicateAsString.Split(",");


            //Act
            var actual = _testObject.RemoveDuplicateWorkers(workerIds, workerResponse);

            //Assert
            _mockLogger.Verify(t => t.Warn(It.IsAny<string>()), Times.Once);

            foreach(var x in workerIds)
                Assert.True(actual.Where(t=>t.WorkerId==x).Count()==0);

            foreach (var x in workerDuplicateInFile)
                Assert.True(actual.Where(t => t.WorkerId == x).Count() == 1);

        }
        #endregion RemoveDuplicateWorkers
        #region FutureWorkers

        #endregion FutureWorkers
    }
}

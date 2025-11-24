using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;
using wdstutowusmfusion.Services;
using wdstutowusmfusion.Services.Interfaces;
using EA.Email;
using EA.FileIO;
using EA.Mulesoft;
using EA.Mulesoft.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class ProcessDataDependencies
    {
        public const int PAGE_SIZE = 2;
        public const string OUTPUT_PATH = "Some/Output/Path";
        public const string OUTPUT_FILE = "SomeFileName";

        public Mock<ILogger<ProcessData>> Logger = new Mock<ILogger<ProcessData>>();
        public IOptions<DRATaskOptions> TaskOptions => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions() { });
        public IOptions<DRAFileIOOptions> FileOptions => Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions() { 
            PageSize = PAGE_SIZE, 
            OutputFile = OUTPUT_FILE, 
            OutputPath = OUTPUT_PATH 
        });

        public Mock<IStudentProviderV2> StudentProvider = new Mock<IStudentProviderV2>();

        public IntDbContext IntDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

        public Mock<IDemographicsTransformer> StudentDemographicsTransformer = new Mock<IDemographicsTransformer>();

        public Mock<IFileOutput<DemographicRow>> FileOutput = new Mock<IFileOutput<DemographicRow>>();

        public Mock<ICustomEmailObjects<WarningMessage>> EmailService = new Mock<ICustomEmailObjects<WarningMessage>>();

        public ProcessData ProcessData { get; set; }


        public ProcessDataDependencies()
        {
            if (IntDbContext.Database.IsInMemory())
                IntDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database was not in memory!");

            ProcessData = new ProcessData(
                Logger.Object, 
                TaskOptions, 
                FileOptions, 
                StudentProvider.Object,
                IntDbContext, 
                StudentDemographicsTransformer.Object, 
                FileOutput.Object,
                EmailService.Object);
        }
    }
}

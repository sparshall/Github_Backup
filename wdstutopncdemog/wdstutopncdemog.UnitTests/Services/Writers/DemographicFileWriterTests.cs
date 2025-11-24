using EA.FileIO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Linq.Expressions;
using wdstutopncdemog.Data;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Services.Writers;

namespace wdstutopncdemog.UnitTests.Services.Writers
{
    public class DemographicFileWriterTests
    {
        const string OUTPUT_PATH = "Some/Output/Path/";
        const string OUTPUT_FILE = "SomeOutputFile.csv";

        const int BATCH_SIZE = 10;

        Mock<ILogger<DemographicsFileWriter>> _logger = new Mock<ILogger<DemographicsFileWriter>>();
        Mock<IFileOutput<StudentDemographicsRow>> _fileOutput = new Mock<IFileOutput<StudentDemographicsRow>>();

        public IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase(databaseName: "StudentDemographicFileWriter").Options);
        public DemographicsFileWriter _studentDemographicsFileWriter;

        IOptions<DRAFileIOOptions> BuildFileIOOptions() =>
            Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions() { OutputPath = OUTPUT_PATH, OutputFile = OUTPUT_FILE });
        IOptions<StudentFilterOptions> BuildStudentFilterOptions() =>
            Microsoft.Extensions.Options.Options.Create(new StudentFilterOptions() { BatchSize = BATCH_SIZE });

        public DemographicFileWriterTests()
        {
            var fileIOOptions = BuildFileIOOptions();
            var filterOptions = BuildStudentFilterOptions();

            if (_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new InvalidOperationException("Database is not in memory!");

            _studentDemographicsFileWriter = new DemographicsFileWriter(_logger.Object, filterOptions, fileIOOptions, _intDbContext, _fileOutput.Object);
        }

        [Fact]
        public void WritesStudentDemographicRowsToFile()
        {
            var expectedStudentId = 12345;
            AddDemographicsRow(expectedStudentId);


            var numberOfLinesWritten = _studentDemographicsFileWriter.Write("Some correlation Id");


            Assert.Equal(1, numberOfLinesWritten);
            VerifyStudentSavedToFile(expectedStudentId);
        }

        [Fact]
        public void WritesMultipleBatchesOfStudentDemographicsRowsToFile()
        {
            var totalStudentCount = BATCH_SIZE * 2;
            for (int i = 0; i < totalStudentCount; i++)
                AddDemographicsRow(studentId: i);


            var numberOfLinesWritten = _studentDemographicsFileWriter.Write("Some correlation Id");


            Assert.Equal(totalStudentCount, numberOfLinesWritten);

            for (int i = 0; i < totalStudentCount; i++)
                VerifyStudentSavedToFile(i);
        }


        [Fact]
        public void UsesCorrectFileOptions()
        {
            AddDemographicsRow(12345);


            var numberOfLinesWritten = _studentDemographicsFileWriter.Write("Some correlation Id");


            VerifyFileOptions((SerializeToTextFileOptions x) =>
                !x.AppendToExistingFile &&
                !x.CreateEmptyFile &&
                x.IncludeHeader &&
                x.LineQualifier == Environment.NewLine &&
                x.OverwriteExistingFile &&
                x.Separator == "|" &&
                x.TextQualifier == "\"" &&
                x.DateTimeFormat == DateTimeFormats.AppendYearMonthDay
            );
        }

        [Fact]
        public void SubsequentBatchesDoNotIncludeTheFirstBatchFormattingOptions()
        {
            var totalStudentCount = BATCH_SIZE * 3;
            for (int i = 0; i < totalStudentCount; i++)
                AddDemographicsRow(studentId: i);


            var numberOfLinesWritten = _studentDemographicsFileWriter.Write("Some correlation Id");


            VerifyFileOptions((SerializeToTextFileOptions x) =>
                !x.AppendToExistingFile &&
                x.OverwriteExistingFile &&
                x.IncludeHeader
            , Times.Once());

            VerifyFileOptions((SerializeToTextFileOptions x) =>
                x.AppendToExistingFile &&
                !x.OverwriteExistingFile &&
                !x.IncludeHeader
            , Times.Exactly(2));
        }

        [Fact]
        public void WritesAnEmptyFileIfNoRowsAreAvailable()
        {
            _intDbContext.StudentDemographicsRows.RemoveRange(_intDbContext.StudentDemographicsRows);
            _intDbContext.SaveChanges();


            _studentDemographicsFileWriter.Write("Some Correlation Id");


            VerifyFileOptions((SerializeToTextFileOptions x) =>
                !x.AppendToExistingFile &&
                x.OverwriteExistingFile &&
                x.IncludeHeader
            , Times.Once());
        }

        #region Helpers
        void AddDemographicsRow(int studentId)
        {
            _intDbContext.StudentDemographicsRows.Add(new StudentDemographicsRow() { AccountNumber = studentId.ToString() });
            _intDbContext.SaveChanges();
        }

        void VerifyStudentSavedToFile(int expectedStudentId)
        {
            _fileOutput.Verify(x => x.SerializeCollectionToTextFile(
                It.Is<IEnumerable<StudentDemographicsRow>>(students => students.Count(student => student.AccountNumber == expectedStudentId.ToString()) == 1),
                OUTPUT_PATH,
                OUTPUT_FILE,
                It.IsAny<SerializeToTextFileOptions>()),
            Times.Once());
        }

        void VerifyFileOptions(Expression<Func<SerializeToTextFileOptions, bool>> match, Times? times = null)
        {
            _fileOutput.Verify(x => x.SerializeCollectionToTextFile(
                It.IsAny<IEnumerable<StudentDemographicsRow>>(),
                OUTPUT_PATH,
                OUTPUT_FILE,
                It.Is(match)
            ), times ?? Times.Once());
        }
        #endregion Helpers
    }
}

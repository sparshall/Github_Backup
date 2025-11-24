using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;
using wdstutowusmfusion.Queries;
using wdstutowusmfusion.Services;
using wdstutowusmfusion.Services.Interfaces;
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class DemographicsTransformerTests
    {
        int BATCH_SIZE = 5;

        Mock<ILogger<DemographicsTransformer>> _logger = new Mock<ILogger<DemographicsTransformer>>();
        IOptions<DRAFileIOOptions> FileOptions => Microsoft.Extensions.Options.Options.Create(new DRAFileIOOptions { PageSize = BATCH_SIZE });
        IOptions<DRATaskOptions> TaskOptions => Microsoft.Extensions.Options.Options.Create(new DRATaskOptions { });

        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("StudentDemographicsTransformerTests").Options);
        
        Mock<IStudentQuery> _studentQuery = new Mock<IStudentQuery>();

        Mock<IDemographicsRowBuilder> _rowBuilder = new Mock<IDemographicsRowBuilder>();

        DemographicsTransformer _transformer;

        public DemographicsTransformerTests()
        {
            InitializeDatabase();

            DefaultRowBuilderMock();

            _transformer = new DemographicsTransformer(_logger.Object, FileOptions, TaskOptions, _intDbContext, _studentQuery.Object, _rowBuilder.Object);
        }

        void InitializeDatabase()
        {
            if (_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database was not in memory!");
        }

        [Fact]
        public async Task Transform_CallsRowBuilderForEachStudent()
        {
            var batch1 = DefaultStudents(BATCH_SIZE);
            var batch2 = DefaultStudents(2);

            SetupStudentBatch(skip: 0, take: BATCH_SIZE, batch1);
            SetupStudentBatch(skip: BATCH_SIZE, take: BATCH_SIZE, batch2);


            await _transformer.Transform("Some Correlation Id");


            foreach (var student in batch1.Concat(batch2))
                _rowBuilder.Verify(x => x.Build(student), Times.Once);

            foreach (var student in batch2)
                _rowBuilder.Verify(x => x.Build(student), Times.Once);
        }

        [Fact]
        public async Task Transform_SavesBuiltRowsToDatabase()
        {
            var batch1 = DefaultStudents(BATCH_SIZE);
            var batch2 = DefaultStudents(2);

            SetupStudentBatch(skip: 0, take: BATCH_SIZE, batch1);
            SetupStudentBatch(skip: BATCH_SIZE, take: BATCH_SIZE, batch2);


            await _transformer.Transform("Some Correlation Id");


            foreach (var student in batch1.Concat(batch2))
                Assert.Contains(student.UniversalId, _intDbContext.DemographicRows.Select(d => d.static_id));
        }

        [Fact]
        public async Task Transform_ReturnsWarningsForFailedRow()
        {
            var batch = DefaultStudents(BATCH_SIZE);
            SetupStudentBatch(skip: 0, take: BATCH_SIZE, batch);

            var failingStudent = batch.First();
            var expectedException = new Exception("Some Exception");
            _rowBuilder.Setup(x => x.Build(failingStudent)).Throws(expectedException);


            var warnings = await _transformer.Transform("Some Correlation Id");


            var warning = Assert.Single(warnings);
            Assert.Contains(expectedException.Message, warning.Message);
            Assert.Equal(failingStudent.UniversalId, warning.UniversalID);
        }

        void DefaultRowBuilderMock()
        {
            _rowBuilder.Setup(x => x.Build(It.IsAny<StudentV2>()))
                .Returns((StudentV2 student) => new DemographicRow() { static_id = student.UniversalId, dynamic_id = Guid.NewGuid().ToString() });
        }

        void SetupStudentBatch(int skip, int take, IEnumerable<StudentV2> batch)
        {
            _studentQuery.Setup(x => x.HasAny(skip)).ReturnsAsync(true);
            _studentQuery.Setup(x => x.Get(skip, take)).ReturnsAsync(batch);
        }

        IEnumerable<StudentV2> DefaultStudents(int count)
        {
            List<StudentV2> students = new List<StudentV2>();

            for (int i = 0; i < count; i++)
                students.Add(DefaultStudent());

            return students;
        }

        StudentV2 DefaultStudent(string universalId = null) =>
            new StudentV2 { StudentId = Guid.NewGuid().ToString(), UniversalId = universalId ?? Guid.NewGuid().ToString() };
    }
}

using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using wdstutopncdemog.Data;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Queries;
using wdstutopncdemog.Services.Translators;

namespace wdstutopncdemog.UnitTests.Services.Translators
{
    public class DemographicsTranslationFactoryTests
    {
        const int BATCH_SIZE = 10;

        Mock<ILogger<DemographicsTranslationFactory>> _logger = new Mock<ILogger<DemographicsTranslationFactory>>();
        Mock<IDemographicsTranslationService> _translationService = new Mock<IDemographicsTranslationService>();
        Mock<IStudentQuery> _studentQuery = new Mock<IStudentQuery>();

        IOptions<DRATaskOptions> _taskOptions = Microsoft.Extensions.Options.Options.Create(new DRATaskOptions() { });
        IOptions<StudentFilterOptions> _filterOptions = Microsoft.Extensions.Options.Options.Create(new StudentFilterOptions() { BatchSize = BATCH_SIZE });

        IntDbContext _intDbContext = new IntDbContext(new DbContextOptionsBuilder<IntDbContext>().UseInMemoryDatabase("StudentDemographicsTranslationFactoryTests").Options);

        DemographicsTranslationFactory _factory;

        public DemographicsTranslationFactoryTests()
        {
            InitializeDatabase();

            _factory = new DemographicsTranslationFactory(_logger.Object, _taskOptions, _filterOptions, _translationService.Object, _studentQuery.Object, _intDbContext);
        }

        void InitializeDatabase()
        {
            if (_intDbContext.Database.IsInMemory())
                _intDbContext.Database.EnsureDeleted();
            else
                throw new Exception("Test database is not in memory!");
        }

        [Fact]
        public async Task Translate_ClearsExistingStudentDemographicsRow()
        {
            _intDbContext.StudentDemographicsRows.Add(new StudentDemographicsRow() { AccountNumber = "123" });
            _intDbContext.SaveChanges();


            await _factory.Translate("correlationId");


            Assert.Empty(_intDbContext.StudentDemographicsRows);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceForEachStudentInBatch()
        {
            var correlationId = "Some Correlation Id";

            var expectedStudents = DefaultStudents(BATCH_SIZE);
            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);


            await _factory.Translate(correlationId);


            foreach (var student in expectedStudents)
                VerifyStudentTranslated(correlationId, student);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceWithAllAthleticTeamsForBatch()
        {
            var correlationId = "Some Correlation Id";

            var expectedStudents = DefaultStudents(BATCH_SIZE);
            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);

            var expectedAthletics = new List<StudentAthleticsRecord>() { new StudentAthleticsRecord() { StudentId = expectedStudents.First().StudentId } };
            AddAthletics(expectedAthletics);

            await _factory.Translate(correlationId);


            foreach (var student in expectedStudents)
                VerifyStudentTranslated(correlationId, student, expectedAthleticsForBatch: expectedAthletics);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceWithAllHousingForBatch()
        {
            var correlationId = "Some Correlation Id";

            var expectedStudents = DefaultStudents(BATCH_SIZE);
            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);

            var expectedHousing = new List<StudentHousing>() { new StudentHousing() { StudentId = expectedStudents.First().StudentId } };
            AddHousing(expectedHousing);

            await _factory.Translate(correlationId);


            foreach (var student in expectedStudents)
                VerifyStudentTranslated(correlationId, student, expectedStudentHousing: expectedHousing);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceWithAllAcademicStatusForBatch()
        {
            var correlationId = "Some Correlation Id";

            var expectedStudents = DefaultStudents(BATCH_SIZE);
            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);

            var expectedAcademicStatus = new List<StudentAcademicStatusCode>() { new StudentAcademicStatusCode() { StudentId = expectedStudents.First().StudentId } };
            AddAcademicStatus(expectedAcademicStatus);

            await _factory.Translate(correlationId);


            foreach (var student in expectedStudents)
                VerifyStudentTranslated(correlationId, student, expectedAcademicStatus: expectedAcademicStatus);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceWithAllCreditHoursForBatch()
        {
            var correlationId = "Some Correlation Id";

            var expectedStudents = DefaultStudents(BATCH_SIZE);
            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);

            var expectedCreditHours = new List<StudentCreditHour>() { new StudentCreditHour() { StudentId = expectedStudents.First().StudentId } };
            AddCreditHours(expectedCreditHours);

            await _factory.Translate(correlationId);


            foreach (var student in expectedStudents)
                VerifyStudentTranslated(correlationId, student, expectedCreditHours: expectedCreditHours);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceWithAllFirstAttendenceRecordsForBatch()
        {
            var correlationId = "Some Correlation Id";

            var expectedStudents = DefaultStudents(BATCH_SIZE);
            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);

            var expectedFirstAttendenceRecords = new List<StudentFirstAttendenceRecord>() { new StudentFirstAttendenceRecord() { StudentId = expectedStudents.First().StudentId } };
            AddFirstAttendenceRecords(expectedFirstAttendenceRecords);

            await _factory.Translate(correlationId);


            foreach (var student in expectedStudents)
                VerifyStudentTranslated(correlationId, student, expectedFirstAttendenceRecords: expectedFirstAttendenceRecords);
        }

        [Fact]
        public async Task Translate_CallsTranslationServiceForMultipleBatches()
        {
            var correlationId = "Some Correlation Id";
            var secondBatchOfStudents = DefaultStudents(BATCH_SIZE - 3);

            SetupBatch(skip: 0, take: BATCH_SIZE, DefaultStudents(BATCH_SIZE));
            SetupBatch(skip: BATCH_SIZE, take: BATCH_SIZE, secondBatchOfStudents);


            await _factory.Translate(correlationId);


            foreach (var student in secondBatchOfStudents) 
                VerifyStudentTranslated(correlationId, student);
        }

        [Fact]
        public async Task Translate_SavesSuccessfulResponsesToDatabase()
        {
            var correlationId = "Some Correlation Id";
            var expectedStudents = DefaultStudents(2);

            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);
            foreach (var student in expectedStudents)
                MockStudentSuccess(correlationId, student);

            await _factory.Translate(correlationId);


            Assert.Equal(2, _intDbContext.StudentDemographicsRows.Count());
            Assert.Contains(_intDbContext.StudentDemographicsRows, x => x.AccountNumber == expectedStudents[0].StudentId);
            Assert.Contains(_intDbContext.StudentDemographicsRows, x => x.AccountNumber == expectedStudents[1].StudentId);
        }

        [Fact]
        public async Task Translate_ReturnsErrorResponsesFromTranslationService()
        {
            var correlationId = "Some Correlation Id";
            var expectedStudents = DefaultStudents(2);

            SetupBatch(skip: 0, take: BATCH_SIZE, expectedStudents);
            foreach (var student in expectedStudents)
                MockStudentException(correlationId, student);

            var errors = await _factory.Translate(correlationId);


            Assert.Equal(2, errors.Count());
            Assert.All(errors, x => Assert.IsType<ErrorResponse>(x));
            Assert.Contains(errors, x => x.Error.Log.StudentId == expectedStudents.First().StudentId);
            Assert.Contains(errors, x => x.Error.Log.StudentId == expectedStudents.Last().StudentId);
        }


        [Fact]
        public async Task Translate_ReturnsMixedOutputsFromMultipleBatches()
        {
            var correlationId = "Some Correlation Id";
            var firstBatch = DefaultStudents(10);

            var secondBatch = DefaultStudents(2);

            SetupBatch(skip: 0, take: BATCH_SIZE, firstBatch);
            SetupBatch(skip: BATCH_SIZE, take: BATCH_SIZE, secondBatch);

            var bothBatches = firstBatch.Concat(secondBatch).ToList();
            foreach (var student in bothBatches)
                MockStudentSuccess(correlationId, student);

            var erroringStudentInFirstBatch = SelectRandomStudent(firstBatch);
            MockStudentException(correlationId, erroringStudentInFirstBatch);

            var erroingStudentInSecondBatch = SelectRandomStudent(secondBatch);
            MockStudentException(correlationId, erroingStudentInSecondBatch);


            var errors = await _factory.Translate(correlationId);


            Assert.Equal(2, errors.Count());
            Assert.Contains(errors, x => x.Error.Log.StudentId == erroringStudentInFirstBatch.StudentId);
            Assert.Contains(errors, x => x.Error.Log.StudentId == erroingStudentInSecondBatch.StudentId);

            Assert.Equal(10, _intDbContext.StudentDemographicsRows.Count());

            var expectedSuccessfulStudents = bothBatches.Where(x => x.StudentId != erroringStudentInFirstBatch.StudentId && x.StudentId != erroingStudentInSecondBatch.StudentId);

            foreach (var student in expectedSuccessfulStudents)
                Assert.Contains(_intDbContext.StudentDemographicsRows, x => x.AccountNumber == student.StudentId);
        }

        StudentV2 SelectRandomStudent(List<StudentV2> batch) =>
            batch[new Random().Next(0, batch.Count)];

        List<StudentV2> DefaultStudents(int v)
        {
            var students = new List<StudentV2>();

            for (int i = 0; i < v; i++)
                students.Add(DefaultStudent());

            return students;
        }

        void MockStudentSuccess(string correlationId, StudentV2 student) =>
            _translationService.Setup(x => x.Translate(correlationId, student,
                    It.IsAny<IEnumerable<StudentAthleticsRecord>>(),
                    It.IsAny<IEnumerable<StudentHousing>>(),
                    It.IsAny<IEnumerable<StudentAcademicStatusCode>>(),
                    It.IsAny<IEnumerable<StudentCreditHour>>(),
                    It.IsAny<IEnumerable<StudentFirstAttendenceRecord>>()
                )).ReturnsAsync(new SuccessResponse(new StudentDemographicsRow() { AccountNumber = student.StudentId }));

        void MockStudentException(string correlationId, StudentV2 student) =>
            _translationService.Setup(x => x.Translate(
                correlationId, 
                student,
                It.IsAny<IEnumerable<StudentAthleticsRecord>>(),
                It.IsAny<IEnumerable<StudentHousing>>(),
                It.IsAny<IEnumerable<StudentAcademicStatusCode>>(),
                It.IsAny<IEnumerable<StudentCreditHour>>(),
                It.IsAny<IEnumerable<StudentFirstAttendenceRecord>>()
            )).ReturnsAsync(new ErrorResponse(new TranslationException(student.StudentId, correlationId, new Exception())));

        void SetupBatch(int skip, int take, List<StudentV2> students)
        {
            _studentQuery.Setup(x => x.HasAny(skip, take)).ReturnsAsync(true);
            _studentQuery.Setup(x => x.Get(skip, take)).ReturnsAsync(students);
        }

        StudentV2 DefaultStudent() =>
            new StudentV2()
            {
                StudentId = Guid.NewGuid().ToString()
            };

        void VerifyStudentTranslated(string correlationId, StudentV2 student,
                IEnumerable<StudentAthleticsRecord> expectedAthleticsForBatch = null,
                IEnumerable<StudentHousing> expectedStudentHousing = null,
                IEnumerable<StudentAcademicStatusCode> expectedAcademicStatus = null,
                IEnumerable<StudentCreditHour> expectedCreditHours = null,
                IEnumerable<StudentFirstAttendenceRecord> expectedFirstAttendenceRecords = null
            )
        {
            _translationService.Verify(x => x.Translate(
                correlationId,
                student,
                It.Is<IEnumerable<StudentAthleticsRecord>>(s => (expectedAthleticsForBatch ?? Enumerable.Empty<StudentAthleticsRecord>()).Count() == s.Count()),
                It.Is<IEnumerable<StudentHousing>>(s => (expectedStudentHousing ?? Enumerable.Empty<StudentHousing>()).Count() == s.Count()),
                It.Is<IEnumerable<StudentAcademicStatusCode>>(s => (expectedAcademicStatus ?? Enumerable.Empty<StudentAcademicStatusCode>()).Count() == s.Count()),
                It.Is<IEnumerable<StudentCreditHour>>(s => (expectedCreditHours ?? Enumerable.Empty<StudentCreditHour>()).Count() == s.Count()),
                It.Is<IEnumerable<StudentFirstAttendenceRecord>>(s => (expectedFirstAttendenceRecords ?? Enumerable.Empty<StudentFirstAttendenceRecord>()).Count() == s.Count())
            ), Times.Once);
        }

        void AddFirstAttendenceRecords(List<StudentFirstAttendenceRecord> expectedFirstAttendenceRecords)
        {
            _intDbContext.StudentFirstAttendenceRecords.AddRange(expectedFirstAttendenceRecords);
            _intDbContext.SaveChanges();
        }

        void AddCreditHours(List<StudentCreditHour> expectedCreditHours)
        {
            _intDbContext.StudentCreditHours.AddRange(expectedCreditHours);
            _intDbContext.SaveChanges();
        }

        void AddAcademicStatus(List<StudentAcademicStatusCode> expectedAcademicStatus)
        {
            _intDbContext.StudentAcademicStatusCodes.AddRange(expectedAcademicStatus);
            _intDbContext.SaveChanges();
        }

        void AddHousing(List<StudentHousing> expectedHousing)
        {
            _intDbContext.StudentHousingRecords.AddRange(expectedHousing);
            _intDbContext.SaveChanges();
        }

        void AddAthletics(List<StudentAthleticsRecord> expectedAthletics)
        {
            _intDbContext.StudentAthletics.AddRange(expectedAthletics);
            _intDbContext.SaveChanges();
        }

    }
}

using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Moq;
using wdstutopncdemog.Models;
using wdstutopncdemog.Queries;
using wdstutopncdemog.Services.Builders;
using wdstutopncdemog.Services.Translators;

namespace wdstutopncdemog.UnitTests.Services.Translators
{
    public class DemographicsTranslationServiceTests
    {

        Mock<IDemographicsRowBuilder> _rowBuilder = new Mock<IDemographicsRowBuilder>();
        Mock<IStudentOutdatedQuery> _studentOutdatedQuery = new Mock<IStudentOutdatedQuery>();
        Mock<IStudentFutureTermQuery> _studentFutureTermQuery = new Mock<IStudentFutureTermQuery>();

        DemographicsTranslationService _translationService;

        public DemographicsTranslationServiceTests()
        {
            _translationService = new DemographicsTranslationService(_rowBuilder.Object, _studentOutdatedQuery.Object, _studentFutureTermQuery.Object);
        }

        [Fact]
        public async Task Build_UsesStudentFromParameter()
        {
            var student = new StudentV2();


            await _translationService.Translate("correlationId", student);


            _rowBuilder.Verify(b => b.Build(student, null, null, null, null, null, null, false), Times.Once);
        }

        [Fact]
        public async Task Build_ReturnsOkFileOutResponseWithRow()
        {
            var student = new StudentV2();
            var row = new StudentDemographicsRow();

            _rowBuilder.Setup(b => b.Build(student, null, null, null, null, null, null, false)).Returns(row);


            var response = await _translationService.Translate("correlationId", student);


            Assert.Equal(row, response.Row);
            Assert.True(response.Succeeded);
        }

        [Fact]
        public async Task Build_ReturnsBadFileOutResponseOnErrorInRowBuilder()
        {
            var student = new StudentV2();
            var exception = new Exception();

            _rowBuilder.Setup(b => b.Build(student, null, null, null, null, null, null, false)).Throws(exception);


            var response = await _translationService.Translate("correlationId", student);


            Assert.False(response.Succeeded);
            Assert.Equal(exception, response.Error.InnerException);
        }

        [Fact]
        public async Task Build_UsesAthleticsMatchingIdFromParameters()
        {
            var expectedStudentId = "123";

            var student = new StudentV2() { StudentId = expectedStudentId };

            var unusedAthletics = new StudentAthleticsRecord() { StudentId = "Unused" };
            var athletics = new StudentAthleticsRecord() { StudentId = expectedStudentId };


            await _translationService.Translate("correlationId", student, athleticsForBatch: new List<StudentAthleticsRecord> { unusedAthletics, athletics });


            _rowBuilder.Verify(b => b.Build(student, null, It.Is<StudentAthleticsRecord>(r => r.StudentId == expectedStudentId), null, null, null, null, false), Times.Once);
        }

        [Fact]
        public async Task Build_UsesHousingFromIntDbContext() 
        {
            var expectedStudentId = "123";

            var student = new StudentV2() { StudentId = expectedStudentId };

            var unusedHousing = new StudentHousing() { StudentId = "Unused" };
            var housing = new StudentHousing() { StudentId = expectedStudentId };


            await _translationService.Translate("correlationId", student, housingForBatch: new List<StudentHousing> { unusedHousing, housing });


            _rowBuilder.Verify(b => b.Build(student, It.Is<StudentHousing>(r => r.StudentId == expectedStudentId), null, null, null, null, null, false), Times.Once);
        }

        [Fact]
        public async Task Build_UsesAcademicStatusFromIntDbContext()
        {
            var expectedStudentId = "123";

            var student = new StudentV2() { StudentId = expectedStudentId };

            var unusedAcademicStatus = new StudentAcademicStatusCode() { StudentId = "Unused" };
            var academicStatus = new StudentAcademicStatusCode() { StudentId = expectedStudentId };


            await _translationService.Translate("correlationId", student, academicStatusForBatch: new List<StudentAcademicStatusCode> { unusedAcademicStatus, academicStatus });


            _rowBuilder.Verify(b => b.Build(student, null, null, null, It.Is<StudentAcademicStatusCode>(r => r.StudentId == expectedStudentId), null, null, false), Times.Once);
        }

        [Fact]
        public async Task Build_UsesCreditHourFromIntDbContext()
        {
            var expectedStudentId = "123";

            var student = new StudentV2() { StudentId = expectedStudentId };

            var unusedCreditHour = new StudentCreditHour() { StudentId = "Unused" };
            var creditHour = new StudentCreditHour() { StudentId = expectedStudentId };


            await _translationService.Translate("correlationId", student, creditHourForBatch: new List<StudentCreditHour> { unusedCreditHour, creditHour });


            _rowBuilder.Verify(b => b.Build(student, null, null, null, null, It.Is<StudentCreditHour>(r => r.StudentId == expectedStudentId), null, false), Times.Once);
        }

        [Fact]
        public async Task Build_UsesStudentFirstAttendenceRecordFromIntDbContext()
        {
            var expectedStudentId = "123";

            var student = new StudentV2() { StudentId = expectedStudentId };

            var unusedStudentFirstAttendenceRecord = new StudentFirstAttendenceRecord() { StudentId = "Unused" };
            var studentFirstAttendenceRecord = new StudentFirstAttendenceRecord() { StudentId = expectedStudentId };


            await _translationService.Translate("correlationId", student, attendanceRecordForBatch: new List<StudentFirstAttendenceRecord> { unusedStudentFirstAttendenceRecord, studentFirstAttendenceRecord });


            _rowBuilder.Verify(b => b.Build(student, null, null, It.Is<StudentFirstAttendenceRecord>(r => r.StudentId == expectedStudentId), null, null, null, false), Times.Once);
        }

        [Fact]
        public async Task Build_UsesOutdatedStatusFromStudentOutdatedQuery() 
        {
            var profile = new StudentProfile();
            var student = new StudentV2() { StudentProfile = profile };

            _studentOutdatedQuery.Setup(x => x.IsOutdated(profile)).ReturnsAsync(true);


            await _translationService.Translate("correlationId", student);



            _rowBuilder.Verify(b => b.Build(student, null, null, null, null, null, null, true), Times.Once);
        }

        [Fact]
        public async Task Build_DoesNotCallStudentFutureTermDateQueryIfNotOutdated()
        {
            var profile = new StudentProfile();
            var student = new StudentV2() { StudentProfile = profile };

            _studentOutdatedQuery.Setup(x => x.IsOutdated(profile)).ReturnsAsync(false);


            await _translationService.Translate("correlationId", student);


            _studentFutureTermQuery.Verify(x => x.GetStartDate(It.IsAny<StudentV2>()), Times.Never);
        }

        [Fact]
        public async Task Build_CallsStudentFutureTermDateQueryIfOutdated()
        {
            var profile = new StudentProfile();
            var student = new StudentV2() { StudentProfile = profile };

            _studentOutdatedQuery.Setup(x => x.IsOutdated(profile)).ReturnsAsync(true);


            await _translationService.Translate("correlationId", student);


            _studentFutureTermQuery.Verify(x => x.GetStartDate(student), Times.Once);
        }

        [Fact]
        public async Task Build_CallsRowBuilderWithFutureTermStartDateIfOutdated()
        {
            var profile = new StudentProfile();
            var student = new StudentV2() { StudentProfile = profile };
            var futureTermStartDate = DateTimeOffset.Now;

            _studentOutdatedQuery.Setup(x => x.IsOutdated(profile)).ReturnsAsync(true);
            _studentFutureTermQuery.Setup(x => x.GetStartDate(student)).ReturnsAsync(futureTermStartDate);



            await _translationService.Translate("correlationId", student);


            _rowBuilder.Verify(b => b.Build(student, null, null, null, null, null, futureTermStartDate, true), Times.Once);
        }
    }
}

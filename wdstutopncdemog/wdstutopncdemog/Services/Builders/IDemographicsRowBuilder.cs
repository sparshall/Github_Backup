using EA.Mulesoft.Models.Domain;
using wdstutopncdemog.Models;

namespace wdstutopncdemog.Services.Builders
{
    public interface IDemographicsRowBuilder
    {
        public StudentDemographicsRow Build(
            StudentV2 student,
            StudentHousing? housing = null,
            StudentAthleticsRecord? athletics = null,
            StudentFirstAttendenceRecord? studentFirstAttendenceRecord = null,
            StudentAcademicStatusCode? academicStatus = null,
            StudentCreditHour? creditHour = null,
            DateTimeOffset? futureTermStartDate = null,
            bool isOutdated = false
        );
    }
}

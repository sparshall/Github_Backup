using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain
{
    public class EducationData : BaseModel
    {
        [JsonProperty("Education_id")]
        public string EducationId { get; set; }

        public string CountryOfEducation { get; set; }

        public string StateProvinceOfEducation { get; set; }

        public string StateCode { get; set; }

        public string School { get; set; }

        public string SchoolLocation { get; set; }

        public string EducationalInstitution { get; set; }

        public string EducationalInstitutionType { get; set; }

        public bool? CurrentlyEnrolledIndicator { get; set; }

        public string YearEnrolled { get; set; }

        public string EducationalDegree { get; set; }

        //[BER] unknown why this was not already defined
        public string EducationalDegreeDetail { get; set; }

        public string EducationalDegreeDesc { get; set; }

        public string EducationalDegreeDetailDesc { get; set; }

        public string EducationalDegreeCompleted { get; set; }

        public bool? HighestDegree { get; set; }

        public int? YearOfGraduation { get; set; }

        public string EducationalMajorFieldOfStudy { get; set; }

        public string GradePointAverage { get; set; }
    }
}

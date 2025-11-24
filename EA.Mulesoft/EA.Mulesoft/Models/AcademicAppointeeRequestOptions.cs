using System;

namespace EA.Mulesoft.Models
{
    public sealed class AcademicAppointeeRequestOptions
        : BaseRequestOptions
    {
        public string AcademicAffiliateId { get; set; }

        public string AcademicPersonId { get; set; }

        public string AcademicTrack { get; set; }

        public DateTimeOffset? AsOfEffectiveDate { get; set; }

        public bool ByActiveRole { get; set; }

        public bool ByAffiliate { get; set; }

        public bool ByStudent { get; set; }

        public bool ByWorker { get; set; }

        public string ContingentWorkerId { get; set; }

        public bool IncludeAppointmentData { get; set; }

        public bool IncludePersonalInformation { get; set; }

        public bool IncludePersonIdentificationData { get; set; }

        public bool IncludePersonNameData { get; set; }

        public bool IncludePhoto { get; set; }

        public bool IncludeReference { get; set; }

        public bool IncludeSSN { get; set; }

        public string StudentId { get; set; }

        public string WorkerId { get; set; }
    }
}

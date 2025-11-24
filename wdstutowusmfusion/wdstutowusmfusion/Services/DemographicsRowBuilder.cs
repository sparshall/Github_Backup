using wdstutowusmfusion.Models;
using wdstutowusmfusion.Services.Interfaces;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.IdentityModel.Tokens;
using PhoneNumber = EA.Mulesoft.Models.Domain.StudentsV2.PhoneNumber;

namespace wdstutowusmfusion.Services
{
    public class DemographicsRowBuilder : IDemographicsRowBuilder
    {
        public DemographicRow Build(StudentV2? student)
        {
            var row = new DemographicRow();

            #region Tables

            var name = student?.Name;

            var contact = student?.Contact;
            var emailAddresses = contact?.EmailAddresses;
            var phoneNumbers = contact?.PhoneNumbers;

            var profile = student?.StudentProfile;

            var biographic = student?.Biographic;
            var lifeEvents = biographic?.LifeEvents;


            #endregion Tables

            row.PreferredFirstName = name?.PreferredFirstName ?? "";
            row.PreferredLastName = name?.PreferredLastName ?? "";

            row.static_id = student?.UniversalId ?? "";
            row.dynamic_id = student?.StudentId ?? "";

            row.academic_year = profile?.LastAcademicPeriod ?? "";
            row.date_of_birth = lifeEvents?.BirthDate?.ToString("MM/dd") ?? ""; // We can't use year for DOB, MM/dd

            row.email = GetEmail(emailAddresses);

            row.ldap_username = student?.WUSTLKey ?? "";

            row.membership_type = "Student";

            row.phone_number = GetPhoneNumber(phoneNumbers);

            row.program_information = profile?.PrimaryProgramofStudy;

            row.membership_st_date = profile?.FirstAttendanceDate?.ToString("MM/dd/yyyy") ?? "";

            row.membership_end_date = profile?.InactiveStatusDate?.ToString("MM/dd/yyyy") ?? "";

            return row;
        }

        string? GetEmail(IEnumerable<StudentEmailV2>? emailAddresses)
        {
            if (emailAddresses.IsNullOrEmpty())
                return "";

            var institutionalEmails = emailAddresses?.Where(x => x.EmailType.ToLower() == "institutional");
            var primaryEmail = institutionalEmails?.FirstOrDefault(x => x.PrimaryIndicator == true);
            
            if (primaryEmail != null)
                return primaryEmail?.EmailAddress ?? "";
            
            if(!institutionalEmails.IsNullOrEmpty())
                return institutionalEmails?.FirstOrDefault()?.EmailAddress ?? "";

            return emailAddresses?.FirstOrDefault()?.EmailAddress ?? "";
        }

        string? GetPhoneNumber(IEnumerable<PhoneNumber>? phoneNumbers)
        {
            if (phoneNumbers.IsNullOrEmpty())
                return "";

            var primaryPhone = phoneNumbers?.FirstOrDefault(x => x.PrimaryIndicator == true);
            if (primaryPhone != null)
                return primaryPhone?.PhoneNumberFormatted ?? "";

            return phoneNumbers?.FirstOrDefault()?.PhoneNumberFormatted ?? "";
        }
    }
}

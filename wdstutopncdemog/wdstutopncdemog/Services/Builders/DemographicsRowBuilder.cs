using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.IdentityModel.Tokens;
using wdstutopncdemog.Models;
using wdstutopncdemog.Extensions;
using System.Text.RegularExpressions;
using Citizenship = EA.Mulesoft.Models.Domain.StudentsV2.Citizenship;

namespace wdstutopncdemog.Services.Builders
{
    /// <summary>
    /// This class handles mapping our data from MuleSoft to the StudentDemographicsRow model, 
    /// which is used to generate the output file as indicated by the 'OutputFile' variable.
    /// 
    /// StudentV2 is the student record from MuleSoft, the other records are generated from MuleSoft by sql in the DataRetriever class.
    /// </summary>
    public class DemographicsRowBuilder : IDemographicsRowBuilder
    {

        public StudentDemographicsRow Build(
            StudentV2 student, 
            StudentHousing? housing = null, 
            StudentAthleticsRecord? athleticsRecord = null,
            StudentFirstAttendenceRecord? firstAttendanceRecord = null, 
            StudentAcademicStatusCode? academicStatusCode = null, 
            StudentCreditHour? creditHour = null,
            DateTimeOffset? futureTermStartDate = null,
            bool isOutdated = false)
        {
            #region Tables

            var name = student?.Name;
            var biographic = student?.Biographic;
            var languages = biographic?.FluentLanguages;
            var lifeEvents = biographic?.LifeEvents;
            var genders = biographic?.Genders;
            var demographic = student?.Demographic;
            var ethnicities = demographic?.Ethnicities;
            var citizenships = demographic?.Citizenships;
            var contact = student?.Contact;
            var studentFriendsAndFamily = student?.StudentFriendsandFamilyData;
            var profile = student?.StudentProfile;
            var financialAidRecords = student?.FinancialAidRecordforStudentData;

            #endregion Tables 


            #region Mapping

            var row = new StudentDemographicsRow();

            row.AccountNumber = GetAccountNumber(student);

            row.ExternalNumber = student.UniversalId;

            row.UsernameInExternalDirectory = student.WUSTLKey;

            row.Title = name?.Prefix;
            row.PreferredFirstName = GetPreferredFirstName(name);
            row.FirstName = name?.FirstName;
            row.MiddleName = GetMiddleName(name);
            row.LastName = name?.LastName;
            row.Suffix = name?.Suffix;

            row.DOB = lifeEvents?.BirthDate.To_MM_dd_yyyy();

            row.SexCode = GetSexCode(genders);

            row.EthnicityCode = GetEthnicityCode(demographic, ethnicities);

            row.RaceCode = "";

            row.MaritalStatusCode = GetMaritalStatusCode(demographic);

            row.Email1 = GetEmail1(contact);

            var localMobilePhone = GetLocalMobilePhone(contact);
            row.MobilePhone = localMobilePhone;
            row.LocalPhone = localMobilePhone;

            var localAddress = GetLocalAddress(contact);
            row.LocalAddr1 = localAddress?.AddressLine1;
            row.LocalAddr2 = localAddress?.AddressLine2;
            row.LocalCity = localAddress?.City;
            row.LocalState = localAddress?.StateProvinceCode;
            row.LocalZip = localAddress?.PostalCode;
            row.LocalCountry = localAddress?.CountryCode;

            var homeAddress = GetHomeAddress(contact);
            row.PermAddr1 = homeAddress?.AddressLine1;
            row.PermAddr2 = homeAddress?.AddressLine2;
            row.PermCity = homeAddress?.City;
            row.PermState = homeAddress?.StateProvinceCode;
            row.PermZip = homeAddress?.PostalCode;
            row.PermCountry = homeAddress?.CountryCode;

            row.PermPhone = GetHomePhone(contact);

            var emergencyContact1 = GetEmergencyContact(studentFriendsAndFamily);
            row.EmerContactName = emergencyContact1?.StudentProxy;
            row.EmerContactRelationship = GetEmergencyContactRelationship(emergencyContact1);

            var emergencyContact1Address = GetEmergencyContactAddress(emergencyContact1);
            row.EmerAddress1 = emergencyContact1Address?.AddressLine1;
            row.EmerAddress2 = emergencyContact1Address?.AddressLine2;
            row.EmerCity = emergencyContact1Address?.City;
            row.EmerState = emergencyContact1Address?.StateProvinceCode;
            row.EmerZip = emergencyContact1Address?.PostalCode;
            row.EmerCountry = emergencyContact1Address?.CountryCode;

            row.EmerPhone = GetEmergencyContactPhone(emergencyContact1);
            row.EmerMobilePhone = GetEmergencyContactMobile(emergencyContact1);
            row.EmerEmail = GetEmergencyContactEmail(emergencyContact1);

            row.StudentFlag = GetStudentFlag(student);

            row.EmployeeFlag = profile?.IsEmployee.ToBitValue() ?? "0";

            row.FirstAttendanceDate = GetFirstAttendanceDate(firstAttendanceRecord, academicStatusCode, isOutdated, futureTermStartDate);

            row.LastEnrollmentTermCode = GetLastEnrollmentTermCode(profile);

            row.AcademicStatusCode = GetAcademicStatusCode(firstAttendanceRecord, academicStatusCode, isOutdated);

            row.AcademicLevel = profile?.ClassStanding ?? profile?.PrimaryAcademicLevel;

            row.CreditHours = (creditHour?.CreditHours ?? default).ToString("F2");

            row.CampusCode = profile?.PrimaryCampus;

            row.RemoteLearningOnly = profile?.IsRemoteLearner.ToBitValue() ?? "0";

            row.SchoolCode = profile?.PrimaryAcademicUnit_id;

            row.Program = GetProgram(profile);

            row.Major1Code = GetMajor1Code(profile);
            row.Major1Description = profile?.PrimaryProgramofStudy;

            var secondaryProgramOfStudy = GetSecondaryProgramOfStudy(profile, financialAidRecords);
            row.Major2Code = secondaryProgramOfStudy?.ProgramofStudy_id?.Replace("POS_", "");
            row.Major2Description = secondaryProgramOfStudy?.ProgramofStudy;

            row.GraduationClassYear = "";
            row.GraduationDate = GetGraduationDate(profile);

            row.OnCampusResidentFlag = (housing?.OnCampusResidentFlag ?? 0).ToString();

            row.InternationalFlag = GetInternationalFlag(citizenships);

            row.CountryOfOrigin = GetCountryOfOrigin(lifeEvents);

            row.VisaType = "";

            row.IsAthlete = (athleticsRecord?.IsAthlete ?? false).ToBitValue();

            row.SportCode = GetSportCode(athleticsRecord?.SportsCode1);
            row.SportCode2 = GetSportCode(athleticsRecord?.SportsCode2);
            row.SportCode3 = GetSportCode(athleticsRecord?.SportsCode3);

            row.WithdrawalDate = profile?.StudentWithdrawalDate.To_MM_dd_yyyy();

            row.EligibilityPlanCode = GetEligibilityPlanCode(profile, row.AcademicStatusCode);

            row.EligibilityTermCode = GetEligibilityTermCode(academicStatusCode, row.AcademicStatusCode);

            row.StudentStatus = profile?.LoadStatus;

            row.PrimaryLanguage = GetPrimaryLanguages(languages);

            row.PrimaryProgramOfStudyStatus = GetPrimaryProgramOfStudy(profile, financialAidRecords)?.StudentProgramofStudyRecordStatus;

            row.EthnicityHispanic = IsEthnicity("Hispanic_or_Latino_United_States_of_America", ethnicities);
            row.EthnicityNativeAmerican = IsEthnicity("American_Indian_or_Alaska_Native_United_States_of_America", ethnicities);
            row.EthnicityAsian = IsEthnicity("Asian_United_States_of_America", ethnicities);
            row.EthnicityBlack = IsEthnicity("Black_or_African_American_United_States_of_America", ethnicities);
            row.EthnicityPacificIslander = IsEthnicity("Native_Hawaiian_or_Other_Pacific_Islander_United_States_of_America", ethnicities);
            row.EthnicityWhite = IsEthnicity("White_United_States_of_America", ethnicities);

            row.EthnicityNonResident = IsNonResident(citizenships);
            row.EthnicityNotReported = IsEthnicityReported(ethnicities);

            var emergencyContact2 = GetEmergencyContact(studentFriendsAndFamily, skip: 1);
            row.EmerContact2Name = emergencyContact2?.StudentProxy;
            row.EmerContact2Relationship = GetEmergencyContactRelationship(emergencyContact2);

            var emergencyContact2Address = GetEmergencyContactAddress(emergencyContact2);
            row.Emer2Address1 = emergencyContact2Address?.AddressLine1;
            row.Emer2Address2 = emergencyContact2Address?.AddressLine2;
            row.Emer2City = emergencyContact2Address?.City;
            row.Emer2State = emergencyContact2Address?.StateProvinceCode;
            row.Emer2Zip = emergencyContact2Address?.PostalCode;
            row.Emer2Country = emergencyContact2Address?.CountryCode;

            row.Emer2Phone = GetEmergencyContactPhone(emergencyContact2);
            row.Emer2MobilePhone = GetEmergencyContactMobile(emergencyContact2);
            row.Emer2Email = GetEmergencyContactEmail(emergencyContact2);

            row.GenderIdentity = GetGenderIdentity(genders);

            row.PreferredPronouns = GetPronouns(genders);

            row.SexualOrientation = biographic?.SexualOrientation;

            row.Residence = housing?.Residence;

            row.AcademicSpecialCategory = student?.PrimaryAffiliation;

            #endregion Mapping

            return row;
        }

        string? GetFirstAttendanceDate(StudentFirstAttendenceRecord? firstAttendanceRecord, StudentAcademicStatusCode? academicStatusCode, bool isOutdated, DateTimeOffset? futureTermStartDate)
        {
            if (isOutdated && futureTermStartDate != null && academicStatusCode?.AcademicStatusCode?.ToLower() == "future" && firstAttendanceRecord?.FirstAttendanceDate < DateTime.Now)
                return futureTermStartDate?.To_MM_dd_yyyy();

            return firstAttendanceRecord?.FirstAttendanceDate.To_MM_dd_yyyy();
        }

        string? GetAcademicStatusCode(StudentFirstAttendenceRecord? firstAttendanceRecord, StudentAcademicStatusCode? academicStatusCode, bool isOutdated)
        {
            if(academicStatusCode?.AcademicStatusCode?.ToLower() == "future" && !isOutdated && firstAttendanceRecord?.FirstAttendanceDate < DateTime.Now)
                return "Active";

            return academicStatusCode?.AcademicStatusCode;
        }

        string? GetPreferredFirstName(StudentNameV2? name)
        {
            if (name == null || name.PreferredFirstName.IsNullOrEmpty())
                return "";

            if (name.PreferredFirstName == name.FirstName)
                return "";

            return name?.PreferredFirstName;
        }

        string GetMiddleName(StudentNameV2? name)
        {
            if (name == null || name.MiddleName.IsNullOrEmpty())
                return "";

            return name?.MiddleName?.FirstOrDefault() + "";
        }

        string GetAccountNumber(StudentV2 student)
        {
            if (student == null || student.StudentId == null)
                throw new ArgumentNullException("Error building StudentDemographicsDatabaseRow, a StudentID is required but was null!");

            if(int.TryParse(student.StudentId, out int studentId))
                return studentId.ToString();
            else
                throw new ArgumentException("Error building StudentDemographicsDatabaseRow, StudentId must be an integer!");
        }

        string? GetSexCode(IEnumerable<StudentGenderV2>? genders)
        {
            if (genders.IsNullOrEmpty()) return "U";

            if (genders.Any(x => x?.GenderType?.ToLower() == "x-non-binary")) return "X";

            if (genders.Any(x => x?.GenderType?.ToLower() == "male")) return "M";

            if (genders.Any(x => x.GenderType?.ToLower() == "female")) return "F";

            return "U";
        }

        string? GetEthnicityCode(StudentDemographicV2? demographic, IEnumerable<Ethnicities>? ethnicities)
        {
            if (!ethnicities.IsNullOrEmpty() && (ethnicities?.All(e => e?.Ethnicity?.ToLower() == "not_specified_united_states_of_america") ?? false))
                return "UNK";

            if (demographic?.EthnicCategory?.EthnicityCat == true)
                return "2135-2";
            else
                return "2186-5";
        }

        string? GetMaritalStatusCode(StudentDemographicV2? demographic)
        {
            if (demographic == null || demographic.MaritalStatus.IsNullOrEmpty()) return "U";

            return demographic.MaritalStatus.ToLower() switch
            {
                "married_united_states_of_america" => "M",
                "single_united_states_of_america" => "S",
                "divorced_united_states_of_america" => "D",
                "domestic_partner_united_states_of_america" => "P",
                "separated_united_states_of_america" => "E",
                "widowed_united_states_of_america" => "W",
                _ => "O",
            };
        }

        string? GetEmail1(StudentContactV2? contact)
        {
            var primaryInstitutionalEmail = contact?.EmailAddresses?.FirstOrDefault(x => x?.EmailType?.ToLower() == "institutional" && x?.PrimaryIndicator == true)?.EmailAddress;
            if (!primaryInstitutionalEmail.IsNullOrEmpty()) return primaryInstitutionalEmail;

            var primaryWorkEmail = contact?.EmailAddresses?.FirstOrDefault(x => x?.EmailType?.ToLower() == "work" && x?.PrimaryIndicator == true)?.EmailAddress;
            if (!primaryWorkEmail.IsNullOrEmpty()) return primaryWorkEmail;

            return null;
        }

        string? GetLocalMobilePhone(StudentContactV2? contact)
        {
            var homeMobilePhones = contact?.PhoneNumbers?.Where(x => x?.PhoneType?.ToLower() == "home" && x?.DeviceType?.ToLower() == "mobile");

            var primaryHomeMobilePhone = homeMobilePhones?.FirstOrDefault(x => x?.PrimaryIndicator == true)?.Number;
            if (!primaryHomeMobilePhone.IsNullOrEmpty()) return primaryHomeMobilePhone;

            var homeMobilePhone = homeMobilePhones?.FirstOrDefault()?.Number;
            if (!homeMobilePhone.IsNullOrEmpty()) return homeMobilePhone;

            return null;
        }

        StudentAddressV2? GetLocalAddress(StudentContactV2? contact)
        {
            var orderedAddresses = contact?.Addresses?.OrderByDescending(x => x?.AddressEffectiveDate).ThenByDescending(x => x.Id);

            var institutionalAddress = orderedAddresses?.FirstOrDefault(x => x?.AddressType?.ToLower() == "institutional");
            if (institutionalAddress != null) return institutionalAddress;

            var homeLocalAddresses = orderedAddresses?.OrderByDescending(x => x?.AddressEffectiveDate).Where(x =>
                x?.AddressType?.ToLower() == "home"
                && (x?.AddressUsage?.Any(u => u.UsageId?.ToLower() == "student_local_address") ?? false)
            );

            var primaryHomeLocalAddress = homeLocalAddresses?.FirstOrDefault(x => x?.PrimaryIndicator == true);
            if (primaryHomeLocalAddress != null) return primaryHomeLocalAddress;

            var nonPrimaryHomeLocalAddress = homeLocalAddresses?.FirstOrDefault();
            return nonPrimaryHomeLocalAddress;
        }

        StudentAddressV2? GetHomeAddress(StudentContactV2? contact)
        {
            var orderedAddresses = contact?.Addresses?.OrderByDescending(x => x?.AddressEffectiveDate).ThenByDescending(x => x.Id);

            var homeAddresses = orderedAddresses?.Where(x =>
                x?.AddressType.ToLower() == "home"
                && (!(x?.AddressUsage?.Any(x => x.UsageId?.ToLower() == "student_local_address")) ?? true)
            );

            var primaryHomeAddress = homeAddresses?.FirstOrDefault(x => x?.PrimaryIndicator == true);
            if (primaryHomeAddress != null) return primaryHomeAddress;

            var nonPrimaryHomeAddress = homeAddresses?.FirstOrDefault();
            if (nonPrimaryHomeAddress != null) return nonPrimaryHomeAddress;

            return null;
        }

        string? GetHomePhone(StudentContactV2? contact)
        {
            var homeLandlines = contact?.PhoneNumbers?.Where(x => x?.PhoneType?.ToLower() == "home" && x?.DeviceType?.ToLower() == "landline");

            var primaryHomeLandline = homeLandlines?.FirstOrDefault(x => x?.PrimaryIndicator == true)?.Number;
            if (!primaryHomeLandline.IsNullOrEmpty()) return primaryHomeLandline;

            var homeLandline = homeLandlines?.FirstOrDefault()?.Number;
            return homeLandline;
        }

        StudentFriendsandFamilyData? GetEmergencyContact(IList<StudentFriendsandFamilyData>? studentFriendsAndFamily, int skip = 0)
        {
            if (studentFriendsAndFamily.IsNullOrEmpty()) return null;

            bool IsEmergencyContact(StudentFriendsandFamilyData x, int _) =>
                x?.StudentProxyRelationshipTypes?.Any(t => t.RelationshipTypeId.ToLower() == "emergency contact") ?? false;

            return studentFriendsAndFamily
                .Where(IsEmergencyContact)
                .Skip(skip)
                .FirstOrDefault();
        }

        string? GetEmergencyContactRelationship(StudentFriendsandFamilyData? emergencyContact)
        {
            if (emergencyContact == null) return null;

            if (!emergencyContact.StudentProxyRelationship.IsNullOrEmpty()) return emergencyContact.StudentProxyRelationship;

            var otherRelationshipTypes = emergencyContact?.StudentProxyRelationshipTypes?.Where(x => x?.RelationshipTypeId?.ToLower() != "emergency contact" && x.RelationshipTypeId != null);

            if (otherRelationshipTypes.Any())
                return string.Join(",", otherRelationshipTypes.Select(x => x.RelationshipTypeId));


            return "Unknown";
        }

        StudentAddressV2? GetEmergencyContactAddress(StudentFriendsandFamilyData? emergencyContact) =>
            emergencyContact?.Contact?.Addresses?.OrderByDescending(x => x?.AddressEffectiveDate)?.FirstOrDefault(x => x?.PrimaryIndicator == true);

        string? GetEmergencyContactPhone(StudentFriendsandFamilyData? emergencyContact)
        {
            var landlines = emergencyContact?.Contact?.PhoneNumbers?.Where(x => x?.DeviceType?.ToLower() == "landline");

            var primaryLandline = landlines?.FirstOrDefault(x => x?.PrimaryIndicator == true);
            if (primaryLandline != null) return primaryLandline.Number;

            var nonPrimaryLandline = landlines?.FirstOrDefault();
            if (nonPrimaryLandline != null) return nonPrimaryLandline.Number;

            return null;
        }

        string? GetEmergencyContactMobile(StudentFriendsandFamilyData? emergencyContact)
        {
            var mobiles = emergencyContact?.Contact?.PhoneNumbers?.Where(x => x?.DeviceType?.ToLower() == "mobile");

            var primaryMobile = mobiles?.FirstOrDefault(x => x?.PrimaryIndicator == true);
            if (primaryMobile != null) return primaryMobile.Number;

            var nonPrimaryMobile = mobiles?.FirstOrDefault();
            if (nonPrimaryMobile != null) return nonPrimaryMobile.Number;

            return null;
        }

        string? GetEmergencyContactEmail(StudentFriendsandFamilyData? emergencyContact1)
        {
            var primaryEmail = emergencyContact1?.Contact?.EmailAddresses?.FirstOrDefault(x => x?.PrimaryIndicator == true);
            if (primaryEmail != null) return primaryEmail.EmailAddress;

            var nonPrimaryEmail = emergencyContact1?.Contact?.EmailAddresses?.FirstOrDefault();
            if (nonPrimaryEmail != null) return nonPrimaryEmail.EmailAddress;

            return null;
        }

        string? GetStudentFlag(StudentV2 student) =>
            (student?.PersonType?.ToLower() == "student").ToBitValue();

        string? GetLastEnrollmentTermCode(StudentProfile? profile)
        {
            var lastPeriod = profile?.LastAcademicPeriod;
            if (lastPeriod == null) return null;

            string program = GetProgramCode(lastPeriod);
            string term = GetTermCode(lastPeriod);
            string year = GetYear(lastPeriod);

            return $"{program}{term}{year}";
        }

        string GetProgramCode(string period)
        {
            var lowercasePeriod = period.ToLower();
            if (lowercasePeriod.Contains("legacy medicine")) return "LM";
            if (lowercasePeriod.Contains("medicine")) return "ME";
            if (lowercasePeriod.Contains("online law")) return "OL";
            else return "";
        }

        string GetTermCode(string period)
        {
            var lowercasePeriod = period.ToLower();
            if (lowercasePeriod.Contains("fall")) return "FL";
            if (lowercasePeriod.Contains("spring")) return "SP";
            if (lowercasePeriod.Contains("summer")) return "SU";
            if (lowercasePeriod.Contains("winter")) return "WI";
            if (lowercasePeriod.Contains("year")) return "YR";
            else return "";
        }

        string GetYear(string period)
        {
            var fourDigitRegex = new Regex(@"\b\d{4}\b");

            var match = fourDigitRegex.Match(period);

            return match.Success ? match.Value : "";
        }

        string? GetProgram(StudentProfile? profile)
        {
            var level = profile?.PrimaryAcademicLevel_id ?? "";
            if (!level.IsNullOrEmpty()) level = $"({level})";

            var academicUnit = profile?.PrimaryCoordinatingAU ?? "";

            return $"{level} {academicUnit}".Trim().Truncate(40);
        }

        string? GetMajor1Code(StudentProfile? profile)
        {
            var primaryProgramOfStudy = profile?.PrimaryProgramofStudyId;
            if (primaryProgramOfStudy.IsNullOrEmpty()) return null;

            return primaryProgramOfStudy?.Replace("POS_", "");
        }

        StudentProgramofStudy? GetSecondaryProgramOfStudy(StudentProfile? profile, IList<FinancialAidRecordforStudentData>? financialAidRecords)
        {
            var primaryProgramOfStudy = GetPrimaryProgramOfStudy(profile, financialAidRecords);
            if (primaryProgramOfStudy == null) return null;

            var allProgramsOfStudy = GetAllProgramsOfStudy(financialAidRecords);
            if (allProgramsOfStudy.IsNullOrEmpty()) return null;

            var nonPrimaryProgramsOfStudy = allProgramsOfStudy?
                .Where(p =>
                    p.ProgramofStudy_id != primaryProgramOfStudy.ProgramofStudy_id
                    && p.StudentProgramofStudyRecordStatus_id == primaryProgramOfStudy.StudentProgramofStudyRecordStatus_id
                    && p.ProgramofStudyType_id.ToLower() == "program")
                .OrderBy(x => x.Id);

            return nonPrimaryProgramsOfStudy?.FirstOrDefault();
        }
        
        StudentProgramofStudy? GetPrimaryProgramOfStudy(StudentProfile? profile, IList<FinancialAidRecordforStudentData>? financialAidRecords)
        {
            var primaryProgramOfStudyId = profile?.PrimaryProgramofStudyId;
            var primaryAcademicRecordId = profile?.PrimaryAcademicRecordId;

            if (primaryProgramOfStudyId == null
                || financialAidRecords.IsNullOrEmpty()
                || financialAidRecords.All(x => x.AcademicRecordsforStudent.IsNullOrEmpty())
                || financialAidRecords.All(x => x.AcademicRecordsforStudent.All(y => y.StudentProgramofStudyRecords.IsNullOrEmpty())))
                return null;

            var primaryAcademicRecord = financialAidRecords
                ?.SelectMany(x => x.AcademicRecordsforStudent)
                ?.FirstOrDefault(x => x.StudentRecordId == primaryAcademicRecordId);

            var primaryProgramOfStudy = primaryAcademicRecord?.StudentProgramofStudyRecords
                ?.FirstOrDefault(x => x.ProgramofStudy_id == primaryProgramOfStudyId);

            if (primaryProgramOfStudy != null)
                return primaryProgramOfStudy;

            var recordMatchingPrimaryProgramId = financialAidRecords?
                .SelectMany(x => x.AcademicRecordsforStudent)
                .SelectMany(x => x.StudentProgramofStudyRecords)
                .FirstOrDefault(x => x.ProgramofStudy_id == primaryProgramOfStudyId);

            return recordMatchingPrimaryProgramId;
        }

        IEnumerable<StudentProgramofStudy>? GetAllProgramsOfStudy(IList<FinancialAidRecordforStudentData>? financialAidRecords)
        {
            var allAcademicRecords = financialAidRecords?.SelectMany(f => f.AcademicRecordsforStudent);

            return allAcademicRecords?.SelectMany(a => a.StudentProgramofStudyRecords)
                ?? Enumerable.Empty<StudentProgramofStudy>();
        }

        string? GetGraduationDate(StudentProfile? profile)
        {
            var conferralDate = profile?.ConferralDate;
            if (conferralDate == null) return null;

            var isFutureDate = conferralDate > DateTimeOffset.Now;
            if (isFutureDate) return null;

            return conferralDate.To_MM_dd_yyyy();
        }

        string? GetInternationalFlag(List<Citizenship>? citizenships)
        {
            var isInternational = citizenships?.Any(x =>
                x?.CitizenshipStatusCode?.ToLower() == "non-resident_alien_united_states_of_america"
                || x?.CitizenshipStatusCode?.ToLower() == "non-citizen_resident_united_states_of_america"
            ) ?? false;

            var hasDomesticStatus = citizenships?.Any(x =>
                x?.CitizenshipStatusCode?.ToLower() == "citizen_united_states_of_america"
                || x?.CitizenshipStatusCode?.ToLower() == "naturalized_citizen_united_states_of_america"
                || x?.CitizenshipStatusCode?.ToLower() == "resident_alien_united_states_of_america"
            ) ?? false;

            return (isInternational && !hasDomesticStatus).ToBitValue();
        }

        string? GetCountryOfOrigin(StudentLifeEventsV2? lifeEvents)
        {
            var countryOfOrigin = lifeEvents?.BirthCountryCode;

            if (countryOfOrigin.IsNullOrEmpty())
                countryOfOrigin = lifeEvents?.BirthCountry;

            return countryOfOrigin ?? "";
        }

        string? GetSportCode(string? sportCode)
        {
            try
            {
                return sportCode?.Split("_")?.LastOrDefault();
            }
            catch
            {
                return null;
            }
        }

        string? GetEligibilityPlanCode(StudentProfile? profile, string adjustedAcademicStatusCode)
        {
            if(adjustedAcademicStatusCode == "Future")
                return "";

            var isEligible = profile?.IsHealthSvcEligible ?? false;
            return isEligible ? "ELIG" : "NOTELIG";
        }

        string? GetEligibilityTermCode(StudentAcademicStatusCode? academicStatusCode, string adjustedAcademicStatusCode)
        {
            if (academicStatusCode == null || adjustedAcademicStatusCode == "Future" || academicStatusCode.AcademicPeriodId == null) 
                return "";
        
            return academicStatusCode?.AcademicPeriodId.Replace("_", "");
        }

        string? GetPrimaryLanguages(IList<StudentFluentLanguages>? languages)
        {
            if (languages.IsNullOrEmpty()) return null;

            var languageStrings = languages?.Where(x => x.Language != null)?.Select(x => x?.Language);
            return string.Join(",", languageStrings);
        }

        string? IsEthnicity(string ethnicity, IEnumerable<Ethnicities>? ethnicities)
        {
            if (ethnicities.IsNullOrEmpty())
                return "N";

            return ethnicities.Any(x => x?.Ethnicity?.ToLower() == ethnicity.ToLower()).ToYN();
        }

        string? IsNonResident(IEnumerable<Citizenship>? citizenships)
        {
            if (citizenships.IsNullOrEmpty()) return "N";

            return citizenships?.Any(x => x?.CitizenshipStatusCode?.ToLower() == "non-resident_alien_united_states_of_america").ToYN() ?? "N";
        }

        string? IsEthnicityReported(IEnumerable<Ethnicities>? ethnicities)
        {
            if (ethnicities.IsNullOrEmpty())
                return "N";

            return ethnicities?.All(x => x?.Ethnicity?.ToLower() == "not_specified_united_states_of_america").ToYN();
        }

        string? GetGenderIdentity(IList<StudentGenderV2>? genders)
        {
            if (genders.IsNullOrEmpty()) return null;

            var identities = genders?.Where(x => x?.GenderIdentity != null).Select(x => x?.GenderIdentity);
            return string.Join(",", identities);
        }

        string GetPronouns(IList<StudentGenderV2> genders)
        {
            if (genders.IsNullOrEmpty()) return null;

            var pronouns = genders?.Where(x => x.Pronoun != null).Select(x => x?.Pronoun);
            return string.Join(",", pronouns);
        }
    }
}

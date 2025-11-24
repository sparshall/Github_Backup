using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using IdentityServer4.Extensions;
using wdstutopncdemog.Models;
using wdstutopncdemog.Services.Builders;
using Citizenship = EA.Mulesoft.Models.Domain.StudentsV2.Citizenship;
using PhoneNumber = EA.Mulesoft.Models.Domain.StudentsV2.PhoneNumber;

namespace wdstutopncdemog.UnitTests.Services.Builders
{
    public class DemographicsRowBuilderTests
    {
        DemographicsRowBuilder _builder = new DemographicsRowBuilder();

        public DemographicsRowBuilderTests() { }

        IList<StudentAddressUsage> AddressUsage(string usageId = "Default_Usage") =>
            new List<StudentAddressUsage>() { new StudentAddressUsage() { UsageId = usageId } };

        IList<StudentProxyRelationshipTypes> RelationshipType(string relationshipTypeId = "Default Relationship Type") =>
            new List<StudentProxyRelationshipTypes>() { new StudentProxyRelationshipTypes() { RelationshipTypeId = relationshipTypeId } };

        public StudentV2 DefaultStudent() =>
            new StudentV2()
            {
                StudentId = new Random().Next().ToString(),
                Name = new StudentNameV2(),
                StudentProfile = new StudentProfile(),
                Biographic = new StudentBiographicV2()
                {
                    LifeEvents = new StudentLifeEventsV2(),
                    Genders = new List<StudentGenderV2>(),
                    FluentLanguages = new List<StudentFluentLanguages>()
                },
                Demographic = new StudentDemographicV2()
                {
                    EthnicCategory = new EthnicityCategory(),
                    Citizenships = new List<Citizenship>(),
                    Ethnicities = new List<Ethnicities>()
                },
                Contact = new StudentContactV2()
                {
                    EmailAddresses = new List<StudentEmailV2>(),
                    PhoneNumbers = new List<PhoneNumber>(),
                    Addresses = new List<StudentAddressV2>()
                },
                StudentFriendsandFamilyData = new List<StudentFriendsandFamilyData>() { }
            };

        void AddStudentProgramOfStudyRecord(StudentV2 student, string programOfStudyId, string status, string academicRecordId = null)
        {
            var programsOfStudy = new List<StudentProgramofStudy>();
            programsOfStudy.Add(new StudentProgramofStudy() { ProgramofStudy_id = programOfStudyId, StudentProgramofStudyRecordStatus = status });

            var records = new List<AcademicRecordsforStudent>();
            records.Add(new AcademicRecordsforStudent() { StudentProgramofStudyRecords = programsOfStudy, StudentRecordId = academicRecordId });

            if (student.FinancialAidRecordforStudentData.IsNullOrEmpty()) student.FinancialAidRecordforStudentData = new List<FinancialAidRecordforStudentData>();
            student.FinancialAidRecordforStudentData.Add(new FinancialAidRecordforStudentData() { AcademicRecordsforStudent = records });
        }

        void AddStudentProgramOfStudyRecord(StudentV2 student, StudentProgramofStudy programOfStudy)
        {
            var records = new List<AcademicRecordsforStudent>();
            records.Add(new AcademicRecordsforStudent() { StudentProgramofStudyRecords = new List<StudentProgramofStudy>() { programOfStudy } });

            if (student.FinancialAidRecordforStudentData.IsNullOrEmpty()) student.FinancialAidRecordforStudentData = new List<FinancialAidRecordforStudentData>();
            student.FinancialAidRecordforStudentData.Add(new FinancialAidRecordforStudentData() { AcademicRecordsforStudent = records });
        }

        [Fact]
        public void AccountNumber_MapsFromStudentId()
        {
            var student = DefaultStudent();
            student.StudentId = "123";


            var row = _builder.Build(student);


            Assert.Equal("123", row.AccountNumber);
        }

        [Fact]
        public void AccountNumber_ThrowsIfNull()
        {
            var student = DefaultStudent();
            student.StudentId = null;


            var exception = Assert.Throws<ArgumentNullException>(() => _builder.Build(student));


            Assert.Contains("Error building StudentDemographicsDatabaseRow, a StudentID is required but was null!", exception.Message);
        }

        [Fact]
        public void AccountNumber_ThrowsIfNonInteger()
        {
            var student = DefaultStudent();
            student.StudentId = "DNU123";


            var exception = Assert.Throws<ArgumentException>(() => _builder.Build(student));


            Assert.Contains("Error building StudentDemographicsDatabaseRow, StudentId must be an integer!", exception.Message);
        }

        [Fact]
        public void ExternalNumber_MapsFromUniversalId()
        {
            var student = DefaultStudent();
            student.UniversalId = "123";


            var row = _builder.Build(student);


            Assert.Equal("123", row.ExternalNumber);
        }

        [Fact]
        public void UsernameInExternalDirectory_MapsFromWUSTLKey()
        {
            var student = DefaultStudent();
            student.WUSTLKey = "123";


            var row = _builder.Build(student);


            Assert.Equal("123", row.UsernameInExternalDirectory);
        }

        [Fact]
        public void Title_MapsFromNamePrefix()
        {
            var student = DefaultStudent();
            student.Name.Prefix = "Dr.";


            var row = _builder.Build(student);


            Assert.Equal("Dr.", row.Title);
        }

        [Fact]
        public void LastName_MapsFromLastName()
        {
            var student = DefaultStudent();
            student.Name.LastName = "Smith";


            var row = _builder.Build(student);


            Assert.Equal("Smith", row.LastName);
        }

        [Fact]
        public void FirstName_MapsFromFirstName()
        {
            var student = DefaultStudent();
            student.Name.FirstName = "John";


            var row = _builder.Build(student);


            Assert.Equal("John", row.FirstName);
        }

        [Fact]
        public void MiddleName_MapsFromFirstLetterOfMiddleName()
        {
            var student = DefaultStudent();
            student.Name.MiddleName = "Jacob";


            var row = _builder.Build(student);


            Assert.Equal("J", row.MiddleName);
        }

        [Fact]
        public void MiddleName_ReturnsEmptyStringIfMiddleNameIsNull()
        {
            var student = DefaultStudent();
            student.Name.MiddleName = null;


            var row = _builder.Build(student);


            Assert.Equal("", row.MiddleName);
        }

        [Fact]
        public void MiddleName_ReturnsEmptyStringIfMiddleNameIsEmpty()
        {
            var student = DefaultStudent();
            student.Name.MiddleName = "";


            var row = _builder.Build(student);


            Assert.Equal("", row.MiddleName);
        }

        [Fact]
        public void Suffix_MapsFromNameSuffix()
        {
            var student = DefaultStudent();
            student.Name.Suffix = "Jr.";


            var row = _builder.Build(student);


            Assert.Equal("Jr.", row.Suffix);
        }

        [Fact]
        public void PreferredFirstName_MapsFromPreferredFirstName()
        {
            var student = DefaultStudent();
            student.Name.PreferredFirstName = "Johnny";


            var row = _builder.Build(student);


            Assert.Equal("Johnny", row.PreferredFirstName);
        }

        [Fact]
        public void PreferredFirstName_IsEmptyStringIfItMatchesFirstName()
        {
            var student = DefaultStudent();
            student.Name.FirstName = "John";
            student.Name.PreferredFirstName = "John";


            var row = _builder.Build(student);


            Assert.Equal("", row.PreferredFirstName);
        }

        [Fact]
        public void DOB_MapsFromBiographicLifeEventBirthDate()
        {
            var student = DefaultStudent();
            student.Biographic.LifeEvents.BirthDate = new DateTime(2000, 6, 22);


            var row = _builder.Build(student);


            Assert.Equal("06/22/2000", row.DOB);
        }

        [Fact]
        public void SexCode_IsMIfGenderTypeIsMale()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderType = "Male" });

            var row = _builder.Build(student);

            Assert.Equal("M", row.SexCode);
        }

        [Fact]
        public void SexCode_IsFIfGenderTypeIsFemale()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderType = "Female" });

            var row = _builder.Build(student);

            Assert.Equal("F", row.SexCode);
        }

        [Fact]
        public void SexCode_IsXIfAnyGenderTypeIsNonBinary()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderType = "Female" });
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderType = "X-Non-Binary" });


            var row = _builder.Build(student);


            Assert.Equal("X", row.SexCode);
        }

        [Fact]
        public void SexCode_IsUIfGenderTypeIsNotDeclared()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderType = "Not_Declared" });


            var row = _builder.Build(student);


            Assert.Equal("U", row.SexCode);
        }

        [Fact]
        public void SexCode_IsUIfGenderTypeIsNull()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderType = null });


            var row = _builder.Build(student);


            Assert.Equal("U", row.SexCode);
        }

        [Fact]
        public void SexCode_IsUIfGenderTypeListIsEmpty()
        {
            var student = DefaultStudent();
            student.Biographic.Genders = new List<StudentGenderV2>();


            var row = _builder.Build(student);


            Assert.Equal("U", row.SexCode);
        }

        [Fact]
        public void SexCode_IsUIfGenderTypeListIsNull()
        {
            var student = DefaultStudent();
            student.Biographic.Genders = null;


            var row = _builder.Build(student);


            Assert.Equal("U", row.SexCode);
        }

        [Fact]
        public void EthnicityCode_Is2135_2IfTrue()
        {
            var student = DefaultStudent();
            student.Demographic.EthnicCategory.EthnicityCat = true;


            var row = _builder.Build(student);


            Assert.Equal("2135-2", row.EthnicityCode);
        }

        [Fact]
        public void EthnicityCode_Is2186_5IfFalse()
        {
            var student = DefaultStudent();
            student.Demographic.EthnicCategory.EthnicityCat = false;


            var row = _builder.Build(student);


            Assert.Equal("2186-5", row.EthnicityCode);
        }

        [Fact]
        public void EthnicityCode_IsUNKIfEthnicityIsNotSpecified()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities { Ethnicity = "Not_Specified_United_States_of_America" });
            student.Demographic.Ethnicities.Add(new Ethnicities { Ethnicity = "Not_Specified_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("UNK", row.EthnicityCode);
        }

        [Fact]
        public void EthnicityCode_IsNotUNKIfAnEthnicityIsSpecified()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities { Ethnicity = "Not_Specified_United_States_of_America" });
            student.Demographic.Ethnicities.Add(new Ethnicities { Ethnicity = "Some Other Ethnicity" });


            var row = _builder.Build(student);


            Assert.NotEqual("2186_5", row.EthnicityCode);
        }

        [Fact]
        public void EthnicityCode_Is2186_5IfNull()
        {
            var student = DefaultStudent();
            student.Demographic.EthnicCategory = null;


            var row = _builder.Build(student);


            Assert.Equal("2186-5", row.EthnicityCode);
        }

        [Fact]
        public void RaceCode_IsAnEmptyString()
        {
            var student = DefaultStudent();


            var row = _builder.Build(student);


            Assert.Equal("", row.RaceCode);
        }

        [Theory]
        [InlineData("Married_United_States_of_America", "M")]
        [InlineData("Single_United_States_of_America", "S")]
        [InlineData("Divorced_United_States_of_America", "D")]
        [InlineData("Domestic_Partner_United_States_of_America", "P")]
        [InlineData("Separated_United_States_of_America", "E")]
        [InlineData("Widowed_United_States_of_America", "W")]
        [InlineData(null, "U")]
        [InlineData("", "U")]
        [InlineData("Vibin_United_States_of_America", "O")]
        public void MaritalStatusCode_ReturnsExpectedCode(string maritalStatus, string mappedCode)
        {
            var student = DefaultStudent();
            student.Demographic.MaritalStatus = maritalStatus;


            var row = _builder.Build(student);


            Assert.Equal(mappedCode, row.MaritalStatusCode);
        }


        [Fact]
        public void Email1_IsPrimaryInstitutionalAddress()
        {
            var student = DefaultStudent();
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "Institutional", PrimaryIndicator = false });
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "PrimaryInstitutional", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryInstitutional", row.Email1);
        }

        [Fact]
        public void Email1_IsPrimaryWorkEmailIfNoPrimaryInstitutionalIsFound()
        {
            var student = DefaultStudent();
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "Work", PrimaryIndicator = false });
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "PrimaryWork", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryWork", row.Email1);
        }

        [Fact]
        public void Email1_IsNullIfNeitherPrimaryInstitutionalNorPrimaryWorkIsFound()
        {
            var student = DefaultStudent();
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "Work", PrimaryIndicator = false });
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "Institutional", PrimaryIndicator = false });


            var row = _builder.Build(student);


            Assert.Null(row.Email1);
        }

        [Fact]
        public void MobilePhone_IsPrimaryHomeMobile()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "PrimaryHomeMobile", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryHomeMobile", row.MobilePhone);
        }

        [Fact]
        public void MobilePhone_IsNonPrimaryHomeMobileIfNoPrimaryIsFound()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("HomeMobile", row.MobilePhone);
        }

        [Fact]
        public void MobilePhone_IsNullIfNoHomeMobileIsFound()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "WorkMobile", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Null(row.MobilePhone);
        }

        [Fact]
        public void LocalAddr_FieldsAreSetCorrectly()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2()
            {
                AddressType = "INSTITUTIONAL",
                AddressLine1 = "Main St",
                AddressLine2 = "Apt 1",
                City = "St. Louis",
                StateProvinceCode = "MO",
                PostalCode = "63101",
                CountryCode = "US"
            });


            var row = _builder.Build(student);


            Assert.Equal("Main St", row.LocalAddr1);
            Assert.Equal("Apt 1", row.LocalAddr2);
            Assert.Equal("St. Louis", row.LocalCity);
            Assert.Equal("MO", row.LocalState);
            Assert.Equal("63101", row.LocalZip);
            Assert.Equal("US", row.LocalCountry);
        }

        [Fact]
        public void LocalAddr_IsSetToInstitutionalAddress()
        {

            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Home Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "INSTITUTIONAL", AddressLine1 = "Institutional Address" });


            var row = _builder.Build(student);


            Assert.Equal("Institutional Address", row.LocalAddr1);
        }

        [Fact]
        public void LocalAddr_IsSetToPrimaryHomeLocalAddressIfNoInstitutionalAddressIsFound()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });


            var row = _builder.Build(student);


            Assert.Equal("Primary Home/Local Address", row.LocalAddr1);
        }

        [Fact]
        public void LocalAddr_IsSetToMostRecentNonPrimaryHomeLocalAddressIfNoPrimaryHomeLocalAddressIsFound()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 10, AddressEffectiveDate = "2023-05-13", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 1, AddressEffectiveDate = "2023-10-13", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Most Recent Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Home Address" });


            var row = _builder.Build(student);


            Assert.Equal("Most Recent Home/Local Address", row.LocalAddr1);
        }

        [Fact]
        public void LocalAddr_IsSetToMostRecentPrimaryHomeLocalAddressWithTheLargestIdIfMultipleAddressesWereAddedOnTheSameDate()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 10, AddressEffectiveDate = "2023-05-13", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Smaller Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 15, AddressEffectiveDate = "2023-05-13", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Largest Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 20, AddressEffectiveDate = "2023-04-13", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Older Home/Local Address", AddressUsage = AddressUsage("Student_Local_Address") });


            var row = _builder.Build(student);


            Assert.Equal("Largest Home/Local Address", row.LocalAddr1);
        }

        [Fact]
        public void LocalAddr_IsNotSetToPrimaryHomeAddressIfNoHomeLocalAddressIsFound()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home Address" });
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Home Address" });


            var row = _builder.Build(student);


            Assert.Null(row.LocalAddr1);
        }

        [Fact]
        public void LocalAddr_IsNullIfNoPrimaryHomeAddressIsFound()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "WORK", AddressLine1 = "Work Address" });
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home Address" });


            var row = _builder.Build(student);


            Assert.Null(row.LocalAddr1);
        }

        [Fact]
        public void LocalPhone_IsPrimaryHomeMobile()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "PrimaryHomeMobile", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryHomeMobile", row.LocalPhone);
        }

        [Fact]
        public void LocalPhone_IsNonPrimaryHomeMobileIfNoPrimaryIsFound()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("HomeMobile", row.LocalPhone);
        }

        [Fact]
        public void LocalPhone_IsNullIfNoHomeMobileIsFound()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "WorkMobile", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Null(row.LocalPhone);
        }

        [Fact]
        public void PermAddr_FieldsAreSetCorrectly()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2()
            {
                PrimaryIndicator = true,
                AddressType = "HOME",
                AddressLine1 = "Main St",
                AddressLine2 = "Apt 1",
                City = "St. Louis",
                StateProvinceCode = "MO",
                PostalCode = "63101",
                CountryCode = "US"
            });


            var row = _builder.Build(student);


            Assert.Equal("Main St", row.PermAddr1);
            Assert.Equal("Apt 1", row.PermAddr2);
            Assert.Equal("St. Louis", row.PermCity);
            Assert.Equal("MO", row.PermState);
            Assert.Equal("63101", row.PermZip);
            Assert.Equal("US", row.PermCountry);
        }

        [Fact]
        public void PermAddr_IsSetToNonLocalAddress()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Local Address", AddressUsage = AddressUsage("Student_Local_Address") });
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Home Address" });


            var row = _builder.Build(student);


            Assert.Equal("Home Address", row.PermAddr1);
        }

        [Fact]
        public void PermAddr_SelectsPrimaryHomeAddress()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home Address" });
            student.Contact.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Home Address" });


            var row = _builder.Build(student);


            Assert.Equal("Primary Home Address", row.PermAddr1);
        }

        [Fact]
        public void PermAddr_DefaultsToMostRecentNonPrimaryHomeAddress()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 2, AddressEffectiveDate = "2023-10-20", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Most Recent Home Address" });
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 1, AddressEffectiveDate = "2023-05-13", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home Address" });


            var row = _builder.Build(student);


            Assert.Equal("Most Recent Home Address", row.PermAddr1);
        }

        [Fact]
        public void PermAddr_DefaultsToMostRecentAddressWithTheLargestIdIfMultipleForTheSameDateArePresent()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 10, AddressEffectiveDate = "2023-10-20", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Smaller Id Address" });
            student.Contact.Addresses.Add(new StudentAddressV2() { Id = 15, AddressEffectiveDate = "2023-10-20", PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Largest Id Address" });


            var row = _builder.Build(student);


            Assert.Equal("Largest Id Address", row.PermAddr1);
        }

        [Fact]
        public void PermAddr_IsNullIfNoNonLocalHomeAddressIsFound()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "WORK", AddressLine1 = "Work Address" });
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Local Address", AddressUsage = AddressUsage("Student_Local_Address") });


            var row = _builder.Build(student);


            Assert.Null(row.PermAddr1);
            Assert.Null(row.PermAddr2);
            Assert.Null(row.PermCity);
            Assert.Null(row.PermState);
            Assert.Null(row.PermZip);
            Assert.Null(row.PermCountry);
        }

        [Fact]
        public void PermAddr_IsNullForLocalAddressEvenIfMultipleUsagesArePresent()
        {
            var student = DefaultStudent();
            student.Contact.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Local Address", AddressUsage = AddressUsage("Student_Local_Address").Concat(AddressUsage("Mailing")).ToList() });


            var row = _builder.Build(student);


            Assert.Null(row.PermAddr1);
            Assert.Null(row.PermAddr2);
            Assert.Null(row.PermCity);
            Assert.Null(row.PermState);
            Assert.Null(row.PermZip);
            Assert.Null(row.PermCountry);
        }

        [Fact]
        public void PermPhone_IsSetToPrimaryHomeLandline()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "PrimaryHomeLandline", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryHomeLandline", row.PermPhone);
        }

        [Fact]
        public void PermPhone_IsSetToNonPrimaryHomeLandlineIfNoPrimaryIsFound()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "PrimaryWorkLandline", PrimaryIndicator = true });


            var row = _builder.Build(student);


            Assert.Equal("HomeLandline", row.PermPhone);
        }

        [Fact]
        public void PermPhone_IsNullIfNoHomeLandlinesAreAvailable()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeLandline", PrimaryIndicator = false });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "WorkLandline", PrimaryIndicator = false });


            var row = _builder.Build(student);


            Assert.Null(row.PermPhone);
        }

        [Fact]
        public void EmerContactName_IsTheFirstStudentProxyEmergencyContactName()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "First Emergency Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "Second Emergency Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("First Emergency Contact", row.EmerContactName);
        }

        [Fact]
        public void EmerContactName_IsNullIfNoEmergencyContactsAreAvailable()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerContactName);
        }

        [Fact]
        public void EmerContactName_IsNullIfNoFriendsAndFamilyDataIsAvailable()
        {
            var lonelyStudent = DefaultStudent();
            lonelyStudent.StudentFriendsandFamilyData = null;


            var row = _builder.Build(lonelyStudent);


            Assert.Null(row.EmerContactName);
        }

        [Fact]
        public void EmerContactRelationship_IsTheFirstStudentProxyEmergencyContactRelationship()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Mother", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Father", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Mother", row.EmerContactRelationship);
        }

        [Fact]
        public void EmerContactRelationship_IsNullIfNoEmergencyContactIsAvailable()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "Mittens", StudentProxyRelationship = "Pet", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerContactRelationship);
        }

        [Fact]
        public void EmerContactRelationship_UsesAlternativeRelationshipTypesIfStudentProxyRelationshipIsNullOrEmpty()
        {
            var relationshipTypes = new List<StudentProxyRelationshipTypes>() { };
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Emergency Contact" });
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Parent" });
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Legal Guardian" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "", StudentProxyRelationshipTypes = relationshipTypes });


            var row = _builder.Build(student);


            Assert.Equal("Parent,Legal Guardian", row.EmerContactRelationship);
        }

        [Fact]
        public void EmerContactRelationship_IsUnknownIfAlternativeRelationshipTypesAreNotAvailable()
        {
            var relationshipTypes = new List<StudentProxyRelationshipTypes>() { };
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Emergency Contact" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "", StudentProxyRelationshipTypes = relationshipTypes });


            var row = _builder.Build(student);


            Assert.Equal("Unknown", row.EmerContactRelationship);
        }

        [Fact]
        public void EmerAddr_FieldsAreSetCorrectly()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2()
            {
                PrimaryIndicator = true,
                AddressType = "HOME",
                AddressLine1 = "Main St",
                AddressLine2 = "Apt 1",
                City = "St. Louis",
                StateProvinceCode = "MO",
                PostalCode = "63101",
                CountryCode = "US"
            });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Main St", row.EmerAddress1);
            Assert.Equal("Apt 1", row.EmerAddress2);
            Assert.Equal("St. Louis", row.EmerCity);
            Assert.Equal("MO", row.EmerState);
            Assert.Equal("63101", row.EmerZip);
            Assert.Equal("US", row.EmerCountry);
        }

        [Fact]
        public void EmerAddr_IsNullIfNoEmergencyContactIsAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Main St" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerAddress1);
            Assert.Null(row.EmerAddress2);
            Assert.Null(row.EmerCity);
            Assert.Null(row.EmerState);
            Assert.Null(row.EmerZip);
            Assert.Null(row.EmerCountry);
        }

        [Fact]
        public void EmerAddr_IsSetToPrimaryAddress()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home Address" });
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Home Address" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Primary Home Address", row.EmerAddress1);
        }

        [Fact]
        public void EmerAddr_IsSetToMostRecentPrimaryAddressIfMultipleAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressEffectiveDate = "2022-03-13", PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Address" });
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressEffectiveDate = "2022-12-30", PrimaryIndicator = true, AddressType = "WORK", AddressLine1 = "Most Recent Primary Address" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Most Recent Primary Address", row.EmerAddress1);
        }

        [Fact]
        public void EmerAddr_IsNullIfNoPrimaryAddressIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressType = "WORK", AddressLine1 = "Work Address" });
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Home Address" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerAddress1);
            Assert.Null(row.EmerAddress2);
            Assert.Null(row.EmerCity);
            Assert.Null(row.EmerState);
            Assert.Null(row.EmerZip);
            Assert.Null(row.EmerCountry);
        }

        [Fact]
        public void EmerPhone_IsSetToPrimaryLandline()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "PrimaryWorkLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryWorkLandline", row.EmerPhone);
        }

        [Fact]
        public void EmerPhone_IsNullIfNoLandlinesAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerPhone);
        }

        [Fact]
        public void EmerPhone_IsNullIfNoEmergencyContactIsAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "WorkLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerPhone);
        }

        [Fact]
        public void EmerPhone_IsSetToFirstPrimaryLandlineIfMultipleLandlinesAreFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "FirstPrimaryLandline", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "SecondPrimaryLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstPrimaryLandline", row.EmerPhone);
        }

        [Fact]
        public void EmerPhone_IsSetToFirstNonPrimaryLandlineIfNoPrimaryIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "FirstNonPrimaryLandline", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "SecondNonPrimaryLandline", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstNonPrimaryLandline", row.EmerPhone);
        }

        [Fact]
        public void EmerMobilePhone_IsSetToPrimaryMobile()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryWorkMobile", row.EmerMobilePhone);
        }

        [Fact]
        public void EmerMobilePhone_IsNullIfNoMobilesAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "WorkLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerMobilePhone);
        }

        [Fact]
        public void EmerMobilePhone_IsNullIfNoEmergencyContactIsAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "WorkMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerMobilePhone);
        }

        [Fact]
        public void EmerMobilePhone_IsSetToFirstPrimaryMobileIfMultipleMobilesAreFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "FirstPrimaryMobile", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "SecondPrimaryMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstPrimaryMobile", row.EmerMobilePhone);
        }

        [Fact]
        public void EmerMobilePhone_IsSetToFirstNonPrimaryMobileIfNoPrimaryIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "FirstNonPrimaryMobile", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "SecondNonPrimaryMobile", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstNonPrimaryMobile", row.EmerMobilePhone);
        }

        [Fact]
        public void EmerEmail_IsSetToFirstPrimaryEmail()
        {
            var emergencyContactDetails = new StudentContactV2() { EmailAddresses = new List<StudentEmailV2>() };
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "FirstPrimaryEmail", PrimaryIndicator = true });
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "SecondPrimaryEmail", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstPrimaryEmail", row.EmerEmail);
        }

        [Fact]
        public void EmerEmail_IsNullIfNoEmergencyContactEmailsAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { EmailAddresses = new List<StudentEmailV2>() };
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "WorkEmail", PrimaryIndicator = false });
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "InstitutionalEmail", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Guardian") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerEmail);
        }

        [Fact]
        public void EmerEmail_IsFirstNonPrimaryEmailIfNoPrimaryIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { EmailAddresses = new List<StudentEmailV2>() };
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "FirstEmail", PrimaryIndicator = false });
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "SecondEmail", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstEmail", row.EmerEmail);
        }

        [Fact]
        public void StudentFlag_IsSetTo1IfPersonTypeIsStudent()
        {
            var student = DefaultStudent();
            student.PersonType = "Student";


            var row = _builder.Build(student);


            Assert.Equal("1", row.StudentFlag);
        }

        [Fact]
        public void StudentFlag_IsSetTo0IfPersonTypeIsNotStudent()
        {
            var student = DefaultStudent();
            student.PersonType = "Teacher";


            var row = _builder.Build(student);


            Assert.Equal("0", row.StudentFlag);
        }

        [Fact]
        public void StudentFlag_IsSetTo0IfPersonTypeIsNullOrEmpty()
        {
            var student = DefaultStudent();
            student.PersonType = "";


            var row = _builder.Build(student);


            Assert.Equal("0", row.StudentFlag);
        }

        [Fact]
        public void EmployeeFlag_IsSetTo1IfIsEmployeeIsTrue()
        {
            var student = DefaultStudent();
            student.StudentProfile.IsEmployee = true;


            var row = _builder.Build(student);


            Assert.Equal("1", row.EmployeeFlag);
        }

        [Fact]
        public void EmployeeFlag_IsSetTo0IfIsEmployeeIsFalse()
        {
            var student = DefaultStudent();
            student.StudentProfile.IsEmployee = false;


            var row = _builder.Build(student);


            Assert.Equal("0", row.EmployeeFlag);
        }

        [Fact]
        public void EmployeeFlag_IsSetTo0IfIsEmployeeIsNullOrEmpty()
        {
            var student = DefaultStudent();
            student.StudentProfile = null;


            var row = _builder.Build(student);


            Assert.Equal("0", row.EmployeeFlag);
        }

        [Fact]
        public void FirstAttendanceDate_IsSetFromRecord()
        {
            var studentFirstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = new DateTime(2023, 5, 13) };

            var student = DefaultStudent();


            var row = _builder.Build(student, firstAttendanceRecord: studentFirstAttendanceDate);


            Assert.Equal("05/13/2023", row.FirstAttendanceDate);
        }

        [Fact]
        public void FirstAttendanceDate_IsSetToFutureTermStartDateIfOutdated()
        {
            var academicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };

            var studentFirstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = new DateTime(2023, 5, 13) };
            var futureTermStartDate = new DateTimeOffset(new DateTime(2100, 10, 20));
            var student = DefaultStudent();


            var row = _builder.Build(student, firstAttendanceRecord: studentFirstAttendanceDate, futureTermStartDate: futureTermStartDate, isOutdated: true, academicStatusCode: academicStatusCode);


            Assert.Equal("10/20/2100", row.FirstAttendanceDate);
        }

        [Fact]
        public void FirstAttendanceDate_IsNotOverwrittenIfOutdatedAndFirstAttendanceDateIsInTheFuture()
        {
            var academicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };

            var studentFirstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = new DateTime(2023, 5, 13) };
            var futureTermStartDate = new DateTimeOffset(new DateTime(2100, 10, 20));
            var student = DefaultStudent();


            var row = _builder.Build(student, firstAttendanceRecord: studentFirstAttendanceDate, futureTermStartDate: futureTermStartDate, isOutdated: true, academicStatusCode: academicStatusCode);


            Assert.Equal("10/20/2100", row.FirstAttendanceDate);
        }


        [Fact]
        public void FirstAttendanceDate_IsSetFromRecordIfOutdatedAndFutureTermStartDateIsNull()
        {
            var academicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };

            var studentFirstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = new DateTime(2023, 5, 13) };
            var student = DefaultStudent();


            var row = _builder.Build(student, firstAttendanceRecord: studentFirstAttendanceDate, futureTermStartDate: null, isOutdated: true, academicStatusCode: academicStatusCode);


            Assert.Equal("05/13/2023", row.FirstAttendanceDate);
        }

        [Fact]
        public void FirstAttendanceDate_IsSetFromRecordIfAcademicStatusCodeIsNotFuture()
        {
            var academicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Active" };

            var studentFirstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = new DateTime(2023, 5, 13) };
            var futureTermStartDate = new DateTimeOffset(new DateTime(2100, 10, 20));
            var student = DefaultStudent();


            var row = _builder.Build(student, firstAttendanceRecord: studentFirstAttendanceDate, futureTermStartDate: futureTermStartDate, isOutdated: true, academicStatusCode: academicStatusCode);


            Assert.Equal("05/13/2023", row.FirstAttendanceDate);
        }

        [Theory]
        [InlineData("Summer 2023", "SU2023")]
        [InlineData("Spring 2023", "SP2023")]
        [InlineData("Online Law Winter Quarter 2023", "OLWI2023")]
        [InlineData("Online Law Summer Quarter 2023", "OLSU2023")]
        [InlineData("Online Law Spring Quarter 2023", "OLSP2023")]
        [InlineData("Online Law Fall Quarter 2023", "OLFL2023")]
        [InlineData("Medicine Year 2023", "MEYR2023")]
        [InlineData("Legacy Medicine Year 2023", "LMYR2023")]
        [InlineData("Fall 2023", "FL2023")]
        public void LastEnrollmentTermCode_MapsCodesCorrectly(string mulesoftCode, string mappedCode)
        {
            var student = DefaultStudent();
            student.StudentProfile.LastAcademicPeriod = mulesoftCode;


            var row = _builder.Build(student);


            Assert.Equal(mappedCode, row.LastEnrollmentTermCode);
        }

        [Fact]
        public void AcademicStatusCode_IsSetFromStudentAcademicStatusCode()
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Some Code" };

            var student = DefaultStudent();


            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode);


            Assert.Equal("Some Code", row.AcademicStatusCode);
        }

        [Fact]
        public void AcademicStatusCode_IsSetToActiveIfStudentIsNotOutdatedAndFirstAttendanceDateIsInThePast() 
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };
            var firstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = DateTime.Now.AddDays(-10) };

            var student = DefaultStudent();


            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode, firstAttendanceRecord: firstAttendanceDate, isOutdated: false);


            Assert.Equal("Active", row.AcademicStatusCode);
        }

        [Fact]
        public void AcademicStatusCode_IsNotSetToActiveIfNotOutdatedAndFirstAttendanceDateIsInTheFuture()
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };
            var firstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = DateTime.Now.AddDays(10) };

            var student = DefaultStudent();


            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode, firstAttendanceRecord: firstAttendanceDate, isOutdated: false);


            Assert.Equal("Future", row.AcademicStatusCode);
        }

        [Fact]
        public void AcademicStatusCode_IsSetToFutureIfOutdatedAndAcademicStatusCodeIsFuture()
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };
            var firstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = DateTime.Now.AddDays(10) };

            var student = DefaultStudent();


            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode, isOutdated: true);


            Assert.Equal("Future", row.AcademicStatusCode);
        }


        [Fact]
        public void AcademicLevel_IsStudentClassStanding()
        {
            var student = DefaultStudent();
            student.StudentProfile.ClassStanding = "Graduate";


            var row = _builder.Build(student);


            Assert.Equal("Graduate", row.AcademicLevel);
        }

        [Fact]
        public void AcademicLevel_IsPrimaryAcademicLevelIfClassStandingIsNull()
        {
            var student = DefaultStudent();
            student.StudentProfile.ClassStanding = null;
            student.StudentProfile.PrimaryAcademicLevel = "Undergraduate";


            var row = _builder.Build(student);


            Assert.Equal("Undergraduate", row.AcademicLevel);
        }

        [Fact]
        public void CreditHours_IsSetFromStudentCreditHour()
        {
            var creditHour = new StudentCreditHour() { CreditHours = 11.5m };

            var student = DefaultStudent();


            var row = _builder.Build(student, creditHour: creditHour);


            Assert.Equal("11.50", row.CreditHours);
        }

        [Fact]
        public void CreditHours_IsZeroIfStudentCreditHourIsNull()
        {
            var student = DefaultStudent();


            var row = _builder.Build(student, creditHour: null);


            Assert.Equal("0.00", row.CreditHours);
        }

        [Fact]
        public void CampusCode_IsPrimaryCampus()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryCampus = "Main Campus";


            var row = _builder.Build(student);


            Assert.Equal("Main Campus", row.CampusCode);
        }

        [Fact]
        public void RemoteLearningOnly_Is1IfIsRemoteLearner()
        {
            var student = DefaultStudent();
            student.StudentProfile.IsRemoteLearner = true;


            var row = _builder.Build(student);


            Assert.Equal("1", row.RemoteLearningOnly);
        }

        [Fact]
        public void RemoteLearningOnly_Is0IfIsNotRemoteLearner()
        {
            var student = DefaultStudent();
            student.StudentProfile.IsRemoteLearner = false;


            var row = _builder.Build(student);


            Assert.Equal("0", row.RemoteLearningOnly);
        }

        [Fact]
        public void RemoteLearningOnly_Is0IfIsRemoteLearnerIsNullOrEmpty()
        {
            var student = DefaultStudent();
            student.StudentProfile = null;


            var row = _builder.Build(student);


            Assert.Equal("0", row.RemoteLearningOnly);
        }

        [Fact]
        public void SchoolCode_IsSetToPrimaryAcademicUnitId()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryAcademicUnit_id = "12345";


            var row = _builder.Build(student);


            Assert.Equal("12345", row.SchoolCode);
        }

        [Fact]
        public void Program_IsSetToPrimaryAcademicLevelIdAndPrimaryCoordinatingAU()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryAcademicLevel_id = "U";
            student.StudentProfile.PrimaryCoordinatingAU = "College of Art";


            var row = _builder.Build(student);


            Assert.Equal("(U) College of Art", row.Program);
        }

        [Fact]
        public void Program_IsTruncatedTo40Characters()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryAcademicLevel_id = "G";
            student.StudentProfile.PrimaryCoordinatingAU = "College of Super Needlessly Long Names";


            var row = _builder.Build(student);


            Assert.Equal("(G) College of Super Needlessly Long Nam", row.Program);
        }

        [Fact]
        public void Major1Code_IsPrimaryProgramOfStudyIdWithoutThePrefix()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = "POS_UC0001";


            var row = _builder.Build(student);


            Assert.Equal("UC0001", row.Major1Code);
        }

        [Fact]
        public void Major1Description_IsPrimaryProgramOfStudy()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudy = "Underwater Basket Weaving";


            var row = _builder.Build(student);


            Assert.Equal("Underwater Basket Weaving", row.Major1Description);
        }

        [Fact]
        public void Major2_IsTheFirstNonPrimaryProgramOfStudy()
        {
            var expectedDescription = "Expected Description";
            var programOfStudyStatus = "IN_PROGRESS";
            var primaryProgramOfStudyId = "POS_Primary";

            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = primaryProgramOfStudyId;
            var primaryProgramOfStudy = new StudentProgramofStudy() { ProgramofStudy_id = primaryProgramOfStudyId, ProgramofStudyType_id = "PROGRAM", StudentProgramofStudyRecordStatus_id = programOfStudyStatus };
            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudy);

            var secondaryProgramOfStudy = new StudentProgramofStudy() { ProgramofStudy = expectedDescription, ProgramofStudy_id = "POS_Secondary", ProgramofStudyType_id = "PROGRAM", StudentProgramofStudyRecordStatus_id = programOfStudyStatus };
            AddStudentProgramOfStudyRecord(student, secondaryProgramOfStudy);


            var row = _builder.Build(student);


            Assert.Equal("Secondary", row.Major2Code);
            Assert.Equal(expectedDescription, row.Major2Description);
        }

        [Fact]
        public void Major2_IsNullIfTheProgramOfStudyTypeIsNotProgram()
        {
            var programOfStudyStatus = "IN_PROGRESS";
            var primaryProgramOfStudyId = "POS_Primary";

            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = primaryProgramOfStudyId;
            var primaryProgramOfStudy = new StudentProgramofStudy() { ProgramofStudy_id = primaryProgramOfStudyId, ProgramofStudyType_id = "PROGRAM", StudentProgramofStudyRecordStatus_id = programOfStudyStatus };
            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudy);

            var secondaryProgramOfStudy = new StudentProgramofStudy() { ProgramofStudy_id = "POS_Secondary", ProgramofStudyType_id = "Any Other Value", StudentProgramofStudyRecordStatus_id = programOfStudyStatus };
            AddStudentProgramOfStudyRecord(student, secondaryProgramOfStudy);


            var row = _builder.Build(student);


            Assert.Null(row.Major2Code);
            Assert.Null(row.Major2Description);
        }

        [Fact]
        public void Major2_IsNullIfOnlyPrimaryProgramOfStudyIsPresent()
        {
            var programOfStudyStatus = "IN_PROGRESS";
            var primaryProgramOfStudyId = "POS_Primary";

            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = primaryProgramOfStudyId;

            var primaryProgramOfStudy = new StudentProgramofStudy() { ProgramofStudy_id = primaryProgramOfStudyId, ProgramofStudyType_id = "PROGRAM", StudentProgramofStudyRecordStatus_id = programOfStudyStatus };
            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudy);


            var row = _builder.Build(student);


            Assert.Null(row.Major2Code);
            Assert.Null(row.Major2Description);
        }

        [Fact]
        public void Major2_IsNullIfStatusIdsDoNotMatch()
        {
            var expectedDescription = "Expected Description";
            var primaryProgramOfStudyId = "POS_Primary";

            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = primaryProgramOfStudyId;
            var primaryProgramOfStudy = new StudentProgramofStudy() { StudentProgramofStudyRecordStatus_id = "IN_PROGRESS", ProgramofStudy_id = primaryProgramOfStudyId, ProgramofStudyType_id = "PROGRAM" };
            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudy);

            var secondaryProgramOfStudy = new StudentProgramofStudy() { StudentProgramofStudyRecordStatus_id = "WITHDRAWN", ProgramofStudy = expectedDescription, ProgramofStudy_id = "POS_Secondary", ProgramofStudyType_id = "PROGRAM" };
            AddStudentProgramOfStudyRecord(student, secondaryProgramOfStudy);


            var row = _builder.Build(student);


            Assert.Null(row.Major2Code);
            Assert.Null(row.Major2Description);
        }

        [Fact]
        public void GraduationClassYear_IsAnEmptyString()
        {
            var student = DefaultStudent();


            var row = _builder.Build(student);


            Assert.Equal("", row.GraduationClassYear);
        }

        [Fact]
        public void GraduationDate_IsConferralDate()
        {
            var student = DefaultStudent();
            student.StudentProfile.ConferralDate = new DateTimeOffset(2023, 5, 13, 0, 0, 0, TimeSpan.Zero);


            var row = _builder.Build(student);


            Assert.Equal("05/13/2023", row.GraduationDate);
        }

        [Fact]
        public void GraduationDate_IsNotPopulatedIfConferralDateIsInTheFuture()
        {
            var student = DefaultStudent();
            student.StudentProfile.ConferralDate = new DateTimeOffset(2500, 10, 13, 0, 0, 0, TimeSpan.Zero);


            var row = _builder.Build(student);


            Assert.Null(row.GraduationDate);
        }

        [Fact]
        public void OnCampusResidentFlag_IsSetFromStudentHousingRecord()
        {
            var housing = new StudentHousing() { OnCampusResidentFlag = 1 };


            var row = _builder.Build(DefaultStudent(), housing);


            Assert.Equal("1", row.OnCampusResidentFlag);
        }

        [Fact]
        public void InternationalFlag_Is1IfNonResidentAlien()
        {
            var student = DefaultStudent();
            student.Demographic.Citizenships.Add(new Citizenship() { CitizenshipStatusCode = "Non-resident_Alien_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("1", row.InternationalFlag);
        }

        [Fact]
        public void InternationalFlag_Is1IfNonCitizenResident()
        {
            var student = DefaultStudent();
            student.Demographic.Citizenships.Add(new Citizenship() { CitizenshipStatusCode = "Non-Citizen_Resident_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("1", row.InternationalFlag);
        }

        [Fact]
        public void InternationalFlag_Is0IfAnyOtherCitizenshipStatus()
        {
            var student = DefaultStudent();
            student.Demographic.Citizenships.Add(new Citizenship() { CitizenshipStatusCode = "Naturalized_Citizen_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("0", row.InternationalFlag);
        }

        [Fact]
        public void InternationalFlag_Is0IfBothResidentAndNonResidentStatusesArePresent()
        {
            var student = DefaultStudent();
            student.Demographic.Citizenships.Add(new Citizenship() { CitizenshipStatusCode = "Non-resident_Alien_United_States_of_America" });
            student.Demographic.Citizenships.Add(new Citizenship() { CitizenshipStatusCode = "Resident_Alien_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("0", row.InternationalFlag);
        }

        [Fact]
        public void InternationalFlag_Is0IfNoCitizenshipStatusesArePresent()
        {
            var student = DefaultStudent();


            var row = _builder.Build(student);


            Assert.Equal("0", row.InternationalFlag);
        }

        [Fact]
        public void CountryOfOrigin_IsBirthCountryCodeFromLifeEvents()
        {
            var student = DefaultStudent();
            student.Biographic.LifeEvents.BirthCountryCode = "US";


            var row = _builder.Build(student);


            Assert.Equal("US", row.CountryOfOrigin);
        }

        [Fact]
        public void CountryOfOrigin_IsBirthCountryIfBirthCountryCodeIsNull()
        {
            var student = DefaultStudent();
            student.Biographic.LifeEvents.BirthCountryCode = null;
            student.Biographic.LifeEvents.BirthCountry = "USA";


            var row = _builder.Build(student);


            Assert.Equal("USA", row.CountryOfOrigin);
        }

        [Fact]
        public void CountryOfOrigin_IsEmptyStringIfBirthCountryAndBirthCountryCodeAreNull()
        {
            var student = DefaultStudent();
            student.Biographic.LifeEvents.BirthCountryCode = null;
            student.Biographic.LifeEvents.BirthCountry = null;


            var row = _builder.Build(student);


            Assert.Equal("", row.CountryOfOrigin);
        }

        [Fact]
        public void VisaType_IsEmptyString()
        {
            var student = DefaultStudent();


            var row = _builder.Build(student);


            Assert.Equal("", row.VisaType);
        }

        [Fact]
        public void IsAthlete_IsSetToIsAthleteFromTheAthleticsRecord()
        {
            var athleticsRecord = new StudentAthleticsRecord() { IsAthlete = true };


            var row = _builder.Build(DefaultStudent(), athleticsRecord: athleticsRecord);


            Assert.Equal("1", row.IsAthlete);
        }

        [Fact]
        public void SportCode_IsFinalSplitOfAthleticsRecordSportsCode1()
        {
            var athleticsRecord = new StudentAthleticsRecord() { SportsCode1 = "Mens_Indoor_Track_MTI" };


            var row = _builder.Build(DefaultStudent(), athleticsRecord: athleticsRecord);


            Assert.Equal("MTI", row.SportCode);
        }

        [Fact]
        public void SportCode2_IsFinalSplitOfAthleticsRecordSportsCode2()
        {
            var athleticsRecord = new StudentAthleticsRecord() { SportsCode2 = "Mens_Indoor_Track_MTI" };


            var row = _builder.Build(DefaultStudent(), athleticsRecord: athleticsRecord);


            Assert.Equal("MTI", row.SportCode2);
        }

        [Fact]
        public void SportCode3_IsFinalSplitOfAthleticsRecordSportsCode3()
        {
            var athleticsRecord = new StudentAthleticsRecord() { SportsCode3 = "Mens_Indoor_Track_MTI" };


            var row = _builder.Build(DefaultStudent(), athleticsRecord: athleticsRecord);


            Assert.Equal("MTI", row.SportCode3);
        }

        [Fact]
        public void WithdrawalDate_IsStudentWithdrawalDate()
        {
            var student = DefaultStudent();
            student.StudentProfile.StudentWithdrawalDate = new DateTimeOffset(2023, 5, 13, 0, 0, 0, TimeSpan.Zero);


            var row = _builder.Build(student);


            Assert.Equal("05/13/2023", row.WithdrawalDate);
        }

        [Fact]
        public void WithdrawalDate_IsNullIfStudentWithdrawalDateIsUnavailable()
        {
            var student = DefaultStudent();
            student.StudentProfile.StudentWithdrawalDate = null;


            var row = _builder.Build(student);


            Assert.Empty(row.WithdrawalDate);
        }

        [Fact]
        public void EligibilityPlanCode_IsELIGIfIsHealthSvcEligible()
        {
            var student = DefaultStudent();
            student.StudentProfile.IsHealthSvcEligible = true;


            var row = _builder.Build(student);


            Assert.Equal("ELIG", row.EligibilityPlanCode);
        }

        [Fact]
        public void EligibilityPlanCode_IsNOTELIGIfIsHealthSvcEligibleIsFalse()
        {
            var student = DefaultStudent();
            student.StudentProfile.IsHealthSvcEligible = false;


            var row = _builder.Build(student);


            Assert.Equal("NOTELIG", row.EligibilityPlanCode);
        }

        [Fact]
        public void EligiblityPlanCode_IsBlankIfAcademicStatusCodeIsFuture()
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future", AcademicPeriodId = "Fall_2023" };
            var firstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = DateTime.Now.AddDays(-10) };

            var student = DefaultStudent();
            student.StudentProfile.IsHealthSvcEligible = false;


            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode, firstAttendanceRecord: firstAttendanceDate, isOutdated: true);


            Assert.Equal("Future", row.AcademicStatusCode);
            Assert.Equal("", row.EligibilityPlanCode);
        }

        [Fact]
        public void EligiblityPlanCode_IsPopulatedIfFutureAcademicStatusCodeIsAdjustedToActive()
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future", AcademicPeriodId = "Fall_2023" };
            var firstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = DateTime.Now.AddDays(-10) };

            var student = DefaultStudent();
            student.StudentProfile.IsHealthSvcEligible = true;


            //The Future status code will be adjusted to active, so the term code should be set
            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode, firstAttendanceRecord: firstAttendanceDate, isOutdated: false);


            Assert.Equal("Active", row.AcademicStatusCode);
            Assert.Equal("ELIG", row.EligibilityPlanCode);
        }
        [Fact]
        public void EligibilityTermCode_IsEmptyStringIfAcademicStatusCodeIsFuture()
        {
            var academicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future" };


            var row = _builder.Build(DefaultStudent(), academicStatusCode: academicStatusCode);


            Assert.Equal("", row.EligibilityTermCode);
        }


        [Fact]
        public void EligibilityTermCode_IsSetIfFutureCodeIsAdjustedToActive()
        {
            var studentAcademicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Future", AcademicPeriodId = "Fall_2023" };
            var firstAttendanceDate = new StudentFirstAttendenceRecord() { FirstAttendanceDate = DateTime.Now.AddDays(-10) };

            var student = DefaultStudent();


            //The Future status code will be adjusted to active, so the term code should be set
            var row = _builder.Build(student, academicStatusCode: studentAcademicStatusCode, firstAttendanceRecord: firstAttendanceDate, isOutdated: false);


            Assert.Equal("Active", row.AcademicStatusCode);
            Assert.Equal("Fall2023", row.EligibilityTermCode);
        }

        [Fact]
        public void EligibilityTermCode_IsAcademicPeriodIdWithoutUnderscoresIfAcademicStatusCodeIsNotFuture()
        {
            var academicStatusCode = new StudentAcademicStatusCode() { AcademicStatusCode = "Active", AcademicPeriodId = "Fall_2023" };

            var student = DefaultStudent();


            var row = _builder.Build(student, academicStatusCode: academicStatusCode);


            Assert.Equal("Fall2023", row.EligibilityTermCode);
        }

        [Fact]
        public void StudentStatus_IsSetToLoadStatus()
        {
            var student = DefaultStudent();
            student.StudentProfile.LoadStatus = "Some Value";


            var row = _builder.Build(student);


            Assert.Equal("Some Value", row.StudentStatus);
        }

        [Fact]
        public void PrimaryProgramOfStudyStatus_ReturnsRecordStatusForPrimaryProgramOfStudyId()
        {
            var primaryProgramOfStudyId = "UC0001";
            var primaryAcademicRecordId = "Primary Record";

            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = primaryProgramOfStudyId;

            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudyId, "Complete");


            var row = _builder.Build(student);


            Assert.Equal("Complete", row.PrimaryProgramOfStudyStatus);
        }

        [Fact]
        public void PrimaryProgramOfStudyStatus_PrefersPrimaryAcademicRecordIfMultipleIdenticalProgramsExist()
        {
            var primaryProgramOfStudyId = "UC0001";
            var primaryAcademicRecordId = "Primary Record";

            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = primaryProgramOfStudyId;
            student.StudentProfile.PrimaryAcademicRecordId = primaryAcademicRecordId;

            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudyId, "InProgress", "Non Primary Academic Record");
            AddStudentProgramOfStudyRecord(student, primaryProgramOfStudyId, "Complete", primaryAcademicRecordId);


            var row = _builder.Build(student);


            Assert.Equal("Complete", row.PrimaryProgramOfStudyStatus);
        }

        [Fact]
        public void PrimaryProgramOfStudyStatus_ReturnsNullIfNoProgramsOfStudyMatchThePrimaryProgramOfStudyId()
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudyId = "UC0001";

            AddStudentProgramOfStudyRecord(student, "UC0002", status: "Complete");


            var row = _builder.Build(student);


            Assert.Null(row.PrimaryProgramOfStudyStatus);
        }

        [Fact]
        public void PrimaryLanguage_IsBiographicFluentLanguage()
        {
            var student = DefaultStudent();
            student.Biographic.FluentLanguages.Add(new StudentFluentLanguages() { Language = "English" });


            var row = _builder.Build(student);


            Assert.Equal("English", row.PrimaryLanguage);
        }

        [Fact]
        public void PrimaryLanguage_IsConcatenatedIfMultipleValuesExist()
        {
            var student = DefaultStudent();
            student.Biographic.FluentLanguages.Add(new StudentFluentLanguages() { Language = "English" });
            student.Biographic.FluentLanguages.Add(new StudentFluentLanguages() { Language = "Spanish" });


            var row = _builder.Build(student);


            Assert.Equal("English,Spanish", row.PrimaryLanguage);
        }

        [Fact]
        public void PrimaryLanguage_IsNullIfNoFluentLanguagesAreAvailable()
        {
            var student = DefaultStudent();
            student.Biographic.FluentLanguages = new List<StudentFluentLanguages>();


            var row = _builder.Build(student);


            Assert.Null(row.PrimaryLanguage);
        }

        [Fact]
        public void EthnicityHispanic_IsYIfAHispanicEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Hispanic_or_Latino_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityHispanic);
        }

        //This pattern repeats

        [Fact]
        public void EthnicityNativeAmerican_IsYIfANativeAmericanEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "American_Indian_or_Alaska_Native_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityNativeAmerican);
        }

        [Fact]
        public void EthnicityAsian_IsYIfAnAsianEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Asian_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityAsian);
        }

        [Fact]
        public void EthnicityBlack_IsYIfABlackEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Black_or_African_American_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityBlack);
        }

        [Fact]
        public void EthnicityPacificIslander_IsYIfAPacificIslanderEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Native_Hawaiian_or_Other_Pacific_Islander_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityPacificIslander);
        }

        [Fact]
        public void White_IsYIfAWhiteEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "White_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityWhite);
        }

        [Fact]
        public void EthnicityFlags_AreNIfOtherEthnicityIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Some_Other_Ethnicity" });


            var row = _builder.Build(student);


            Assert.Equal("N", row.EthnicityHispanic);
            Assert.Equal("N", row.EthnicityNativeAmerican);
            Assert.Equal("N", row.EthnicityAsian);
            Assert.Equal("N", row.EthnicityBlack);
            Assert.Equal("N", row.EthnicityPacificIslander);
            Assert.Equal("N", row.EthnicityWhite);
            Assert.Equal("N", row.EthnicityNotReported);
            Assert.Equal("N", row.EthnicityNonResident);
        }

        [Fact]
        public void EthnicityNonResident_IsYIfNonResidentAlienIsPresent()
        {
            var student = DefaultStudent();
            student.Demographic.Citizenships.Add(new Citizenship() { CitizenshipStatusCode = "Non-resident_Alien_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityNonResident);
        }

        [Fact]
        public void EthnicityNotReported_IsYIfEthnicityIsNotSpecified()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Not_Specified_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("Y", row.EthnicityNotReported);
        }

        [Fact]
        public void EthnicityNotReported_IsNIfEthnicityIsSpecified()
        {
            var student = DefaultStudent();
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "Not_Specified_United_States_of_America" });
            student.Demographic.Ethnicities.Add(new Ethnicities() { Ethnicity = "White_United_States_of_America" });


            var row = _builder.Build(student);


            Assert.Equal("N", row.EthnicityNotReported);
        }

        [Fact]
        public void EmerContact2Name_IsTheSecondStudentProxyEmergencyContactName()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "First Emergency Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "Second Emergency Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Second Emergency Contact", row.EmerContact2Name);
        }

        [Fact]
        public void EmerContact2Name_SkipsFirstRecord_And_IsNullIfNoEmergencyContactIsAvailable()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "First Emergency Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerContact2Name);
        }

        [Fact]
        public void EmerContact2Name_IsNullIfNoFriendsAndFamilyDataIsAvailable()
        {
            var lonelyStudent = DefaultStudent();
            lonelyStudent.StudentFriendsandFamilyData = null;


            var row = _builder.Build(lonelyStudent);


            Assert.Null(row.EmerContact2Name);
        }

        [Fact]
        public void EmerContact2Relationship_IsTheSecondStudentProxyEmergencyContactRelationship()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Mother", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Father", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Father", row.EmerContact2Relationship);
        }

        [Fact]
        public void EmerContact2Relationship_SkipsFirstRecord_And_IsNullIfNoEmergencyContactIsAvailable()
        {
            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Mother", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxy = "Mittens", StudentProxyRelationship = "Pet", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.EmerContact2Relationship);
        }

        [Fact]
        public void EmerContact2Relationship_SkipsFirstRecord_And_UsesAlternativeRelationshipTypesIfStudentProxyRelationshipIsNullOrEmpty()
        {
            var relationshipTypes = new List<StudentProxyRelationshipTypes>() { };
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Emergency Contact" });
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Parent" });
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Legal Guardian" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "", StudentProxyRelationshipTypes = relationshipTypes });


            var row = _builder.Build(student);


            Assert.Equal("Parent,Legal Guardian", row.EmerContact2Relationship);
        }

        [Fact]
        public void EmerContact2Relationship_SkipsFirstRecord_And_IsUnknownIfAlternativeRelationshipTypesAreNotAvailable()
        {
            var relationshipTypes = new List<StudentProxyRelationshipTypes>() { };
            relationshipTypes.Add(new StudentProxyRelationshipTypes() { RelationshipTypeId = "Emergency Contact" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "", StudentProxyRelationshipTypes = relationshipTypes });


            var row = _builder.Build(student);


            Assert.Equal("Unknown", row.EmerContact2Relationship);
        }

        [Fact]
        public void Emer2Addr_SkipsFirstRecord_And_FieldsAreSetCorrectly()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2()
            {
                PrimaryIndicator = true,
                AddressType = "HOME",
                AddressLine1 = "Main St",
                AddressLine2 = "Apt 1",
                City = "St. Louis",
                StateProvinceCode = "MO",
                PostalCode = "63101",
                CountryCode = "US"
            });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Main St", row.Emer2Address1);
            Assert.Equal("Apt 1", row.Emer2Address2);
            Assert.Equal("St. Louis", row.Emer2City);
            Assert.Equal("MO", row.Emer2State);
            Assert.Equal("63101", row.Emer2Zip);
            Assert.Equal("US", row.Emer2Country);
        }

        [Fact]
        public void Emer2Addr_SkipsFirstRecord_And_IsNullIfNoEmergencyContactIsAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Main St" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2Address1);
            Assert.Null(row.Emer2Address2);
            Assert.Null(row.Emer2City);
            Assert.Null(row.Emer2State);
            Assert.Null(row.Emer2Zip);
            Assert.Null(row.Emer2Country);
        }

        [Fact]
        public void Emer2Addr_SkipsFirstRecord_And_IsSetToPrimaryAddress()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = false, AddressType = "HOME", AddressLine1 = "Home Address" });
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Home Address" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Primary Home Address", row.Emer2Address1);
        }

        [Fact]
        public void Emer2Addr_SkipsFirstRecord_And_IsSetToMostRecentPrimaryAddressIfMultipleAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressEffectiveDate = "2022-03-13", PrimaryIndicator = true, AddressType = "HOME", AddressLine1 = "Primary Address" });
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressEffectiveDate = "2022-12-30", PrimaryIndicator = true, AddressType = "WORK", AddressLine1 = "Most Recent Primary Address" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("Most Recent Primary Address", row.Emer2Address1);
        }

        [Fact]
        public void Emer2Addr_SkipsFirstRecord_And_IsNullIfNoPrimaryAddressIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { Addresses = new List<StudentAddressV2>() };
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressType = "WORK", AddressLine1 = "Work Address" });
            emergencyContactDetails.Addresses.Add(new StudentAddressV2() { AddressType = "HOME", AddressLine1 = "Home Address" });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2Address1);
            Assert.Null(row.Emer2Address2);
            Assert.Null(row.Emer2City);
            Assert.Null(row.Emer2State);
            Assert.Null(row.Emer2Zip);
            Assert.Null(row.Emer2Country);
        }

        [Fact]
        public void Emer2Phone_SkipsFirstRecord_And_IsSetToPrimaryLandline()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "PrimaryWorkLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryWorkLandline", row.Emer2Phone);
        }

        [Fact]
        public void Emer2Phone_SkipsFirstRecord_And_IsNullIfNoLandlinesAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2Phone);
        }

        [Fact]
        public void Emer2Phone_SkipsFirstRecord_And_IsNullIfNoEmergencyContactIsAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "WorkLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2Phone);
        }

        [Fact]
        public void Emer2Phone_SkipsFirstRecord_And_IsSetToFirstPrimaryLandlineIfMultipleLandlinesAreFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "FirstPrimaryLandline", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "SecondPrimaryLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstPrimaryLandline", row.Emer2Phone);
        }

        [Fact]
        public void Emer2Phone_SkipsFirstRecord_And_IsSetToFirstNonPrimaryLandlineIfNoPrimaryIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "FirstNonPrimaryLandline", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "SecondNonPrimaryLandline", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstNonPrimaryLandline", row.Emer2Phone);
        }

        [Fact]
        public void Emer2MobilePhone_SkipsFirstRecord_And_IsSetToPrimaryMobile()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "PrimaryWorkMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("PrimaryWorkMobile", row.Emer2MobilePhone);
        }

        [Fact]
        public void Emer2MobilePhone_SkipsFirstRecord_And_IsNullIfNoMobilesAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Landline", Number = "HomeLandline", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Landline", Number = "WorkLandline", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2MobilePhone);
        }

        [Fact]
        public void Emer2MobilePhone_SkipsFirstRecord_And_IsNullIfNoEmergencyContactIsAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "HomeMobile", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "WorkMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxy = "Mittens", StudentProxyRelationshipTypes = RelationshipType("House Cat") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2MobilePhone);
        }

        [Fact]
        public void Emer2MobilePhone_SkipsFirstRecord_And_IsSetToFirstPrimaryMobileIfMultipleMobilesAreFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "FirstPrimaryMobile", PrimaryIndicator = true });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "SecondPrimaryMobile", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstPrimaryMobile", row.Emer2MobilePhone);
        }

        [Fact]
        public void Emer2MobilePhone_SkipsFirstRecord_And_IsSetToFirstNonPrimaryMobileIfNoPrimaryIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { PhoneNumbers = new List<PhoneNumber>() };
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "HOME", DeviceType = "Mobile", Number = "FirstNonPrimaryMobile", PrimaryIndicator = false });
            emergencyContactDetails.PhoneNumbers.Add(new PhoneNumber() { PhoneType = "WORK", DeviceType = "Mobile", Number = "SecondNonPrimaryMobile", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstNonPrimaryMobile", row.Emer2MobilePhone);
        }

        [Fact]
        public void Emer2Email_SkipsFirstRecord_And_IsSetToFirstPrimaryEmail()
        {
            var emergencyContactDetails = new StudentContactV2() { EmailAddresses = new List<StudentEmailV2>() };
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "FirstPrimaryEmail", PrimaryIndicator = true });
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "SecondPrimaryEmail", PrimaryIndicator = true });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstPrimaryEmail", row.Emer2Email);
        }

        [Fact]
        public void Emer2Email_SkipsFirstRecord_And_IsNullIfNoEmergencyContactEmailsAreAvailable()
        {
            var emergencyContactDetails = new StudentContactV2() { EmailAddresses = new List<StudentEmailV2>() };
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "WorkEmail", PrimaryIndicator = false });
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "InstitutionalEmail", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Guardian") });


            var row = _builder.Build(student);


            Assert.Null(row.Emer2Email);
        }

        [Fact]
        public void Emer2Email_SkipsFirstRecord_And_IsFirstNonPrimaryEmailIfNoPrimaryIsFound()
        {
            var emergencyContactDetails = new StudentContactV2() { EmailAddresses = new List<StudentEmailV2>() };
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "INSTITUTIONAL", EmailAddress = "FirstEmail", PrimaryIndicator = false });
            emergencyContactDetails.EmailAddresses.Add(new StudentEmailV2() { EmailType = "WORK", EmailAddress = "SecondEmail", PrimaryIndicator = false });

            var student = DefaultStudent();
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { StudentProxyRelationship = "Skipped Contact", StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });
            student.StudentFriendsandFamilyData.Add(new StudentFriendsandFamilyData() { Contact = emergencyContactDetails, StudentProxyRelationshipTypes = RelationshipType("Emergency Contact") });


            var row = _builder.Build(student);


            Assert.Equal("FirstEmail", row.Emer2Email);
        }

        [Fact]
        public void GenderIdentity_IsTheStudentGenderIdentity()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderIdentity = "Female" });


            var row = _builder.Build(student);


            Assert.Equal("Female", row.GenderIdentity);
        }

        [Fact]
        public void GenderIdentity_IsConcatenatedIfMultipleGenderIdentitiesAreAvailable()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderIdentity = "Female" });
            student.Biographic.Genders.Add(new StudentGenderV2() { GenderIdentity = "Genderfluid" });


            var row = _builder.Build(student);


            Assert.Equal("Female,Genderfluid", row.GenderIdentity);
        }

        [Fact]
        public void GenderIdentity_IsNullIfNoValuesAreProvided()
        {
            var student = DefaultStudent();
            student.Biographic.Genders = new List<StudentGenderV2>();


            var row = _builder.Build(student);


            Assert.Null(row.GenderIdentity);
        }

        [Fact]
        public void PreferredPronouns_IsTheStudentPreferredPronouns()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { Pronoun = "She" });


            var row = _builder.Build(student);


            Assert.Equal("She", row.PreferredPronouns);
        }

        [Fact]
        public void PreferredPronouns_IsConcatenatedIfMultipleValuesAreAvailable()
        {
            var student = DefaultStudent();
            student.Biographic.Genders.Add(new StudentGenderV2() { Pronoun = "She" });
            student.Biographic.Genders.Add(new StudentGenderV2() { Pronoun = "They" });


            var row = _builder.Build(student);


            Assert.Equal("She,They", row.PreferredPronouns);
        }

        [Fact]
        public void PreferredPronouns_IsNullIfNoValuesAreProvided()
        {
            var student = DefaultStudent();
            student.Biographic.Genders = new List<StudentGenderV2>();


            var row = _builder.Build(student);


            Assert.Null(row.PreferredPronouns);
        }

        [Fact]
        public void SexualOrientation_IsBiographicSexualOrientation()
        {
            var student = DefaultStudent();
            student.Biographic.SexualOrientation = "I_identify_as_LGBTQ";


            var row = _builder.Build(student);


            Assert.Equal("I_identify_as_LGBTQ", row.SexualOrientation);
        }

        [Fact]
        public void SexualOrientation_IsNullIfBiographicSexualOrientationIsUnavailable()
        {
            var student = DefaultStudent();
            student.Biographic.SexualOrientation = null;


            var row = _builder.Build(student);


            Assert.Null(row.SexualOrientation);
        }

        [Fact]
        public void Residence_IsSetToResidenceFromStudentHousingRecord()
        {
            var housing = new StudentHousing() { Residence = "Some Residence" };


            var row = _builder.Build(DefaultStudent(), housing);


            Assert.Equal("Some Residence", row.Residence);
        }

        [Fact]
        public void AcademicSpecialCategory_IsPrimaryAffiliation()
        {
            var student = DefaultStudent();
            student.PrimaryAffiliation = "STUDENT";


            var row = _builder.Build(student);


            Assert.Equal("STUDENT", row.AcademicSpecialCategory);
        }

        [Fact]
        public void AcademicSpecialCategory_IsNullIfNoValueIsFound()
        {
            var student = DefaultStudent();
            student.PrimaryAffiliation = null;


            var row = _builder.Build(student);


            Assert.Null(row.AcademicSpecialCategory);
        }
    }
}

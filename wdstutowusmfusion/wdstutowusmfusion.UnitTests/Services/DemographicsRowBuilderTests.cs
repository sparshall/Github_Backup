using wdstutowusmfusion.Services;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using PhoneNumber = EA.Mulesoft.Models.Domain.StudentsV2.PhoneNumber;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class DemographicsRowBuilderTests
    {

        DemographicsRowBuilder _rowBuilder = new DemographicsRowBuilder();

        [Fact]
        public void PreferredFirstName_IsSetFromStudentName() 
        {
            var student = DefaultStudent();
            student.Name.PreferredFirstName = "John";


            var row = _rowBuilder.Build(student);


            Assert.Equal("John", row.PreferredFirstName);
        }

        [Fact]
        public void PreferredLastName_IsSetFromStudentName() 
        {
            var student = DefaultStudent();
            student.Name.PreferredLastName = "Cena";


            var row = _rowBuilder.Build(student);


            Assert.Equal("Cena", row.PreferredLastName);
        }

        [Fact]
        public void StaticId_IsSetToUniversalId() 
        {
            var student = DefaultStudent();
            student.UniversalId = "12345";


            var row = _rowBuilder.Build(student);


            Assert.Equal("12345", row.static_id);
        }

        [Fact]
        public void DynamicId_IsSetToStudentId() 
        {
            var student = DefaultStudent();
            student.StudentId = "54321";


            var row = _rowBuilder.Build(student);


            Assert.Equal("54321", row.dynamic_id);
        }

        [Fact]
        public void AcademicYear_IsSetToLastAcademicPeriod() 
        {
            var student = DefaultStudent();
            student.StudentProfile.LastAcademicPeriod = "3005";


            var row = _rowBuilder.Build(student);


            Assert.Equal("3005", row.academic_year);
        }

        [Fact]
        public void DateOfBirth_IsSetToBirthDayAndMonth()
        {
            var student = DefaultStudent();
            student.Biographic.LifeEvents.BirthDate = new DateTimeOffset(2000, 12, 30, 0, 0, 0, TimeSpan.Zero);


            var row = _rowBuilder.Build(student);


            Assert.Equal("12/30", row.date_of_birth);
        }

        [Fact]
        public void Email_IsSetToPrimaryInstitutionalEmail()
        {
            var student = DefaultStudent();
            AddEmail(student, "NonPrimaryInstitutional@gmail.com", "INSTITUTIONAL", isPrimary: false);
            AddEmail(student, "PrimaryInstitutional@gmail.com", "INSTITUTIONAL", isPrimary: true);
            AddEmail(student, "PersonalEmail@gmail.com", "PERSONAL", isPrimary: false);


            var row = _rowBuilder.Build(student);


            Assert.Equal("PrimaryInstitutional@gmail.com", row.email);
        }

        [Fact]
        public void Email_IsSetToNonPrimaryInstitutionalEmailIfPrimaryIsNotAvailable()
        {
            var student = DefaultStudent();
            AddEmail(student, "NonPrimaryInstitutional@gmail.com", "INSTITUTIONAL", isPrimary: false);
            AddEmail(student, "PersonalEmail@gmail.com", "PERSONAL", isPrimary: false);


            var row = _rowBuilder.Build(student);


            Assert.Equal("NonPrimaryInstitutional@gmail.com", row.email);
        }

        [Fact]
        public void Email_DefaultsToAnyIfNoInstitutionalEmailsAreAvailable()
        {
            var student = DefaultStudent();
            AddEmail(student, "PersonalEmail@gmail.com", "PERSONAL", isPrimary: false);


            var row = _rowBuilder.Build(student);


            Assert.Equal("PersonalEmail@gmail.com", row.email);
        }

        [Fact]
        public void ldapUsername_IsSetToWUSTLKey()
        {
            var student = DefaultStudent();
            student.WUSTLKey = "jcena";


            var row = _rowBuilder.Build(student);


            Assert.Equal("jcena", row.ldap_username);
        }

        [Fact]
        public void MembershipType_IsSetToStudent()
        {
            var row = _rowBuilder.Build(DefaultStudent());


            Assert.Equal("Student", row.membership_type);
        }

        [Fact]
        public void PhoneNumber_IsSetToPrimaryPhoneNumber()
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneNumberFormatted = "123-456-7890", PhoneType = "HOME", PrimaryIndicator = true });
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneNumberFormatted = "098-765-4321", PhoneType = "WORK", PrimaryIndicator = false });


            var row = _rowBuilder.Build(student);


            Assert.Equal("123-456-7890", row.phone_number);
        }

        [Fact]
        public void PhoneNumber_DefaultsToAny() 
        {
            var student = DefaultStudent();
            student.Contact.PhoneNumbers.Add(new PhoneNumber() { PhoneNumberFormatted = "098-765-4321", PhoneType = "WORK", PrimaryIndicator = false });


            var row = _rowBuilder.Build(student);


            Assert.Equal("098-765-4321", row.phone_number);
        }

        [Fact]
        public void ProgramInformation_IsSetToStudentPrimaryProgramOfStudy() 
        {
            var student = DefaultStudent();
            student.StudentProfile.PrimaryProgramofStudy = "Computer Science";


            var row = _rowBuilder.Build(student);


            Assert.Equal("Computer Science", row.program_information);
        }

        [Fact]
        public void MembershipStDate_IsSetToMemberStartDate()
        {
            var student = DefaultStudent();
            student.StudentProfile.FirstAttendanceDate = new DateTimeOffset(2020, 12, 30, 0, 0, 0, TimeSpan.Zero);


            var row = _rowBuilder.Build(student);


            Assert.Equal("12/30/2020", row.membership_st_date);
        }

        [Fact]
        public void MembershipEndDate_IsSetToInactiveStatusDate()
        {
            var student = DefaultStudent();
            student.StudentProfile.InactiveStatusDate = new DateTimeOffset(2020, 12, 30, 0, 0, 0, TimeSpan.Zero);


            var row = _rowBuilder.Build(student);


            Assert.Equal("12/30/2020", row.membership_end_date);
        }

        void AddEmail(StudentV2 student, string emailAddress, string emailType, bool isPrimary) =>
            student.Contact.EmailAddresses.Add(new StudentEmailV2() { EmailAddress = emailAddress, EmailType = emailType, PrimaryIndicator = isPrimary });

        public StudentV2 DefaultStudent() =>
            new StudentV2()
            {
                StudentProfile = new StudentProfile()
                {
                },
                Name = new StudentNameV2()
                {
                },
                Contact = new StudentContactV2() 
                {
                    EmailAddresses = new List<StudentEmailV2>(),
                    PhoneNumbers = new List<PhoneNumber>()
                },
                Biographic = new StudentBiographicV2() 
                {
                    LifeEvents = new StudentLifeEventsV2()
                }
            }; 
    }
}

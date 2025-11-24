using System;
using System.Collections.Generic;
using EA.Mulesoft.Models;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class WorkerQueryStringHelperTests
    {
        private readonly WorkerQueryStringHelper _testObject;
        private readonly Mock<IBaseQueryStringHelper> _mockBaseQueryHelper;

        public WorkerQueryStringHelperTests()
        {
            _mockBaseQueryHelper = new Mock<IBaseQueryStringHelper>();
            _testObject = new WorkerQueryStringHelper(_mockBaseQueryHelper.Object);
        }

        [Fact]
        public void ConvertOptionsToQueryString_Maps_AllFields_ToQueryString()
        {
            var options = new WorkerRequestOptions
            {
                Count = 300,
                DeltaFrom = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero),
                DeltaTo = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero),
                EntryDate = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero),
                Page = 100,
                OrganizationId = "351439",
                ExcludeContingentWorkers = true
            };
            var baseQueryString =
                "Count=300&entry_date=2019-01-01T01:01:01Z&Page=100";
            _mockBaseQueryHelper.Setup(x => x.ConvertBaseOptionsToQueryString(options)).Returns(baseQueryString);

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal($"{baseQueryString}&delta_from=2019-01-01T01:01:01Z&delta_through=2019-01-01T01:01:01Z&exclude_contingent_workers=true&OrganizationId=351439&future_hire_date=" + DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ") + "&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal($"{baseQueryString}&delta_from=2019-01-01T01:01:01Z&delta_through=2019-01-01T01:01:01Z&exclude_contingent_workers=true&OrganizationId=351439&sections=", System.Web.HttpUtility.UrlDecode(actual));
            _mockBaseQueryHelper.Verify(x => x.ConvertBaseOptionsToQueryString(options), Times.Once);
            _mockBaseQueryHelper.Verify(x => x.ConvertBaseOptionsToQueryString(It.IsAny<BaseRequestOptions>()), Times.Once);
        }

        [Fact]
        public void ConvertOptionsToQueryString_Returns_EmptyString_When_No_Params()
        {
            var actual = _testObject.ConvertOptionsToQueryString(new WorkerRequestOptions());
            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_Photos_When_Present_In_Sections_List()
        {
            var options = new WorkerRequestOptions { Sections = new List<SectionType> { SectionType.Photo } };

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=photo", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=photo", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_Personal_When_Present_In_Sections_List()
        {
            var options = new WorkerRequestOptions { Sections = new List<SectionType> { SectionType.Photo } };

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=photo", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=photo", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_Multiple_When_Present_In_Sections_List()
        {
            var options = new WorkerRequestOptions { Sections = new List<SectionType> { SectionType.Photo, SectionType.Personal } };

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=photo,personal", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=photo,personal", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_ExcludeContingentWorker_When_True()
        {
            var options = new WorkerRequestOptions { ExcludeContingentWorkers = true };

            var actual = _testObject.ConvertOptionsToQueryString(options);
            //Assert.Equal("exclude_contingent_workers=true&future_hire_date=" + DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ") + "&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("exclude_contingent_workers=true&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_ID_List_When_Not_Null()
        {
            var options = new WorkerRequestOptions
            {
                IDs = new string[] { "11111", "22222" },
                IDType = WorkerIdType.WorkerId
            };

            var actual = _testObject.ConvertOptionsToQueryString(options, 0, 500);
            //Assert.Equal("ids=11111,22222&idtype=workerid&future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("ids=11111,22222&idtype=workerid&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_IncludeDeleted_When_True()
        {
            var options = new WorkerRequestOptions
            {
                IncludeDeleted = true
            };

            var actual = _testObject.ConvertOptionsToQueryString(options, 0, 0);

            //Assert.Equal("include_deleted=true&future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("include_deleted=true&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_Query_When_Provided()
        {
            var options = new WorkerRequestOptions
            {
                QueryString = "[Contact.EmailAddresses].EmailAddress='Xm.house@wustl.edu'"
            };

            var actual = _testObject.ConvertOptionsToQueryString(options, 0, 0);

            //Assert.Equal("query=[Contact.EmailAddresses].EmailAddress='Xm.house@wustl.edu'&future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ") + "&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("query=[Contact.EmailAddresses].EmailAddress='Xm.house@wustl.edu'&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_IncludeTerminationData_When_True()
        {
            var options = new WorkerRequestOptions
            {
                IncludeTerminationData = true
            };

            var actual = _testObject.ConvertOptionsToQueryString(options, 0, 0);

            //Assert.Equal("include_terminationdata=true&future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("include_terminationdata=true&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Skip_Take_Pages_ID_List_Properly()
        {
            var options = new WorkerRequestOptions
            {
                IDs = new string[] { "11111", "22222" },
                IDType = WorkerIdType.WorkerId
            };

            var actual = _testObject.ConvertOptionsToQueryString(options, 1, 500);

            //Assert.Equal("ids=22222&idtype=workerid&future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("ids=22222&idtype=workerid&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_DoesNot_Append_ExcludeContingentWorker_When_False()
        {
            var options = new WorkerRequestOptions { ExcludeContingentWorkers = false };

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_Entry_Date_When_Provided()
        {
            var _testObject2 = new BaseQueryStringHelper();

            var options = new WorkerRequestOptions
            {
                Sections = new List<SectionType> { SectionType.Personal },
                EntryDate = new DateTimeOffset(2019, 1, 1, 1, 1, 1, TimeSpan.Zero)
            };

            var actual1 = _testObject.ConvertOptionsToQueryString(options);
            var actual2 = _testObject2.ConvertBaseOptionsToQueryString(options);
            var combined = $"{actual1}&{actual2}";

            //Assert.Equal("future_hire_date=" + DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=personal&Entry_Date=2019-01-01T01:01:01Z&Page=1&Count=15", System.Web.HttpUtility.UrlDecode(combined));
            Assert.Equal("sections=personal&Entry_Date=2019-01-01T01:01:01Z&Page=1&Count=100", System.Web.HttpUtility.UrlDecode(combined));
        }

        [Fact]
        public void ConvertOptionsToQueryString_DoesNot_Append_Entry_Date_When_Not_Provided()
        {
            var _testObject2 = new BaseQueryStringHelper();

            var options = new WorkerRequestOptions
            {
                Sections = new List<SectionType> { SectionType.Personal }
            };

            var actual1 = _testObject.ConvertOptionsToQueryString(options);
            var actual2 = _testObject2.ConvertBaseOptionsToQueryString(options);
            var combined = actual1 + "&" + actual2;

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=personal&Page=1&Count=15", System.Web.HttpUtility.UrlDecode(combined));
            Assert.Equal("sections=personal&Page=1&Count=100", System.Web.HttpUtility.UrlDecode(combined));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Appends_Max_Record_When_UseBulkEndPoint_True_And_Max_Record_Greater_Than_Zero()
        {
            var options = new WorkerRequestOptions { UseBulkEndPoint = true, MaxRecord = 1000 };

            //   /Bulk is included in the url, not the options string

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("max_record=1000&future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("max_record=1000&sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Does_Not_Append_Max_Record_When_UseBulkEndPoint_True_And_Max_Record_Is_Zero()
        {
            var options = new WorkerRequestOptions { UseBulkEndPoint = true, MaxRecord = 0 };

            //   /Bulk is included in the url, not the options string

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void ConvertOptionsToQueryString_Does_Not_Append_Max_Record_When_UseBulkEndPoint_False()
        {
            var options = new WorkerRequestOptions { UseBulkEndPoint = false, MaxRecord = 1000 };

            var actual = _testObject.ConvertOptionsToQueryString(options);

            //Assert.Equal("future_hire_date="+DateTime.Now.AddDays(90).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ")+"&sections=", System.Web.HttpUtility.UrlDecode(actual));
            Assert.Equal("sections=", System.Web.HttpUtility.UrlDecode(actual));
        }

        [Fact]
        public void WorkerRequestOptions_Sets_Default_FutureHireDateDays_When_Not_Set()
        {
            var options = new WorkerRequestOptions { UseBulkEndPoint = false, UseFutureHireDate=true };

            Assert.Equal(90, options.FutureHireDateDays);
        }
        [Fact]
        public void ConvertOptionsToQueryString_Sets_Future_Hire_Date_When_UseFutureHireDate_Is_True()
        {
            var options = new WorkerRequestOptions { UseBulkEndPoint = false, UseFutureHireDate=true };

            var actual = _testObject.ConvertOptionsToQueryString(options);
            Assert.Contains("future_hire_date", actual);
        }
        [Fact]
        public void ConvertOptionsToQueryString_Does_Not_Set_Future_Hire_Date_When_UseFutureHireDate_Is_False()
        {
            var options = new WorkerRequestOptions { UseBulkEndPoint = false, UseFutureHireDate=false };

            var actual = _testObject.ConvertOptionsToQueryString(options);
            Assert.DoesNotContain("future_hire_date", actual);
        }


    }
}
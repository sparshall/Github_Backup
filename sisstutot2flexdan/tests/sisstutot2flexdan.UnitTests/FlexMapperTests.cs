using sisstutot2flexdan.Models;
using sisstutot2flexdan.Models.T2;
using System;
using Xunit;

namespace sisstutot2flexdan.UnitTests
{
    public class T2FlexMapperTests
    {

        private readonly T2FlexDefaultOptions _t2FlexDefaultOptions;
        private readonly T2FlexMapper _sut;
        public T2FlexMapperTests()
        {
            _t2FlexDefaultOptions = new T2FlexDefaultOptions { T2_Default_CAMPUS = "Danforth" };
            _sut = new T2FlexMapper(_t2FlexDefaultOptions);
        }

        /*
        STFTFYS4 x
        STFTFYUC x
        STFTFYV x
        STFTGRAD x
        STFTUPL x
        STFTUPS4 x
        STFTUPUC x
        STFTUPV x
        STPTFYS4 x
        STPTFYUC x
        STPTGRAD x
        STPTUPL x
        STPTUPUC x
        STPTUPV x
        WUSMFTST x
        WUSMPTST xx
        */

/* from istconfluence
STFTFYUC x
STPTFYUC x
STFTUPUC x
STPTUPUC x
STFTFYS4 
STPTFYS4
STFTUPS4
STPTUPS4
STFTFYL
STPTFYL
STFTUPL
STPTUPL
STFTFYV
STPTFYV
STFTUPV
STOLLI
STFTGRAD x
STPTGRAD
STPTUPV
WUSMFTST x
WUSMPTST x
         */
        [Theory]
        //[InlineData(complexName, gradUndergrad, isFreshman, isLoftHousing, isWashUHousing, entCampus, entStatus, primedivCode, expectedSubClass )]
        [InlineData("south 40", "u", "f", "n", "y", "danforth", "full-time", "", "STFTFYS4")]//468332,469327,473699

        [InlineData("south 40", "u", "f", "n", "y", "", "full-time", "", "STFTFYS4")]
        [InlineData("south 40", "u", "n", "n", "y", "danforth", "full-time", "", "STFTUPS4")] //454194,454205,455105

        [InlineData("south 40", "u", "n", "n", "y", "", "full-time", "", "STFTUPS4")]
        [InlineData("south 40", "u", "f", "n", "y", "", "part-time", "", "STPTFYS4")]//479176,479502,486558,492412

        [InlineData("", "g", "n", "n", "n", "medicine", "full-time", "", "WUSMFTST")]//317089,391876,407168
        [InlineData("Apartments", "g", "n", "n", "n", "medicine", "full-time", "", "WUSMFTST")]//317089,391876,407168

        //Duplicate[InlineData("", "g", "n", "n", "n", "medicine", "full-time", "", "WUSMFTST")] //317089,391876,407168
        [InlineData("", "g", "n", "n", "n", "medicine", "part-time", "", "WUSMPTST")] //361362, 369201,382762
        [InlineData("", "u", "n", "n", "n", "", "full-time", "", "STFTUPUC")] //464349,464350,464351
        [InlineData("Apartments", "u", "n", "n", "n", "", "full-time", "", "STFTUPUC")] //454982,455003,455008
        [InlineData("", "g", "n", "n", "n", "danforth", "full-time", "", "STFTGRAD")] //467408,467411,467425
        [InlineData("northwest", "u", "n", "n", "y", "danforth", "full-time", "", "STFTUPV")]//485968,485971,485981
        [InlineData("northwest", "u", "n", "n", "y", "danforth", "part-time", "", "STPTUPV")]//485870,485888,485901
        [InlineData("fraternities", "u", "n", "n", "y", "danforth", "full-time", "", "STFTUPV")]//486016,486059,486066
        [InlineData("fraternities", "u", "n", "n", "y", "danforth", "part-time", "", "STPTUPV")]//
        [InlineData("", "", "f", "n", "y", "danforth", "full-time", "", "STFTFYUC")]//485720,485977,486153
        [InlineData("northwest", "u", "f", "n", "y", "danforth", "full-time", "", "STFTFYV")]//501561
        [InlineData("northwest", "u", "n", "y", "y", "danforth", "full-time", "", "STFTUPL")]//450841,451234,451716,454208
        [InlineData("", "u", "f", "n", "y", "danforth", "part-time", "", "STPTFYUC")]//487118,493454,498118
        [InlineData("", "u", "f", "n", "y", "danforth", "full-time", "", "STFTFYUC")]//485720,485977,486153
        [InlineData("", "g", "n", "n", "n", "danforth", "part-time", "", "STPTGRAD")]//104270,109321,121756
        [InlineData("", "u", "n", "y", "y", "danforth", "full-time", "", "STFTUPL")]//450841,451234,451716,454208
        [InlineData("apartments", "u", "f", "n", "y", "danforth", "part-time", "", "STPTFYUC")]//
        [InlineData("apartments", "u", "f", "n", "y", "danforth", "full-time", "", "STFTFYUC")]//
        [InlineData("apartments", "g", "n", "n", "n", "danforth", "part-time", "", "STPTGRAD")]//
        [InlineData("apartments", "u", "n", "y", "y", "danforth", "full-time", "", "STFTUPL")]//





        //[InlineData("", "g", "n", "n", "n", "danforth", "full-time", "", "STFTGRAD")]
        //[InlineData("", "g", "n", "n", "n", "danforth", "full-time", "", "STFTGRAD")]


        //[InlineData("Apartments", "u", "n", "n", "n", "wusm", "part-time", "", "WUSMPTST")]
        //[InlineData("Apartments", "u", "n", "n", "n", "danforth", "part-time", "UU", "STUOLLI")]
        //[InlineData("Apartments", "u", "y", "y", "y", "danforth", "full-time", "", "STFTFYST")]
        //[InlineData("Apartments", "g", "n", "n", "n", "danforth", "full-time", "", "STFTGRAD")]
        //[InlineData("Lofts", "g", "n", "n", "n", "", "full-time", "", "STSMFTST")]
        //[InlineData("Lofts", "u", "n", "n", "n", "", "full-time", "", "STFTST")]
        public void T2Mapper_GenerateSubClassification_Returns_Expected_SubClassification(string complexName, string gradUndergrad, string isFreshman, string isLoftHousing, string isWashUHousing, string entCampus, string entStatus, string primeDivCode,string expectedSubClass)
        {
            //var enrollStatus = student.ENTStatus.ToUpper() == "FULL-TIME" ? "FT" : "PT";
            //var campus = student.ENTCampus.ToUpper() == "MEDICINE" ? "WUSM" : "";
            //var gradUndergrad = student.GRADUNDERGRAD.ToUpper();
            //var primeDivCode = student.PrimeDivCode.ToUpper();
            //var classType = student.ISFRESHMAN.ToUpper() == "F" ? "FY" : "UP";
            //var isWashUHousing = student.ISWASHUHOUSING.ToUpper();
            //var loftHousing = student.ISLOFTHOUSING.ToUpper();
            //var complexName = student.COMPLEXNAME.ToUpper();

            var student = new MuleStudentMergedData
            {
                COMPLEXNAME = complexName,
                GRADUNDERGRAD = gradUndergrad,
                ISFRESHMAN = isFreshman,
                ISLOFTHOUSING = isLoftHousing,
                ISWASHUHOUSING = isWashUHousing,
                ENTCampus = entCampus,
                ENTStatus = entStatus,
                PrimeDivCode=primeDivCode
            };
            var subclass = _sut.GenerateSubClassification(student);

            Assert.Equal(expectedSubClass, subclass);



       }
    }
}

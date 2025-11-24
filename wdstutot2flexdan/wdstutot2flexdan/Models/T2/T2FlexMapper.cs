using EA.Mulesoft.Models.Domain;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using sisstutot2flexdan.Extensions;
using sisstutot2flexdan.Models.T2;
using sisstutot2flexdan.Models.T2.Constants;
using T2SubClass = sisstutot2flexdan.Models.T2.Constants.T2MapSubClassGroup;
using sisstutot2flexdan.Models;

namespace sisstutot2flexdan
{
    public interface IT2FlexMapper
    {
        string GenerateSubClassification(MuleStudentMergedData student);
        string GenerateRole(MuleStudentMergedData student);
        string GenerateStatus(MuleStudentMergedData student);       
        T2FlexMapping MapMergedStudentToT2Flex(MuleStudentMergedData student);
        void Validate(T2FlexMapping x);
    }

    public class T2FlexMapper : IT2FlexMapper
    {
        private readonly T2FlexDefaultOptions _t2FlexDefaultOptions;
        public T2FlexMapper(T2FlexDefaultOptions t2FlexDefaultOptions)
        {
            _t2FlexDefaultOptions = t2FlexDefaultOptions;
        }

        #region GetValueFromDictionary
        public string GetValueFromDictionary(string key, Dictionary<string, string> dict, string defaultIfEmpty = "")
        {
            if (string.IsNullOrEmpty(key))
                return defaultIfEmpty;

            if (dict.ContainsKey(key))
                return dict[key];

            return defaultIfEmpty;
        }
        #endregion

        #region GenerateSubClassification
        public string GenerateSubClassification(MuleStudentMergedData student)
        {
            var enrollStatus = student.ENTStatus?.ToUpper() == "FULL-TIME" ? "FT" : "PT";
            var campus = student.ENTCampus?.ToUpper() == "MEDICINE" ? "WUSM" : "";
            var gradUndergrad = student.GRADUNDERGRAD?.ToUpper();
            var primeDivCode = student.PrimeDivCode?.ToUpper();
            var classType = student.ISFRESHMAN?.ToUpper() == "F" ? "FY" : "UP";
            var isWashUHousing = student.ISWASHUHOUSING?.ToUpper();
            var loftHousing = student.ISLOFTHOUSING?.ToUpper();
            var complexName = student.COMPLEXNAME?.ToUpper();
            return ((enrollStatus, campus, gradUndergrad, primeDivCode, classType, isWashUHousing, loftHousing, complexName )) switch
            {     
                (_, "WUSM", _, _, _, _, _,_) => $"WUSM{enrollStatus}ST",
                (_,_,"G",_,_,_,_,_)=> $"ST{enrollStatus}GRAD",
                (_,_,_,"UU", _, _, _, _) => $"STUOLLI",
                (_,_,_,_,_,"N",_,_)=> $"ST{enrollStatus}{classType}UC",
                (_,_,_,_,_,"Y","Y",_)=> $"ST{enrollStatus}{classType}L",
                (_,_,_,_,_,"Y","N", "SOUTH 40") => $"ST{enrollStatus}{classType}S4",
                (_,_,_,_,_,"Y","N", "FRATERNITIES") => $"ST{enrollStatus}{classType}V",
                (_,_,_,_,_,"Y","N", "NORTHWEST") => $"ST{enrollStatus}{classType}V",
                (_,_,_,_,_,"Y","N", "APARTMENTS") => $"ST{enrollStatus}{classType}UC",
                (_,_,_,_,_,"Y","N",_)=> $"ST{enrollStatus}{classType}UC",
                _=> "UNDET"
            };
        }
        #endregion

        #region GenerateStatus
        public string GenerateStatus(MuleStudentMergedData student)
        {
            var enrollmentTime = GetValueFromDictionary(student?.ENTStatus?.ToUpper(), _t2FlexDefaultOptions.ValidEnrollmentStatusLookup);
            var studentType = student?.ENTRole;
            var studentHousing = "";
            if(student?.ISWASHUHOUSING.ToUpper() == "Y")
            {
                studentHousing = $"({student?.COMPLEXNAME})";
            };
            return $"{enrollmentTime} {studentType} {studentHousing}";
        }
        #endregion

        #region GenerateRole
        public string GenerateRole(MuleStudentMergedData student)
        {
            var status = student?.ENTRole;
            var studentfirstYear = "";
            if (student?.ISFRESHMAN.ToUpper() == "F")
            {
                studentfirstYear = "(First Year)";
            };
            return $"{status} Student {studentfirstYear}";
        }
        #endregion

        #region MapMergedStudentToT2Flex
        public T2FlexMapping MapMergedStudentToT2Flex(MuleStudentMergedData student)
        {

            return new T2FlexMapping
            {
                SubClassification = GenerateSubClassification(student).Truncate(32),
                AddressCity = student?.AddressCity.Truncate(32),
                AddressPostalCode = student?.AddressPostalCode.Truncate(32),
                AddressPrimaryStreet = student?.AddressPrimaryStreet.Truncate(64),
                AddressSecondaryStreet = string.Empty,
                AddressStartDate = _t2FlexDefaultOptions.T2_Default_ADDRESSSTARTDATE.Truncate(32),
                AddressState = student?.AddressState.Truncate(32),
                AddressSuiteApartment = student?.AddressSuiteApartment.Truncate(16),
                AddressType = student?.AddressType.Truncate(5),
                EmailAddress = student?.EmailAddress.Truncate(128),
                EmailAddressStartDate = _t2FlexDefaultOptions.T2_Default_EMAILSTARTDATE.Truncate(32),
                EmailAddressType = _t2FlexDefaultOptions.T2_Default_EMAILADDRESSTYPE.Truncate(32),
                ENTCampus = GetValueFromDictionary(student?.ENTCampus?.ToUpper(), _t2FlexDefaultOptions.ValidCampusLookup, _t2FlexDefaultOptions.T2_Default_CAMPUS).Truncate(64),
                ENTRole = GenerateRole(student).Truncate(64),
                ENTStatus = GenerateStatus(student).Truncate(64),
                FirstName = student?.FirstName.Truncate(32),
                LastName = student?.LastName.Truncate(32),
                MiddleName = student?.MiddleName.Truncate(24),
                Phone1 = student?.Phone1.Truncate(20),
                Phone2 = student?.Phone2.Truncate(20),
                Phone3 = student?.Phone3.Truncate(20),
                PrimaryID = student?.PrimaryID.Truncate(32),
                SecondaryID = student?.SecondaryID.Truncate(32),                
                Suffix = GetValueFromDictionary(student?.Suffix.ToUpper(), _t2FlexDefaultOptions.ValidNameSuffixLookup, student?.Suffix).RemovePunctuation().Truncate(32),
                TertiaryID = student?.TertiaryID.Truncate(32),
                T2FlexType = _t2FlexDefaultOptions.T2_Default_TYPE
            };
        }
        #endregion

        #region validate
        public void Validate(T2FlexMapping x)
        {
            x.ValidationErrors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.PrimaryID))
                x.ValidationErrors.Add("PrimaryID cannot be empty, this must be resolved by someone in WorkDay");

            if (string.IsNullOrWhiteSpace(x.TertiaryID))
                x.ValidationErrors.Add("TertiaryID (Student ID) cannot be empty, this must be resolved by someone in WorkDay");

            if (string.IsNullOrWhiteSpace(x.LastName))
                x.ValidationErrors.Add("Last Name cannot be empty, this must be resolved by someone in WorkDay");

            if (string.IsNullOrWhiteSpace(x.T2FlexType))
                x.ValidationErrors.Add("T2FlexType cannot be empty, this must be resolved by someone in WorkDay");

            if (x.ValidationErrors.Count > 0)
            {
                x.ValidRow = false;
                x.ValidationMessages = string.Join("\r\n", x.ValidationErrors);
            }

            x.ValidRow = true;

        }
        #endregion
    }
}

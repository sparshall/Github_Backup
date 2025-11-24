using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using sisstutot2flexdan.Models;
using EA.Mulesoft.Models.Domain;
using System.Text.RegularExpressions;
using sisstutot2flexdan.Data;
using Microsoft.EntityFrameworkCore;
using sisstutot2flexdan.Options;
using sisstutot2flexdan.Extensions;
using sisstutot2flexdan.Models.T2;
using sisstutot2flexdan.Models.T2.Constants;

namespace sisstutot2flexdan
{
    public interface ITransformManager
    {
        MuleStudentMergedData CreateStudentFromMuleSoftStudent(Student student);
        MuleStudentMergedData CreateHomeStudentFromMuleSoftStudent(Student student);
        T2FlexMap CreateStudentMergeData(T2FlexStudent t, string action);
        void LoadLookUpTables();
    }
    public class TransformManager : ITransformManager
    {
        private readonly IntDBContext _intDbContext;
        private readonly ILogger<TransformManager> _logger;
        private readonly T2FlexDefaultOptions _t2FlexDefaultOptions;
        private static Dictionary<string, string> _yearCodeDictionary;
        private static Dictionary<string, string> _sisIdDictionary;
        private static Dictionary<string, string> _gradUndergradDictionary;
        private static Dictionary<string, string> _isWashUHousingDictionary;
        private static Dictionary<string, string> _isLoftHousingDictionary;
        private static Dictionary<string, string> _complexNameDictionary;
        private static Dictionary<string, string> _isFreshmanDictionary;

        public TransformManager(ILogger<TransformManager> logger, IntDBContext intDBContext, T2FlexDefaultOptions t2FlexDefaultOptions)
        {
            _t2FlexDefaultOptions = t2FlexDefaultOptions;
            _logger = logger;
            _intDbContext = intDBContext;
        }

        #region CreateStudentFromMuleSoftStudent
        public MuleStudentMergedData CreateStudentFromMuleSoftStudent(Student s)
        {
            string addressType = WDConstants.AddressType.LOCAL;

            return new MuleStudentMergedData
            {
                AddressCity = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.City).FirstOrDefault().Truncate(32),
                AddressPostalCode = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.PostalCode).FirstOrDefault().Truncate(32),
                AddressPrimaryStreet = (addressType == WDConstants.AddressType.LOCAL
                        ? s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => $"{t.AddressLine1} {t.AddressLine2}").FirstOrDefault()
                        : s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.AddressLine1).FirstOrDefault()).Truncate(64),
                AddressSecondaryStreet = string.Empty,
                AddressStartDate = _t2FlexDefaultOptions.T2_Default_ADDRESSSTARTDATE.Truncate(32),
                AddressState = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.StateProvinceCode).FirstOrDefault().Truncate(32),
                AddressSuiteApartment = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.AddressLine3).FirstOrDefault().Truncate(16),
                AddressType = WDConstants.AddressType.WUSTL.Truncate(5),
                EmailAddress = s.Contact?.EmailAddresses?.EmailAddress.Truncate(128),
                EmailAddressStartDate = _t2FlexDefaultOptions.T2_Default_EMAILSTARTDATE.Truncate(32),
                EmailAddressType = _t2FlexDefaultOptions.T2_Default_EMAILADDRESSTYPE.Truncate(32),
                ENTCampus = s.AcademicUnit.Truncate(64),
                ENTRole = s.StudentTypeName.Truncate(64),
                ENTStatus = s.EnrollmentStatus.Truncate(64),
                FirstName = s.Name?.PreferredFirstName.Truncate(32),
                LastName = s.Name?.PreferredLastName.Truncate(32),
                MiddleName = s.Name?.PreferredMiddleName.Truncate(24),
                Phone1 = s.Contact?.PhoneNumbers?.Where(t => t.PhoneType?.ToUpper() == WDConstants.PhoneType.HOME).Select(t => t.Number).FirstOrDefault().Truncate(20),
                Phone2 = s.Contact?.PhoneNumbers?.Where(t => t.PhoneType?.ToUpper() == WDConstants.PhoneType.LOCAL).Select(t => t.Number).FirstOrDefault().Truncate(20),
                Phone3 = s.Contact?.PhoneNumbers?.Where(t => t.DeviceType?.ToUpper() == WDConstants.DeviceType.MOBILE).Select(t => t.Number).FirstOrDefault().Truncate(20),
                PrimaryID = s.UniversalId.Truncate(32),
                SecondaryID = _t2FlexDefaultOptions.T2_Default_SECONDARYID.Truncate(32),
                SubClassification = string.Empty,
                Suffix = s.Name?.Suffix.Truncate(32),
                TertiaryID = s.StudentId.Truncate(32),                
                T2FlexType = _t2FlexDefaultOptions.T2_Default_TYPE,
                PrimeDivCode = s.PrimeDivCode,
                YearCode = string.Empty,
                SISID = string.Empty,
                GRADUNDERGRAD = string.Empty,
                ISWASHUHOUSING = string.Empty,
                ISLOFTHOUSING = string.Empty,
                COMPLEXNAME = string.Empty,
                ISFRESHMAN = string.Empty
            };

        }
        #endregion

        #region CreateHomeStudentFromMuleSoftStudent
        public MuleStudentMergedData CreateHomeStudentFromMuleSoftStudent(Student s)
        {
            string addressType = WDConstants.AddressType.HOME;

            return new MuleStudentMergedData
            {
                AddressCity = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.City).FirstOrDefault().Truncate(32),
                AddressPostalCode = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.PostalCode).FirstOrDefault().Truncate(32),
                AddressPrimaryStreet = (addressType == WDConstants.AddressType.HOME
                        ? s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => $"{t.AddressLine1} {t.AddressLine2}").FirstOrDefault()
                        : s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.AddressLine1).FirstOrDefault()).Truncate(64),
                AddressSecondaryStreet = string.Empty,
                AddressStartDate = _t2FlexDefaultOptions.T2_Default_ADDRESSSTARTDATE.Truncate(32),
                AddressState = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.StateProvinceCode).FirstOrDefault().Truncate(32),
                AddressSuiteApartment = s.Contact?.Addresses?.Where(t => t.AddressType?.ToUpper() == addressType).Select(t => t.AddressLine3).FirstOrDefault().Truncate(16),
                AddressType = WDConstants.AddressType.HOME.Truncate(5),
                EmailAddress = s.Contact?.EmailAddresses?.EmailAddress.Truncate(128),
                EmailAddressStartDate = _t2FlexDefaultOptions.T2_Default_EMAILSTARTDATE.Truncate(32),
                EmailAddressType = _t2FlexDefaultOptions.T2_Default_EMAILADDRESSTYPE.Truncate(32),
                ENTCampus = s.AcademicUnit.Truncate(64),
                ENTRole = s.StudentTypeName.Truncate(64),
                ENTStatus = s.EnrollmentStatus.Truncate(64),
                FirstName = s.Name?.PreferredFirstName.Truncate(32),
                LastName = s.Name?.PreferredLastName.Truncate(32),
                MiddleName = s.Name?.PreferredMiddleName.Truncate(24),
                Phone1 = s.Contact?.PhoneNumbers?.Where(t => t.PhoneType?.ToUpper() == WDConstants.PhoneType.HOME).Select(t => t.Number).FirstOrDefault().Truncate(20),
                Phone2 = s.Contact?.PhoneNumbers?.Where(t => t.PhoneType?.ToUpper() == WDConstants.PhoneType.LOCAL).Select(t => t.Number).FirstOrDefault().Truncate(20),
                Phone3 = s.Contact?.PhoneNumbers?.Where(t => t.DeviceType?.ToUpper() == WDConstants.DeviceType.MOBILE).Select(t => t.Number).FirstOrDefault().Truncate(20),
                PrimaryID = s.UniversalId.Truncate(32),
                SecondaryID = _t2FlexDefaultOptions.T2_Default_SECONDARYID.Truncate(32),
                SubClassification = string.Empty,
                Suffix = s.Name?.Suffix.Truncate(32),
                TertiaryID = s.StudentId.Truncate(32),
                T2FlexType = _t2FlexDefaultOptions.T2_Default_TYPE,
                PrimeDivCode = s.PrimeDivCode,
                YearCode = string.Empty,
                SISID = string.Empty,
                GRADUNDERGRAD = string.Empty,
                ISWASHUHOUSING = string.Empty,
                ISLOFTHOUSING = string.Empty,
                COMPLEXNAME = string.Empty,
                ISFRESHMAN = string.Empty
            };

        }
        #endregion

        #region LoadLookUpTables
        public void LoadLookUpTables()
        {
            _yearCodeDictionary = _intDbContext.SISFlexData.AsNoTracking()
              .Where(t => t.sisId > 0)
              .Select(item => new { Key = item.sisId.ToString(), Value = item.year_code })
              .Distinct()
              .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);

            _sisIdDictionary = _intDbContext.SISFlexData.AsNoTracking()
                .Where(t => t.sisId > 0)
                .Select(item => new { Key = item.sisId.ToString(), Value = item.sisId.ToString() })
                .Distinct()
                .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);

            _gradUndergradDictionary = _intDbContext.SISFlexData.AsNoTracking()
                .Where(t => t.sisId > 0)
                .Select(item => new { Key = item.sisId.ToString(), Value = item.grad_undergrad })
                .Distinct()
                .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);

            _isWashUHousingDictionary = _intDbContext.SISFlexData.AsNoTracking()
                .Where(t => t.sisId > 0)
                .Select(item => new { Key = item.sisId.ToString(), Value = item.isWashuHousing })
                .Distinct()
                .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);

            _isLoftHousingDictionary = _intDbContext.SISFlexData.AsNoTracking()
                .Where(t => t.sisId > 0)
                .Select(item => new { Key = item.sisId.ToString(), Value = item.isLoftsHousing })
                .Distinct()
                .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);

            _complexNameDictionary = _intDbContext.SISFlexData.AsNoTracking()
                .Where(t => t.sisId > 0)
                .Select(item => new { Key = item.sisId.ToString(), Value = item.complexName })
                .Distinct()
                .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);

            _isFreshmanDictionary = _intDbContext.SISFlexData.AsNoTracking()
               .Where(t => t.sisId > 0)
               .Select(item => new { Key = item.sisId.ToString(), Value = item.isFreshman })
               .Distinct()
               .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);
        }
        #endregion

        #region CreateStudentMergeData
        public T2FlexMap CreateStudentMergeData(T2FlexStudent s, string action)
        {
            string yearCode = string.Empty;
            if (_yearCodeDictionary.TryGetValue(s.TertiaryID, out string yearCodeData))
                yearCode = yearCodeData;

            string sisId = string.Empty;
            if (_sisIdDictionary.TryGetValue(s.TertiaryID, out string sisIdData))
                sisId = sisIdData;

            string gradUndergrad = string.Empty;
            if (_gradUndergradDictionary.TryGetValue(s.TertiaryID, out string gradUndergradData))
                gradUndergrad = gradUndergradData;

            string isWashUHousing = string.Empty;
            if (_isWashUHousingDictionary.TryGetValue(s.TertiaryID, out string isWashUHousingData))
                isWashUHousing = isWashUHousingData;

            string isLoftHousing = string.Empty;
            if (_isLoftHousingDictionary.TryGetValue(s.TertiaryID, out string isLoftHousingData))
                isLoftHousing = isLoftHousingData;

            string complexName = string.Empty;
            if (_complexNameDictionary.TryGetValue(s.TertiaryID, out string complexNameData))
                complexName = complexNameData;

            string isFreshman = string.Empty;
            if (_isFreshmanDictionary.TryGetValue(s.TertiaryID, out string isFreshmanData))
                isFreshman = isFreshmanData;

            return new T2FlexMap
            {
                AddressCity = s.AddressCity,
                AddressPostalCode = s.AddressPostalCode,
                AddressPrimaryStreet = s.AddressPrimaryStreet,
                AddressSecondaryStreet = s.AddressSecondaryStreet,
                AddressStartDate = _t2FlexDefaultOptions.T2_Default_ADDRESSSTARTDATE,
                AddressState = s.AddressState,
                AddressSuiteApartment = s.AddressSuiteApartment,
                AddressType = s.AddressType,
                EmailAddress = _t2FlexDefaultOptions.T2_Default_EMAILADDRESSTYPE,
                ENTCampus = s.ENTCampus,
                ENTRole = s.ENTRole,
                ENTStatus = s.ENTStatus,
                FirstName = s.FirstName,
                LastName = s.LastName,
                MiddleName = s.MiddleName,
                Phone1 = s.Phone1,
                Phone2 = s.Phone2,
                Phone3 = s.Phone3,
                PrimaryID = s.PrimaryID,
                SecondaryID = string.Empty,
                SubClassification = string.Empty,
                Suffix = s.Suffix,
                TertiaryID = s.TertiaryID,
                T2FlexType = s.T2FlexType,
                PrimeDivCode = s.PrimeDivCode,
                YearCode = yearCode,
                SISID = sisId,
                GRADUNDERGRAD = gradUndergrad,
                ISWASHUHOUSING = isWashUHousing,
                ISLOFTHOUSING = isLoftHousing,
                COMPLEXNAME = complexName,
                ISFRESHMAN = isFreshman
            };
        }
        #endregion
    }
}

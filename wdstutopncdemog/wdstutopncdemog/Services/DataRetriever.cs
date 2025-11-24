using Microsoft.Extensions.Options;
using EA.Mulesoft.Models;
using EA.Mulesoft.Services;
using EA.Mulesoft.Providers;
using wdstutopncdemog.Data;
using wdstutopncdemog.Options;
using EA.Mulesoft.Models.Domain;

namespace wdstutopncdemog.Services;

public interface IDataRetriever
{
    public void PopulateAllData(string correlationId);
}

/// <summary>
/// This DataRetriever does most of the Extract work. It loads data in from MuleSoft, 
/// and also generates SQL lookup tables for each student record.
/// </summary>
public class DataRetriever : IDataRetriever
{
    #region api

    public void PopulateAllData(string correlationId)
    {
        SetCorrelation(correlationId);
        InitializeAcademicPeriod();

        // Loads data from mulesoft
        GetData(nameof(GetStudentsV2Async), () => GetStudentsV2Async(null, DateTime.Now));
        GetData(nameof(GetStudentHousingV2Async), () => GetStudentHousingV2Async());
        GetData(nameof(GetAcademicPeriodsAsync), () => GetAcademicPeriodsAsync());
        GetData(nameof(GetAcademicPeriodDetailsAsync), () => GetAcademicPeriodDetailsAsync());
        GetData(nameof(GetAthleticServiceV2Async), () => GetAthleticServiceV2Async());
        GetData(nameof(GetAcademicProgramsAsync), () => GetAcademicProgramsAsync());

        // Builds SQL tables for easy lookups
        ExecuteSql(GetPopulationFilteringCriteriaScript(), nameof(GetPopulationFilteringCriteriaScript));
        ExecuteSql(GetFirstAttendenceCriteriaScript(), nameof(GetFirstAttendenceCriteriaScript));
        ExecuteSql(GetHousingScript(), nameof(GetHousingScript));
        ExecuteSql(GetCreditHoursScript(), nameof(GetCreditHoursScript));
        ExecuteSql(GetAthleticsCriteriaScript(), nameof(GetAthleticsCriteriaScript));
        ExecuteSql(GetAcademicStatusScript(), nameof(GetAcademicStatusScript));
    }

    #endregion api

    #region construction

    private readonly ILogger<DataRetriever> _logger;
    private readonly IIntDbContext _intDbContext;
    private readonly IStudentProviderV2 _studentProviderV2;
    private readonly IAcademicPeriodsProvider _academicPeriodsProvider;
    private readonly IAcademicProgramProvider _academicProgramProvider;
    private readonly IAthleticTeamProvider _athleticTeamProvider;
    private readonly DRATaskOptions _draTaskOptions;
    private readonly ICAPApiService _capApiService;

    public DataRetriever(
        ILogger<DataRetriever> logger,
        IIntDbContext intDbContext,
        IStudentProviderV2 studentProviderV2,
        IAcademicPeriodsProvider academicPeriodsProvider,
        IAcademicProgramProvider academicProgramProvider,
        IAthleticTeamProvider athleticService,
        IOptions<DRATaskOptions> dRATaskOptions,
        IOptions<StudentFilterOptions> filterOptions,
        ICAPApiService capApiService)
    {
        _logger = logger;
        _intDbContext = intDbContext;
        _studentProviderV2 = studentProviderV2;
        _academicPeriodsProvider = academicPeriodsProvider;
        _academicProgramProvider = academicProgramProvider;
        _athleticTeamProvider = athleticService;
        _draTaskOptions = dRATaskOptions.Value;
        _capApiService = capApiService;

        _batchSize = filterOptions?.Value.BatchSize ?? 500;
    }

    private int _batchSize = 500;

    private string _correlationId = string.Empty;
    private string _academicPeriodId = string.Empty;

    #endregion construction

    #region endpointCalls

    private async Task<int> GetStudentsV2Async(DateTimeOffset? deltaFrom, DateTimeOffset? deltaTo)
    {

        var options = new StudentRequestOptionsV2
        {
            Count = _batchSize,
            api_datasource = "Azure"
        };

        var results = await _studentProviderV2.GetStudentsAsync(options, _intDbContext as IntDbContext);

        _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, Completed: {nameof(GetStudentsV2Async)}");
        return results;
    }

    void InitializeAcademicPeriod()
    {
        var result = _capApiService.GetIntKeyAcademicPeriods(
            _correlationId,
            "WDStutoPnCDemog",
            DateTime.Now.ToString("yyyy-MM-dd")
            ).GetAwaiter().GetResult();

        if (result.Error)
            throw new($"{nameof(IntKeyAcademicPeriodResult)} {result?.Message ?? ""}");

        _academicPeriodId = result?.Results?.FirstOrDefault()?.AcademicPeriodId ?? throw new Exception("Failed to retrieve academic period");
    }

    private async Task<int> GetStudentHousingV2Async()
        => await _studentProviderV2.GetStudentHousingAsync(new() { Count = _batchSize, }, _intDbContext as IntDbContext);
    private async Task<int> GetAthleticServiceV2Async()
        => await _athleticTeamProvider.GetAthleticTeamMembershipsAsync(new() { Count = _batchSize }, _intDbContext as IntDbContext);
    private async Task<int> GetAcademicProgramsAsync()
        => await _academicProgramProvider.GetAcademicProgramsAsync(new() { Count = _batchSize, }, _intDbContext as IntDbContext);
    private async Task<int> GetAcademicPeriodsAsync()
        => await _academicPeriodsProvider.GetAcademicPeriodsAsync(new() { Count = _batchSize }, _intDbContext as IntDbContext);
    private async Task<int> GetAcademicPeriodDetailsAsync()
        => await _academicPeriodsProvider.GetAcademicPeriodDetailsAsync(new() { Count = _batchSize }, _intDbContext as IntDbContext);

    #endregion endpointCalls

    #region members


    void SetCorrelation(string correlationId)
    {
        _correlationId = correlationId;
        _studentProviderV2.SetCorrelationId(correlationId);
        _academicPeriodsProvider.SetCorrelationId(correlationId);
        _academicProgramProvider.SetCorrelationId(correlationId);
        _athleticTeamProvider.SetCorrelationId(correlationId);
    }

    int ExecuteSql(string sql, string scriptName) =>
        _intDbContext.ExecuteSqlRaw(sql, scriptName);


    private int GetData(string methodName, Func<Task<int>> method, string failMsg = "Failed to get data")
    {
        try
        {
            _intDbContext.AddLastRunDate(_correlationId, methodName, DateTime.Now);
            _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, Starting: {methodName} at: {DateTime.Now}");

            var count = method.Invoke().GetAwaiter().GetResult();
            if (count < 1)
                throw new Exception($"{methodName}:{StudentService.STUDENT_FAIL}");

            _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, Completed: {methodName}, Count: {count}");

            return count;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"{_draTaskOptions.TaskID}, {_correlationId}, Method: {methodName} - {failMsg}, Exception: {ex}");
            throw;
        }
    }

    #endregion members

    #region SqlScripts
    public string GetPopulationFilteringCriteriaScript() => @$"
		DROP TABLE IF EXISTS #tmp_all;
		DROP TABLE IF EXISTS #tmp_activedan;
		DROP TABLE IF EXISTS #tmp_aps;
		DROP TABLE IF EXISTS #tmp_InactiveAPs;
		DROP TABLE IF EXISTS #tmp_allinactivedan;
		DROP TABLE IF EXISTS #tmp_inactivedan;
		DROP TABLE IF EXISTS #tmp_pncpopulation;
		DROP TABLE IF EXISTS #tmp_kmk_Sunrise_WDPnCPopulation;
		TRUNCATE TABLE [dbo].[WdPncFilteredStudents];

		SELECT 
			  s.StudentId
			, p.IsActive
			, p.IsCurrent
			, CAST(p.InactiveStatusDate AS DATE) InactiveStatusDate
			--, pos.ProgramofStudyType_id
			--, pos.StudentProgramofStudyRecordStatus_id
			, p.PrimaryProgramofStudyId
			, p.PrimaryCampus
			, p.PrimaryCoordinatingAU CoordAU
			--, pos.DeclareDate
		INTO #tmp_all
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.StudentProfile p ON s.StudentProfileId = p.Id
		JOIN [eamstudentV2].[AcademicRecordsforStudent] ar ON p.[PrimaryAcademicRecordId] = ar.StudentRecordId
		--JOIN eamstudentV2.[StudentProgramofStudy] pos ON p.PrimaryProgramofStudyId = pos.[ProgramofStudy_id] AND ar.Id = [AcademicRecordsforStudentId]				
		--WHERE PrimaryCampus = 'Danforth'			
		--AND p.PrimaryCoordinatingAU NOT LIKE '%DivisiON of Biology AND Biomedical Sciences%'
		ORDER BY 1

		SELECT * 
		INTO #tmp_activedan
		FROM #tmp_all 
		WHERE IsActive = 1			
		AND PrimaryCampus = 'Danforth'
		AND CoordAU NOT LIKE '%Division of Biology and Biomedical Sciences%'				

		SELECT 
			  p.AcademicPeriodId
			, p.StandardStartDate
			, p.StandardEndDate
			, ROW_NUMBER() OVER (ORDER BY p.StandardStartDate) AS RowNum	
		INTO #tmp_aps
		--FROM [kristinakarrenbrockmoziptofile_v3_dev].[eamacadperiod].[Periods] p
		FROM eamacadprddetail.PeriodDetails p
		WHERE p.StandardStartDate IS NOT NULL
		AND (AcademicPeriodId LIKE 'Spring_%' OR AcademicPeriodId LIKE 'Summer_%' OR AcademicPeriodId LIKE 'Fall_%')

		DECLARE @pncAcadPeriod AS VARCHAR(40)
		SET @pncAcadPeriod = '{_academicPeriodId}'
		SELECT * 
		INTO #tmp_InactiveAPs
		FROM #tmp_aps
		WHERE RowNum BETWEEN (SELECT RowNum-2 FROM #tmp_aps WHERE AcademicPeriodId = @pncAcadPeriod) 
					     AND (SELECT RowNum FROM #tmp_aps WHERE AcademicPeriodId = @pncAcadPeriod) 

		SELECT *
			, (
				SELECT AcademicPeriodId 
				FROM [eamacadperiod].[Periods] 
				WHERE InactiveStatusDate BETWEEN StandardStartDate AND StandardEndDate 
				AND (
					AcademicPeriodId LIKE 'Spring_%' OR 
					AcademicPeriodId LIKE 'Summer_%' OR 
					AcademicPeriodId LIKE 'Fall_%' )
				) InactiveStatusDate_AcadPeriod
		INTO #tmp_allinactivedan
		FROM #tmp_all 
		WHERE IsActive = 0				
		AND PrimaryCampus = 'Danforth'			
		AND CoordAU not like '%Division of Biology and Biomedical Sciences%' 

		SELECT *
		INTO #tmp_inactivedan
		FROM #tmp_allinactivedan
		WHERE InactiveStatusDate_AcadPeriod IN (SELECT AcademicPeriodId FROM #tmp_InactiveAPs)

		SELECT * INTO #tmp_pncpopulation
		FROM #tmp_inactivedan i 
		UNION
		SELECT *, NULL InactiveStatusDate_AcadPeriod FROM #tmp_activedan a 

		INSERT INTO [dbo].[WdPncFilteredStudents] (StudentId)
		SELECT DISTINCT StudentId 
		FROM #tmp_pncpopulation 
		;
	";

    public string GetStudentLanguagesScript() => @$"
		DROP TABLE IF EXISTS #tmp_lang
		TRUNCATE TABLE [dbo].[StudentLanguages]

		SELECT 
			  s.StudentId
			, COALESCE( (SELECT STUFF((
				 SELECT ',' + fl.Language
				  FROM eamstudentV2.Biographic b 
				  JOIN [eamstudentV2].FluentLanguages fl on fl.StudentBiographicV2Id = b.Id
				  WHERE b.Id = s.BiographicId
					FOR XML PATH('')
				 ), 1, 1, '')),'') PrimaryLanguages
		INTO #tmp_lang
		FROM eamstudentV2.StudentsV2 s
		ORDER BY 1

		INSERT INTO [dbo].[StudentLanguages] (StudentID, PrimaryLanguages)
			SELECT StudentID, PrimaryLanguages FROM #tmp_lang
		;
	";

    public string GetProgramCriteriaScript() => @$"
		TRUNCATE TABLE [dbo].[StudentPrograms]			
		INSERT INTO [dbo].[StudentPrograms](
			[StudentId],[IsActive],[IsCurrent],[SchoolCode],[WD_PrimeDiv],[Program],
			[Major1Status_id],[PrimaryProgramOfStudyStatus],[Major1Code],
			[Major1Description],[Major2Status],[Major2Code],[Major2Description])
		SELECT 
				s.StudentId, p.IsActive, p.IsCurrent
			, p.PrimaryAcademicUnit_id SchoolCode
			, LEFT(REPLACE(PrimaryProgramofStudyId,'POS_',''),2) WD_PrimeDiv
			, LEFT('('+ p.PrimaryAcademicLevel_id +') ' + p.[PrimaryCoordinatingAU],40) Program
			, pos1.StudentProgramofStudyRecordStatus_id Major1Status_id
			, pos1.StudentProgramofStudyRecordStatus PrimaryProgramOfStudyStatus 
			, REPLACE(p.PrimaryProgramofStudyId,'POS_','') Major1Code
			, p.PrimaryProgramofStudy Major1Description					
			, ( SELECT TOP(1) ISNULL(REPLACE(StudentProgramofStudyRecordStatus_id,'POS_',''),'') 
				FROM eamstudentV2.FinancialAidRecordforStudent fax 
				JOIN eamstudentV2.AcademicRecordsforStudent arx 
					ON arx.FinancialAidRecordforStudentDataId = fax.Id
				JOIN eamstudentV2.StudentProgramofStudy posx 
					ON arx.Id = posx.AcademicRecordsforStudentId
				WHERE fax.StudentV2StudentId = s.StudentId 
					AND posx.ProgramofStudyType_id = 'PROGRAM' 
					AND posx.StudentProgramofStudyRecordStatus_id = pos1.StudentProgramofStudyRecordStatus_id 
					AND posx.ProgramofStudy_id <> pos1.ProgramofStudy_id
				) Major2Status
			, ( SELECT TOP(1) ISNULL(REPLACE(ProgramofStudy_id,'POS_',''),'') 
				FROM eamstudentV2.FinancialAidRecordforStudent fax 
				JOIN eamstudentV2.AcademicRecordsforStudent arx 
					ON arx.FinancialAidRecordforStudentDataId = fax.Id
				JOIN eamstudentV2.StudentProgramofStudy posx 
					ON arx.Id = posx.AcademicRecordsforStudentId
				WHERE fax.StudentV2StudentId = s.StudentId 
					AND posx.ProgramofStudyType_id = 'PROGRAM' 
					AND posx.StudentProgramofStudyRecordStatus_id = pos1.StudentProgramofStudyRecordStatus_id 
					AND posx.ProgramofStudy_id <> pos1.ProgramofStudy_id
				) Major2Code
			, (	SELECT TOP(1) ISNULL(ProgramofStudy,'') 
				FROM eamstudentV2.FinancialAidRecordforStudent fax 
				JOIN eamstudentV2.AcademicRecordsforStudent arx 
					ON arx.FinancialAidRecordforStudentDataId = fax.Id
				JOIN eamstudentV2.StudentProgramofStudy posx 
					ON arx.Id = posx.AcademicRecordsforStudentId
				WHERE fax.StudentV2StudentId = s.StudentId 
				AND posx.ProgramofStudyType_id = 'PROGRAM' 
				AND posx.StudentProgramofStudyRecordStatus_id = pos1.StudentProgramofStudyRecordStatus_id 
				AND posx.ProgramofStudy_id <> pos1.ProgramofStudy_id
				) Major2Description
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.StudentProfile p 
			ON s.StudentProfileId = p.Id
		JOIN eamstudentV2.AcademicRecordsforStudent ar 
			ON p.PrimaryAcademicRecordId = ar.StudentRecordId
		JOIN eamstudentV2.StudentProgramofStudy pos1 
			ON ar.Id = pos1.AcademicRecordsforStudentId 
			AND pos1.ProgramofStudy_id = p.PrimaryProgramofStudyId
		ORDER BY 1
		;
	";

    public string GetEthnicitiesCriteriaScript() => @$"
		TRUNCATE TABLE [dbo].[StudentEthnicities]

		INSERT INTO [dbo].[StudentEthnicities] (
			StudentId, IsHispanic, IsNativeAmerican, IsAsian, IsBlack, 
			IsPacificIslander, IsWhite, IsNonResident, IsNotReported, EthnicityCode)
		SELECT 
			  s.StudentId
			, CASE WHEN deh.Ethnicity IS NULL THEN 0 ELSE 1 END IsHispanic          
			, CASE WHEN dena.Ethnicity IS NULL THEN 0 ELSE 1 END IsNativeAmerican    
			, CASE WHEN dea.Ethnicity IS NULL THEN 0 ELSE 1 END IsAsian              
			, CASE WHEN deb.Ethnicity IS NULL THEN 0 ELSE 1 END IsBlack            
			, CASE WHEN depi.Ethnicity IS NULL THEN 0 ELSE 1 END IsPacificIslander  
			, CASE WHEN dew.Ethnicity IS NULL THEN 0 ELSE 1 END IsWhite                  
			, CASE WHEN dc.CitizenshipStatusCode IS NULL THEN 0 ELSE 1 END IsNonResident 
			, CASE WHEN denr.Ethnicity IS NULL THEN 0 ELSE 1 END IsNotReported            
			, CASE 
				WHEN dec.EthnicityCat = 1 THEN '2135-2' 
				WHEN dec.EthnicityCat = 0 AND denr.Ethnicity IS NULL THEN '2186-5' 
				ELSE 'UNK' 
				END EthnicityCode
		FROM eamstudentV2.StudentsV2 s
		JOIN eamstudentV2.Demographic d 
			ON s.DemographicId = d.Id
		LEFT JOIN eamstudentV2.StudentEthnicityCategory dec 
			ON d.EthnicCategoryId = dec.Id
		LEFT JOIN eamstudentV2.Citizenship dc  
			ON d.Id = dc.StudentDemographicV2Id 
			AND dc.CitizenshipStatusCode = 'Non-resident_Alien_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity deh  
			ON d.Id = deh.StudentDemographicV2Id 
			AND deh.Ethnicity = 'Hispanic_or_Latino_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity dena  
			ON d.Id = dena.StudentDemographicV2Id 
			AND dena.Ethnicity = 'American_Indian_or_Alaska_Native_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity dea  
			ON d.Id = dea.StudentDemographicV2Id 
			AND dea.Ethnicity = 'Asian_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity deb  
			ON d.Id = deb.StudentDemographicV2Id 
			AND deb.Ethnicity = 'Black_or_African_American_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity depi  
			ON d.Id = depi.StudentDemographicV2Id 
			AND depi.Ethnicity = 'Native_Hawaiian_or_Other_Pacific_Islander_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity dew  
			ON d.Id = dew.StudentDemographicV2Id 
			AND dew.Ethnicity = 'White_United_States_of_America'
		LEFT JOIN eamstudentV2.StudentEthnicity denr  
			ON d.Id = denr.StudentDemographicV2Id	
			AND denr.Ethnicity = 'Not_Specified_United_States_of_America'
		ORDER BY s.StudentId
		;
	";

    public string GetAthleticsCriteriaScript() => @$"
		DROP TABLE IF EXISTS #tmp_at
		TRUNCATE TABLE [dbo].[StudentAthletics];
		DECLARE @StartDate DATE
		DECLARE @EndDate DATE

		SELECT 
			  @StartDate = MIN(StandardStartDate)
			, @EndDate = MAX(standardEndDate)
		FROM [eamacadprddetail].[PeriodDetails] d
		WHERE IsStandard = 1
		AND AcademicYear = (
			SELECT AcademicYear
			FROM [eamacadprddetail].[PeriodDetails] d
			WHERE AcademicPeriodId = '{_academicPeriodId}'
		)  

		SELECT 
			  s.StudentId
			, m.AcademicRecordId
			, m.AthleticTeamId
			, d.EffectiveDate
			, ROW_NUMBER() OVER (PARTITION BY m.AcademicRecordId ORDER BY d.EffectiveDate, d.AthleticTeamMembershipId) AS RowNum 
		INTO #tmp_at
		FROM eamstudentV2.StudentsV2 s
		JOIN eamstudentV2.FinancialAidRecordforStudent fa 
			ON fa.StudentV2StudentId = s.StudentId
		JOIN eamstudentV2.AcademicRecordsforStudent ar 
			ON ar.FinancialAidRecordforStudentDataId = fa.Id
		JOIN eamathmember.AthleticTeamMemberships m 
			ON m.AcademicRecordId = ar.StudentRecordId
		JOIN eamathmember.AthleticMembershipData d 
			ON m.Id = d.AthleticTeamMembershipId
		WHERE d.StatusId = 'Active' 
		AND d.AssignmentTypeId = 'ADD' 
		AND CAST(d.EffectiveDate AS DATE) BETWEEN @StartDate AND @EndDate

		INSERT INTO[dbo].[StudentAthletics] (StudentId, IsAthlete, SportsCode1, SportsCode2, SportsCode3)
		SELECT 
			  s.StudentId
			, CASE WHEN ath.StudentId IS NOT NULL THEN 1 ELSE 0 END IsAthlete
			, ISNULL(ath.AthleticTeamId,'') SportsCode1
			, ISNULL(ath2.AthleticTeamId,'') SportsCode2
			, ISNULL(ath3.AthleticTeamId,'') SportsCode3
		FROM eamstudentV2.StudentsV2 s
		LEFT JOIN #tmp_at ath 
			ON ath.StudentId = s.StudentId AND ath.RowNum = 1
		LEFT JOIN #tmp_at ath2 
			ON ath2.StudentId = s.StudentId AND ath2.RowNum = 2
		LEFT JOIN #tmp_at ath3 
			ON ath3.StudentId = s.StudentId AND ath3.RowNum = 3
		;
	";

    public string GetEmergencyContactCriteriaScript() => @$"
		DROP TABLE IF EXISTS #tmp_ec1
		TRUNCATE TABLE [dbo].[StudentEmergencyContacts]

		;WITH ec_cte AS (SELECT [StudentV2StudentId], sff.StudentProxy, COALESCE(sff.StudentProxyRelationshipId,
		(SELECT STUFF((
					SELECT ',' + RelationshipTypeid
					FROM [eamstudentV2].[StudentProxyRelationshipTypes] rt 
					WHERE rt.RelationshipTypeId <> 'Emergency Contact' AND rt.StudentFriendsandFamilyDataId = sprt.StudentFriendsandFamilyDataId 
					FOR XML PATH('')
					), 1, 1, '')),'Unknown') StudentProxyRelationshipId 
		, RelationshipTypeId
		, sff.ContactId
		, ROW_NUMBER() OVER (PARTITION BY [StudentV2StudentId] ORDER BY sff.Id) AS RowNum	--This IS WHERE we number the EmerContact
		FROM eamstudentV2.StudentFriendsandFamily sff 
		JOIN eamstudentV2.StudentProxyRelationshipTypes sprt ON (StudentFriendsandFamilyDataId = sff.Id)
		WHERE RelationshipTypeId = 'Emergency Contact'
		)
		SELECT 
			  s.StudentId, p.IsActive, p.IsCurrent, ec_cte.StudentProxy EmerContactName		
			, StudentProxyRelationshipId EmerContactRelationship	
			, ISNULL((SELECT top(1) AddressLine1 FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerAddress1
			, ISNULL((SELECT top(1) AddressLine2 FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerAddress2
			, ISNULL((SELECT top(1) AddressLine3 FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerAddress3
			, ISNULL((SELECT top(1) AddressLine4 FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerAddress4
			, ISNULL((SELECT top(1) City FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerCity
			, ISNULL((SELECT top(1) StateProvinceCode FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerState
			, ISNULL((SELECT top(1) PostalCode FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerZip
			, ISNULL((SELECT top(1) CountryCode FROM eamstudentV2.Addresses adr WHERE adr.StudentContactV2Id = ec_cte.ContactId AND adr.PrimaryIndicator = 1 ORDER BY AddressEffectiveDate desc, Id),'') EmerCountry
			, ISNULL(phn.Number,'') EmerPhone		
			, ISNULL(mphn.Number,'') EmerMobilePhone			
			, ISNULL(eml.EmailAddress,'') EmerEmail					
		INTO #tmp_ec1
		FROM eamstudentV2.StudentsV2 s
		JOIN eamstudentV2.StudentProfile p ON s.StudentProfileId = p.Id
		LEFT JOIN ec_cte 
			ON ec_cte.[StudentV2StudentId] = s.StudentId
		LEFT JOIN eamstudentV2.PhoneNumbers phn 
			ON phn.StudentContactV2Id = ec_cte.ContactId AND phn.PrimaryIndicator = 1 AND phn.DeviceType = 'Landline'
		LEFT JOIN eamstudentV2.PhoneNumbers mphn 
			ON mphn.StudentContactV2Id = ec_cte.ContactId AND mphn.DeviceType = 'Mobile' AND mphn.PrimaryIndicator = 1
		LEFT JOIN eamstudentV2.Emails eml 
			ON eml.StudentContactV2Id = ec_cte.ContactId AND eml.PrimaryIndicator = 1

		INSERT INTO [dbo].[StudentEmergencyContacts] (
			  [StudentId], [IsActive], [IsCurrent], [EmerContactName], [EmerContactRelationship]
			, [EmerAddress1], [EmerAddress2], [EmerAddress3], [EmerAddress4], [EmerCity]
			, [EmerState], [EmerZip], [EmerCountry], [EmerPhone], [EmerMobilePhone], [EmerEmail])
		SELECT 
			  [StudentId], [IsActive], [IsCurrent], [EmerContactName], [EmerContactRelationship]
			, [EmerAddress1], [EmerAddress2], [EmerAddress3], [EmerAddress4], [EmerCity]
			, [EmerState], [EmerZip], [EmerCountry], [EmerPhone], [EmerMobilePhone], [EmerEmail]
		FROM #tmp_ec1
		;
	";

    public string GetFirstAttendenceCriteriaScript() => @$"
		DROP TABLE IF EXISTS #tmp_Xwalk
		TRUNCATE TABLE [dbo].[StudentFirstAttendenceRecords]

		INSERT INTO [dbo].[StudentFirstAttendenceRecords](StudentId, FirstAttendanceDate)
		SELECT DISTINCT 
			  s.StudentId StudentId
			, CAST( x2.StartDate as Date) FirstAttendanceDate -- was X_FirstAttendanceDate 
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.StudentProfile p 
			ON s.StudentProfileId = p.Id
		JOIN eamacadprddetail.PeriodDetails x 
			ON CAST(p.FirstAttendanceDate as DATE) = CAST(x.StartDate as DATE) 
			AND x.IsStandard = 1
		LEFT JOIN eamacadprddetail.PeriodDetails x2 
			ON REPLACE(ISNULL(
					x.StandardAcademicPeriodId,
					(SELECT TOP(1) AcademicPeriodId FROM eamacadprddetail.PeriodDetails x3 WHERE x3.StartDate = x.StartDate)
				)
				,'Summer_'
				,'Fall_'
			) = x2.AcademicPeriodId
		ORDER BY 1
		;
	";

    public string GetStudentInternationalCriteriaScript() => @$"
		DROP TABLE IF EXISTS #tmp_foreign
		TRUNCATE TABLE [dbo].[StudentInternationalRecords]

		SELECT 
			StudentId, 
			CASE WHEN [Foreign] IS NOT NULL AND Domestic IS NULL 
				 THEN 1 ELSE 0 
				 END InternationalFlag
		INTO #tmp_foreign
		FROM 
		(SELECT 
			s.StudentId
			, ( SELECT top (1) 'Domestic'
				FROM eamstudentV2.Citizenship c WHERE s.DemographicId = c.StudentDemographicV2Id
				AND c.CitizenshipStatusCode NOT IN ('Non-resident_Alien_United_States_of_America','Non-Citizen_Resident_United_States_of_America')
			  ) Domestic
			, ( SELECT top (1) 'Foreign'
				FROM eamstudentV2.Citizenship c WHERE s.DemographicId = c.StudentDemographicV2Id
				AND c.CitizenshipStatusCode IN ('Non-resident_Alien_United_States_of_America','Non-Citizen_Resident_United_States_of_America')
			   ) [Foreign]
		FROM eamstudentV2.StudentsV2 s ) x
		ORDER BY 1

		INSERT INTO [dbo].[StudentInternationalRecords] (StudentId, InternationalFlag)
		SELECT StudentId, InternationalFlag
		FROM  #tmp_foreign 
		;
	";

    public string GetStudentPermLocalAddressesCriteriaScript() => @$"
		TRUNCATE TABLE [dbo].[StudentPermPhones];
		TRUNCATE TABLE [dbo].[StudentLocalPhones];
		TRUNCATE TABLE [dbo].[StudentPermAddresses];
		TRUNCATE TABLE [dbo].[StudentLocalAddresses];

		DROP TABLE IF EXISTS #tmp_allLandlines;
		DROP TABLE IF EXISTS #tmp_LandlineNonPrimary;
		DROP TABLE IF EXISTS #tmp_LandlinePrimary;
		DROP TABLE IF EXISTS #tmp_allMobiles
		DROP TABLE IF EXISTS #tmp_MobileNonPrimary;
		DROP TABLE IF EXISTS #tmp_MobilePrimary;
		DROP TABLE IF EXISTS #tmp_allHomeAddrs;
		DROP TABLE IF EXISTS #tmp_HomeNonPrimary;
		DROP TABLE IF EXISTS #tmp_HomePrimary;
		DROP TABLE IF EXISTS #tmp_allLocalAddrs;
		DROP TABLE IF EXISTS #tmp_LocalNonPrimary;
		DROP TABLE IF EXISTS #tmp_LocalPrimary;
		DROP TABLE IF EXISTS #tmp_InstAddr;

		SELECT s.StudentId,adr.*
		INTO #tmp_InstAddr
		FROM eamstudentV2.StudentsV2 s
		JOIN eamstudentV2.Addresses adr 
			ON adr.StudentContactV2Id = s.ContactId 
			AND adr.AddressType = 'INSTITUTIONAL' AND adr.PrimaryIndicator = 1

		SELECT s.StudentId,adr.*, au.UsageId
		INTO #tmp_LocalPrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.Addresses adr 
			ON adr.StudentContactV2Id = s.ContactId 
			AND adr.AddressType = 'HOME' 
			AND adr.PrimaryIndicator = 1
		JOIN eamstudentV2.AddressUsage au 
			ON au.StudentAddressV2Id = adr.Id
		WHERE au.UsageId = 'Student_Local_Address'

		SELECT ROW_NUMBER() OVER (PARTITION BY [StudentId] ORDER BY StudentId, CAST(AddressEffectiveDate AS DATE) DESC, adr.Id DESC) AS RowNum
			, s.StudentId,adr.*
			, au.UsageId
		INTO #tmp_LocalNonPrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.Addresses adr 
			ON adr.StudentContactV2Id = s.ContactId 
			AND adr.AddressType = 'HOME' 
			AND adr.PrimaryIndicator = 0
		JOIN eamstudentV2.AddressUsage au 
			ON au.StudentAddressV2Id = adr.Id
		WHERE au.UsageId = 'Student_Local_Address'

		SELECT 1 AS RowNum, *, '' UsageId 
		INTO #tmp_allLocalAddrs
		FROM #tmp_InstAddr
		UNION
		SELECT 1 AS RowNum, * 
		FROM #tmp_LocalPrimary 
		WHERE StudentId NOT IN (SELECT StudentId FROM #tmp_InstAddr)
		UNION
		SELECT * 
		FROM #tmp_LocalNonPrimary lnp 
		WHERE StudentId NOT IN (SELECT StudentId FROM #tmp_InstAddr UNION SELECT StudentId FROM #tmp_LocalPrimary)
			AND lnp.RowNum = 1
		ORDER BY StudentId

		SELECT DISTINCT s.StudentId,adr.*
		INTO #tmp_HomePrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.Addresses adr 
			ON adr.StudentContactV2Id = s.ContactId 
			AND adr.AddressType = 'HOME' 
			AND adr.PrimaryIndicator = 1
		WHERE adr.Id NOT IN (SELECT au2.StudentAddressV2Id FROM  eamstudentV2.AddressUsage au2 WHERE au2.UsageId = 'Student_Local_Address') 
		ORDER BY StudentId

		SELECT 
			  ROW_NUMBER() OVER (PARTITION BY [StudentId] ORDER BY StudentId, CAST(AddressEffectiveDate AS DATE) DESC, adr.Id DESC) AS RowNum
			, s.StudentId,adr.*
		INTO #tmp_HomeNonPrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.Addresses adr 
			ON adr.StudentContactV2Id = s.ContactId 
			AND adr.AddressType = 'HOME' 
			AND adr.PrimaryIndicator = 0
		WHERE adr.Id NOT IN (SELECT au2.StudentAddressV2Id FROM  eamstudentV2.AddressUsage au2 WHERE au2.UsageId = 'Student_Local_Address') 

		SELECT 1 AS RowNum, * 
		INTO #tmp_allHomeAddrs
		FROM #tmp_HomePrimary 
		UNION
		SELECT  * 
		FROM #tmp_HomeNonPrimary lnp 
		WHERE StudentId NOT IN (SELECT StudentId FROM #tmp_HomePrimary )
			AND lnp.RowNum = 1
		ORDER BY StudentId

		SELECT DISTINCT s.StudentId,ph.*
		INTO #tmp_MobilePrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.PhoneNumbers ph 
			ON ph.StudentContactV2Id = s.ContactId 
			AND ph.PhoneType = 'HOME' 
			AND DeviceType = 'Mobile' 
			AND ph.PrimaryIndicator = 1
		ORDER BY StudentId

		SELECT 
			  ROW_NUMBER() OVER (PARTITION BY [StudentId] ORDER BY StudentId, ph.Id) AS RowNum
			, s.StudentId,ph.*
		INTO #tmp_MobileNonPrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.PhoneNumbers ph 
			ON ph.StudentContactV2Id = s.ContactId 
			AND ph.PhoneType = 'HOME' 
			AND DeviceType = 'Mobile' 
			AND ph.PrimaryIndicator = 0
		ORDER BY StudentId

		SELECT 1 AS RowNum, * 
		INTO #tmp_allMobiles
		FROM #tmp_MobilePrimary 
		UNION
		SELECT * 
		FROM #tmp_MobileNonPrimary mnp 
		WHERE StudentId NOT IN (SELECT StudentId FROM #tmp_MobilePrimary )
			AND mnp.RowNum = 1
		ORDER BY StudentId

		SELECT DISTINCT s.StudentId,ph.*
		INTO #tmp_LandlinePrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.PhoneNumbers ph 
			ON ph.StudentContactV2Id = s.ContactId 
			AND ph.PhoneType = 'HOME' 
			AND DeviceType = 'Landline' 
			AND ph.PrimaryIndicator = 1
		ORDER BY StudentId

		SELECT 
			  ROW_NUMBER() OVER (PARTITION BY [StudentId] ORDER BY StudentId, ph.Id) AS RowNum
			, s.StudentId,ph.*
		INTO #tmp_LandlineNonPrimary
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.PhoneNumbers ph 
			ON ph.StudentContactV2Id = s.ContactId 
			AND ph.PhoneType = 'HOME' 
			AND DeviceType = 'Landline' 
			AND ph.PrimaryIndicator = 0
		ORDER BY StudentId

		SELECT 1 AS RowNum, * 
		INTO #tmp_allLandlines
		FROM #tmp_LandlinePrimary 
		UNION
		SELECT  * 
		FROM #tmp_LandlineNonPrimary mnp 
		WHERE StudentId NOT IN (SELECT StudentId FROM #tmp_LandlinePrimary )
			AND mnp.RowNum = 1
		ORDER BY StudentId

		INSERT INTO [dbo].[StudentLocalAddresses] (
			  [Studentid], [AddressType], [PrimaryIndicator], [AddressLine1], [AddressLine2], [AddressLine3], [AddressLine4]
			, [AddressLine5], [City], [StateProvinceCode], [PostalCode], [CountryCode], [AddressStatus], [AddressEffectiveDate], [UsageId])
		SELECT 
			  s.Studentid, a.AddressType, a.PrimaryIndicator, a.AddressLine1, a.AddressLine2, a.AddressLine3, a.AddressLine4
			, a.AddressLine5, a.City, a.StateProvinceCode, a.PostalCode, a.CountryCode, a.AddressStatus, a.AddressEffectiveDate, a.UsageId
		FROM eamstudentV2.StudentsV2 s
		LEFT JOIN #tmp_allLocalAddrs a 
			ON s.StudentId = a.StudentId
		ORDER BY s.StudentId

		INSERT INTO [dbo].[StudentLocalPhones]([StudentId],[PhoneType],[DeviceType],[PrimaryIndicator],[Number])
		SELECT s.StudentId, m.PhoneType, m.DeviceType, m.PrimaryIndicator, m.Number
		FROM eamstudentV2.StudentsV2 s 
		LEFT JOIN #tmp_allMobiles m 
			ON s.StudentId = m.StudentId
		ORDER BY s.StudentId

		INSERT INTO [dbo].[StudentPermAddresses] (
			  [StudentId], [AddressType], [PrimaryIndicator], [AddressLine1], [AddressLine2], [AddressLine3], [AddressLine4]
			, [AddressLine5], [City], [StateProvinceCode], [PostalCode], [CountryCode], [AddressStatus], [AddressEffectiveDate])
		SELECT 
			  s.StudentId, a.AddressType, a.PrimaryIndicator, a.AddressLine1, a.AddressLine2, a.AddressLine3, a.AddressLine4
			, a.AddressLine5, a.City, a.StateProvinceCode, a.PostalCode, a.CountryCode, a.AddressStatus, a.AddressEffectiveDate 
		FROM eamstudentV2.StudentsV2 s 
		LEFT JOIN #tmp_allHomeAddrs a 
			ON s.StudentId = a.StudentId
		ORDER BY s.StudentId

		INSERT INTO [dbo].[StudentPermPhones]([StudentId],[PhoneType],[DeviceType],[PrimaryIndicator],[Number])
		SELECT s.StudentId, m.PhoneType, m.DeviceType, m.PrimaryIndicator, m.Number
		FROM eamstudentV2.StudentsV2 s 
		LEFT JOIN #tmp_allLandlines m 
			ON s.StudentId = m.StudentId
		ORDER BY s.StudentId
		;
	";

    public string GetHousingScript() => @$"
		TRUNCATE TABLE [dbo].[StudentHousingRecords]
		INSERT INTO [dbo].[StudentHousingRecords](StudentId, OnCampusResidentFlag, Residence)
		SELECT 
			  s.StudentId
			, CASE WHEN ha.StudentId IS NOT NULL THEN 1 ELSE 0 END OnCampusResidentFlag
			, ISNULL(ha.Location,'') Residence	
		FROM eamstudentV2.StudentsV2 s
		LEFT JOIN  [eamstudenthousing].[HousingAssignments] ha 
			ON s.StudentId = ha.StudentId
			AND ha.AcademicPeriodId = '{_academicPeriodId}'
			AND ha.AssignmentStatusId IN ('In_Room','Reserved')
		ORDER BY s.StudentId
		;
	";

    public string GetAcademicStatusScript() => @$"
		TRUNCATE TABLE [dbo].[StudentAcademicStatusCodes]
		INSERT INTO [dbo].[StudentAcademicStatusCodes] (StudentId, AcademicStatusCode, AcademicPeriodId)
		SELECT DISTINCT 
			  s.StudentId
			, CASE 
				WHEN p.IsActive = 0 
					AND pos.StudentProgramofStudyRecordStatus = 'COMPLETE' 
					AND CAST(InactiveStatusDate AS DATE) BETWEEN CAST(d.StartDate AS DATE) 
					AND DATEADD(month,1,CAST(d.StandardEndDate AS DATE)) 
					THEN 'Active' 
				WHEN p.IsCurrent = 0 
					THEN'Inactive' 
				WHEN p.IsActive = 1 
					AND [StudentProgramofStudyRecordStatus_id] = 'MATRICULATED' 
					AND CAST(pos.DeclareDate AS DATE) BETWEEN CAST(d.StandardStartDate AS DATE) 
					AND CAST(d.StandardEndDate AS DATE) 
					THEN 'Active'  
				WHEN p.IsActive = 1 
					AND [StudentProgramofStudyRecordStatus_id] = 'MATRICULATED' 
					THEN 'Future' 
				ELSE 'Active'
				END AcademicStatusCode
			    , '{_academicPeriodId}' AS AcademicPeriodId
		FROM eamstudentV2.StudentsV2 s 
		JOIN eamstudentV2.StudentProfile p 
			ON s.StudentProfileId = p.Id
		LEFT JOIN [eamstudentV2].AcademicRecordsforStudent ar 
			ON p.PrimaryAcademicRecordId = ar.StudentRecordId
		LEFT JOIN [eamstudentV2].[StudentProgramofStudy] pos 
			ON p.PrimaryProgramofStudyId = pos.ProgramofStudy_id	
			AND pos.AcademicRecordsforStudentId = ar.Id
		LEFT JOIN eamacadprddetail.PeriodDetails d 
			ON d.AcademicPeriodId = '{_academicPeriodId}'
			AND d.IsStandard = 1
		ORDER BY 1
		;
	";

    public string GetCreditHoursScript() => @$"
		TRUNCATE TABLE [dbo].[StudentCreditHours]
		INSERT INTO [dbo].[StudentCreditHours](StudentId, CreditHours)
		SELECT 
			  StudentId
			, CONVERT(DECIMAL(28, 26), SUM(Units)) CreditHours  
		FROM eamstudentV2.StudentsV2 s
		JOIN eamstudentV2.StudentProfile p 
			ON s.StudentProfileId = p.Id
		JOIN eamstudentV2.FinancialAidRecordforStudent fa 
			ON fa.StudentV2StudentId = s.StudentId
		JOIN eamstudentV2.AcademicRecordsforStudent ar 
			ON ar.FinancialAidRecordforStudentDataId = fa.Id
		JOIN eamstudentV2.Registrations r 
			ON r.AcademicRecordsforStudentId = ar.Id
		JOIN eamstudentV2.Courses c 
			ON c.RegistrationsId = r.Id 
			AND c.RegistrationStatusId = 'REGISTERED'
		WHERE r.AcademicPeriod_id IN (
			SELECT AcademicPeriodId 
			FROM eamacadprddetail.PeriodDetails pd 
			WHERE pd.StandardAcademicPeriodId = '{_academicPeriodId}' 
			AND pd.AcademicCalendar NOT LIKE '%Medicine%'
			)
		GROUP BY StudentId
		ORDER BY s.StudentId
		;
	";

    public string GetFilterDbForTestStudentsScript() => @$"
		DROP TABLE IF EXISTS #StudentIDs
		DROP TABLE IF EXISTS #Students
		DROP TABLE IF EXISTS #StudentHousingAssignments
		DROP TABLE IF EXISTS #ContactIDs
		DROP TABLE IF EXISTS #EmailAddresses
		DROP TABLE IF EXISTS #Demographics
		DROP TABLE IF EXISTS #Ethnicity
		DROP TABLE IF EXISTS #FinancialAidRecordforStudent
		DROP TABLE IF EXISTS #AcademicRecordsforStudent
		DROP TABLE IF EXISTS #StudentProgramofStudyRecords
		DROP TABLE IF EXISTS #EarnedCredentials
		DROP TABLE IF EXISTS #EducationalCredentials
		DROP TABLE IF EXISTS #Registrations
		DROP TABLE IF EXISTS #Courses
		DROP TABLE IF EXISTS #GovernmentIds
		DROP TABLE IF EXISTS #Names
		DROP TABLE IF EXISTS #StudentFriendsandFamily
		DROP TABLE IF EXISTS #StudentProxyRelationshipTypes
		DROP TABLE IF EXISTS #StudentProfile
		DROP TABLE IF EXISTS #Addresses
		DROP TABLE IF EXISTS #AddressUsage
		DROP TABLE IF EXISTS #PhoneNumbers
		DROP TABLE IF EXISTS #Biographic
		DROP TABLE IF EXISTS #LifeEvents
		DROP TABLE IF EXISTS #Genders
		DROP TABLE IF EXISTS #Citizenship
		DROP TABLE IF EXISTS #NameFriendsAndFamily
		DROP TABLE IF EXISTS #LocalNameDetail
		DROP TABLE IF EXISTS #Websites
		DROP TABLE IF EXISTS #FluentLanguages
		DROP TABLE IF EXISTS #StudentPrograms
		DROP TABLE IF EXISTS #StudentLanguages

		CREATE TABLE #StudentIDs (
			Id int
		);

		INSERT INTO #StudentIDs (Id)
		VALUES
			(142891), (275337), (440248), (446346), (474770), (485932), (487183), (487276),
			(487283), (488417), (490475), (493820), (494709), (496865), (497818), (505726),
			(506083), (508159), (510533), (510593), (511158), (513386), (513555), (515100),
			(516245), (518523), (518588), (520162), (520497), (521753), (524396), (600003);
		--SELECT * FROM #StudentIDs ORDER BY Id ASC

		SELECT *
		INTO #Students 
		FROM [eamstudentV2].[Studentsv2]
		WHERE StudentId IN  (SELECT Id FROM #StudentIDs)
		--SELECT * FROM #Students ORDER BY StudentId ASC

		SELECT *
		INTO #StudentLanguages 
		FROM [dbo].[StudentLanguages]
		WHERE StudentId IN  (SELECT Id FROM #StudentIDs)
		--SELECT * FROM #StudentLanguages ORDER BY StudentId ASC

		SELECT *
		INTO #StudentPrograms 
		FROM [dbo].[StudentPrograms]
		WHERE StudentId IN  (SELECT Id FROM #StudentIDs)
		--SELECT * FROM #StudentPrograms ORDER BY StudentId ASC

		SELECT Id
		INTO #StudentHousingAssignments 
		FROM [eamstudentV2].[StudentHousingAssignments]
		WHERE [StudentV2StudentId] IN  (SELECT Id FROM #StudentIDs)
		--SELECT * FROM #StudentHousingAssignments ORDER BY Id ASC

		SELECT Id
		INTO #ContactIDs 
		FROM [eamstudentV2].[Contact]
		WHERE [Id] IN  (SELECT ContactId FROM #Students)
		--SELECT * FROM #ContactIDs ORDER BY Id ASC

		SELECT *
		INTO #EmailAddresses 
		FROM [eamstudentV2].[Emails]
		WHERE [StudentContactV2Id] IN (SELECT Id FROM #ContactIDs)
		--SELECT * FROM #EmailAddresses ORDER BY Id ASC

		SELECT *
		INTO #Demographics 
		FROM [eamstudentV2].[Demographic]
		WHERE Id IN (SELECT DemographicId FROM #Students)
		--SELECT * FROM #Demographics ORDER BY Id ASC

		SELECT *
		INTO #Ethnicity 
		FROM [eamstudentV2].[StudentEthnicity]
		WHERE [StudentDemographicV2Id] IN (SELECT Id FROM #Demographics)
		--SELECT * FROM #Ethnicity ORDER BY Id ASC

		SELECT *
		INTO #FinancialAidRecordforStudent 
		FROM [eamstudentV2].[FinancialAidRecordforStudent]
		WHERE [StudentV2StudentId] IN (SELECT Id FROM #StudentIDs)-- or (SELECT StudentId FROM #Students)
		--SELECT * FROM #FinancialAidRecordforStudent ORDER BY Id ASC

		SELECT Id
		INTO #AcademicRecordsforStudent 
		FROM [eamstudentV2].[AcademicRecordsforStudent] 
		WHERE [FinancialAidRecordforStudentDataId] IN (SELECT Id FROM #FinancialAidRecordforStudent)
		--SELECT * FROM #AcademicRecordsforStudent ORDER BY Id ASC

		SELECT Id
		INTO #StudentProgramofStudyRecords 
		FROM [eamstudentV2].[StudentProgramofStudy] 
		WHERE [AcademicRecordsforStudentId] IN (SELECT Id FROM #AcademicRecordsforStudent)
		--SELECT * FROM #StudentProgramofStudyRecords ORDER BY Id ASC

		SELECT Id
		INTO #EarnedCredentials 
		FROM [eamstudentV2].[EarnedCredentials]
		WHERE [StudentProgramofStudyId] IN (SELECT Id FROM #StudentProgramofStudyRecords)
		--SELECT * FROM #EarnedCredentials ORDER BY Id ASC

		SELECT Id
		INTO #EducationalCredentials 
		FROM [eamstudentV2].[EducationalCredential]
		WHERE [StudentProgramofStudyId] IN (SELECT Id FROM #StudentProgramofStudyRecords)
		--SELECT * FROM #EducationalCredentials ORDER BY Id ASC

		SELECT Id
		INTO #Registrations 
		FROM [eamstudentV2].[Registrations]
		WHERE [AcademicRecordsforStudentId] IN (SELECT Id FROM #AcademicRecordsforStudent)
		--SELECT * FROM #Registrations ORDER BY Id ASC

		SELECT Id
		INTO #Courses 
		FROM [eamstudentV2].[Courses]
		WHERE [RegistrationsId] IN (SELECT Id FROM #Registrations)
		--SELECT * FROM #Registrations ORDER BY Id ASC

		SELECT *
		INTO #GovernmentIds 
		FROM [eamstudentV2].[GovernmentIds]
		WHERE [StudentV2StudentId] IN (SELECT Id FROM #StudentIDs)
		--SELECT * FROM #GovernmentIds ORDER BY Id ASC

		SELECT *
		INTO #Names 
		FROM [eamstudentV2].[Name]
		WHERE [Id] IN (SELECT NameId FROM #Students)
		--SELECT * FROM #Names ORDER BY Id ASC

		SELECT *
		INTO #StudentFriendsandFamily 
		FROM [eamstudentV2].[StudentFriendsandFamily]
		WHERE [ContactId] IN (SELECT Id FROM #ContactIDs)
		AND [StudentV2StudentId] IN (SELECT Id FROM #StudentIDs)
		--SELECT * FROM #StudentFriendsandFamily ORDER BY Id ASC

		SELECT *
		INTO #StudentProxyRelationshipTypes 
		FROM [eamstudentV2].[StudentProxyRelationshipTypes]
		WHERE [StudentFriendsandFamilyDataId] IN (SELECT Id FROM #StudentFriendsandFamily)
		--SELECT * FROM #StudentProxyRelationshipTypes ORDER BY Id ASC

		SELECT *
		INTO #StudentProfile 
		FROM [eamstudentV2].[StudentProfile]
		WHERE [Id] IN (SELECT [StudentProfileId] FROM #Students)
		--SELECT * FROM #StudentProfile ORDER BY Id ASC

		SELECT *
		INTO #Addresses 
		FROM [eamstudentV2].[Addresses]
		WHERE [StudentContactV2Id] IN (SELECT Id FROM #ContactIDs)
		--SELECT * FROM #Addresses ORDER BY Id ASC

		SELECT *
		INTO #AddressUsage 
		FROM [eamstudentV2].[AddressUsage]
		WHERE [StudentAddressV2Id] IN (SELECT Id FROM #Addresses)
		--SELECT * FROM #AddressUsage ORDER BY Id ASC

		SELECT *
		INTO #PhoneNumbers 
		FROM [eamstudentV2].[PhoneNumbers]
		WHERE [StudentContactV2Id] IN (SELECT Id FROM #ContactIDs)
		--SELECT * FROM #PhoneNumbers ORDER BY Id ASC

		SELECT *
		INTO #Biographic 
		FROM [eamstudentV2].[Biographic]
		WHERE [Id] IN (SELECT [BiographicId] FROM #Students)
		--SELECT * FROM #Biographic ORDER BY Id ASC

		SELECT *
		INTO #LifeEvents 
		FROM [eamstudentV2].[LifeEvents]
		WHERE [Id] IN (SELECT [LifeEventsId] FROM #Biographic)
		--SELECT * FROM #LifeEvents ORDER BY Id ASC

		SELECT *
		INTO #Genders 
		FROM [eamstudentV2].[Genders]
		WHERE [StudentBiographicV2Id] IN (SELECT [Id] FROM #Biographic)
		--SELECT * FROM #Genders ORDER BY Id ASC

		SELECT *
		INTO #Citizenship 
		FROM [eamstudentV2].[Citizenship]
		WHERE [StudentDemographicV2Id] IN (SELECT [Id] FROM #Demographics)
		--SELECT * FROM #Citizenship ORDER BY Id ASC

		SELECT *
		INTO #NameFriendsAndFamily 
		FROM [eamstudentV2].[NameFriendsAndFamily]
		WHERE [Id] IN (SELECT [NameFriendsAndFamilyId] FROM #StudentFriendsandFamily)
		--SELECT * FROM #NameFriendsAndFamily ORDER BY Id ASC

		SELECT *
		INTO #LocalNameDetail 
		FROM [eamstudentV2].[LocalNameDetail]
		WHERE [Id] IN (SELECT [LocalNameDetailId] FROM #Names)
		--SELECT * FROM #LocalNameDetail ORDER BY Id ASC

		SELECT *
		INTO #Websites 
		FROM [eamstudentV2].[StudentWebsite]
		WHERE [StudentContactV2Id] IN (SELECT Id FROM #ContactIDs)
		--SELECT * FROM #Websites ORDER BY Id ASC

		SELECT *
		INTO #FluentLanguages 
		FROM [eamstudentV2].[FluentLanguages]
		WHERE [StudentBiographicV2Id] IN (SELECT Id FROM #Biographic)
		--SELECT * FROM #FluentLanguages ORDER BY Id ASC

		DELETE FROM [dbo].[StudentAthletics] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentEmergencyContacts] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentEthnicities] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentFirstAttendenceRecords] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentHousingRecords] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentInternationalRecords] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentLanguages] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentLocalAddresses] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentLocalPhones] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentPermAddresses] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentPermPhones] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [dbo].[StudentPrograms] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)

		DELETE FROM [eamstudentV2].[EarnedCredentials] WHERE Id NOT IN (SELECT Id FROM #EarnedCredentials)
		DELETE FROM [eamstudentV2].[EducationalCredential] WHERE Id NOT IN (SELECT Id FROM #EducationalCredentials)
		DELETE FROM [eamstudentV2].[StudentProgramofStudy] WHERE Id NOT IN (SELECT Id FROM #StudentProgramofStudyRecords)
		DELETE FROM [eamstudentV2].[Emails] WHERE Id NOT IN (SELECT Id FROM #EmailAddresses)
		DELETE FROM [eamstudentV2].[Genders] WHERE Id NOT IN (SELECT Id FROM #Genders)
		DELETE FROM [eamstudentV2].[StudentProxyRelationshipTypes] WHERE Id NOT IN (SELECT Id FROM #StudentProxyRelationshipTypes)
		DELETE FROM [eamstudentV2].[StudentFriendsandFamily] WHERE Id NOT IN (SELECT Id FROM #StudentFriendsandFamily)
		DELETE FROM [eamstudentV2].[FluentLanguages] WHERE Id NOT IN (SELECT Id FROM #FluentLanguages)
		DELETE FROM [eamstudentV2].[StudentWebsite] WHERE Id NOT IN (SELECT Id FROM #Websites)
		DELETE FROM [eamstudentV2].[GovernmentIds] WHERE Id NOT IN (SELECT Id FROM #GovernmentIds)
		DELETE FROM [eamstudentV2].[PhoneNumbers] WHERE Id NOT IN (SELECT Id FROM #PhoneNumbers)
		DELETE FROM [eamstudentV2].[Citizenship] WHERE Id NOT IN (SELECT Id FROM #Citizenship)
		DELETE FROM [eamstudentV2].[StudentEthnicity] WHERE Id NOT IN (SELECT Id FROM #Ethnicity)
		DELETE FROM [eamstudentV2].[Courses] WHERE Id NOT IN (SELECT Id FROM #Courses)
		DELETE FROM [eamstudentV2].[Registrations] WHERE Id NOT IN (SELECT Id FROM #Registrations)
		DELETE FROM [eamstudentV2].[AcademicRecordsforStudent] WHERE Id NOT IN (SELECT Id FROM #AcademicRecordsforStudent)
		DELETE FROM [eamstudentV2].[FinancialAidRecordforStudent] WHERE Id NOT IN (SELECT Id FROM #FinancialAidRecordforStudent)
		DELETE FROM [eamstudentV2].[StudentFriendsandFamily] WHERE Id NOT IN (SELECT Id FROM #StudentFriendsandFamily)
		DELETE FROM [eamstudentV2].[NameFriendsAndFamily] WHERE Id NOT IN (SELECT Id FROM #NameFriendsAndFamily)
		DELETE FROM [eamstudentV2].[LocalNameDetail] WHERE Id NOT IN (SELECT Id FROM #LocalNameDetail)
		DELETE FROM [eamstudentV2].[AddressUsage] WHERE Id NOT IN (SELECT Id FROM #AddressUsage)
		DELETE FROM [eamstudentV2].[Addresses] WHERE Id NOT IN (SELECT Id FROM #Addresses)
		DELETE FROM [eamstudentV2].[StudentHousingAssignments] WHERE Id NOT IN (SELECT Id FROM #StudentHousingAssignments)
		DELETE FROM [eamstudentV2].[StudentsV2] WHERE StudentId NOT IN (SELECT Id FROM #StudentIDs)
		DELETE FROM [eamstudentV2].[Biographic] WHERE Id NOT IN (SELECT Id FROM #Biographic)
		DELETE FROM [eamstudentV2].[LifeEvents] WHERE Id NOT IN (SELECT Id FROM #LifeEvents)
		DELETE FROM [eamstudentV2].[Contact] WHERE Id NOT IN (SELECT Id FROM #ContactIDs)
		DELETE FROM [eamstudentV2].[StudentProfile] WHERE Id NOT IN (SELECT Id FROM #StudentProfile)
		DELETE FROM [eamstudentV2].[Name] WHERE Id NOT IN (SELECT Id FROM #Names)
		DELETE FROM [eamstudentV2].[Demographic] WHERE Id NOT IN (SELECT Id FROM #Demographics)
		;
	";
    #endregion SqlScripts
}

--SELECT	WorkerId,
--		0 as IsObsolete,
--		CURRENT_TIMESTAMP as CreatedDate
--FROM [eamworker].[Workers] WITH (NOLOCK)
--ORDER BY WorkerId

--SELECT [WorkerId]
--      ,CURRENT_TIMESTAMP as [EffectiveDate]
--      ,'DRA' as [EffectiveReason]
--      ,0 as [IsObsolete]
--      ,0 as [IsOverride]
--      ,[UniversalId]
--FROM [eamworker].[Workers] WITH (NOLOCK)
--ORDER BY WorkerId

-- demographics
--SELECT worker.[WorkerId]
--      ,CURRENT_TIMESTAMP as [EffectiveDate]
--      ,'DRA' as [EffectiveReason]
--      ,0 as [IsObsolete]
--      ,0 as [IsOverride]
--      ,[name].Prefix
--	  ,[name].FirstName
--	  ,[name].MiddleName
--	  ,[name].LastName
--	  ,[name].Suffix
--      ,[name].PreferredPrefix
--	  ,[name].PreferredFirstName
--	  ,[name].PreferredMiddleName
--	  ,[name].PreferredLastName
--	  ,[name].PreferredSuffix
--	  ,[email].EmailAddress
--	  ,[profile].Campus
--FROM [eamworker].[Workers] worker WITH (NOLOCK)
--LEFT OUTER JOIN [eamworker].[Name] [name] WITH (NOLOCK) ON [name].[Id] = [worker].[NameId]
--LEFT OUTER JOIN [eamworker].[Contact] [contact] WITH (NOLOCK) ON [contact].[Id] = [worker].[ContactId] 
--LEFT OUTER JOIN [eamworker].[Email] [email] WITH (NOLOCK) ON [email].WorkerContactId = [contact].[Id] AND [email].EmailType = 'WORK' and PrimaryIndicator = 1
--LEFT OUTER JOIN [eamworker].[EmploymentProfile] [profile] WITH (NOLOCK) ON [profile].[Id] = [worker].[EmploymentProfileId]
--ORDER BY WorkerId

--declare @now datetimeoffset(7) = current_timestamp
--SELECT worker.[WorkerId]
--      ,@now as [EffectiveDate]
--      ,'DRA' as [EffectiveReason]
--      ,0 as [IsObsolete]
--      ,0 as [IsOverride]
--	  ,[profile].[Status]
--	  ,[profile].[WorkerType]
--	  ,[profile].[CostCenterHierarchyRollup]
--	  ,[profile].[WorkerPrimaryPositionType]
--FROM [eamworker].[Workers] worker WITH (NOLOCK)
--JOIN [eamworker].[EmploymentProfile] [profile] WITH (NOLOCK) ON [profile].[Id] = [worker].[EmploymentProfileId]
--ORDER BY WorkerId

--SELECT worker.[WorkerId]
--      ,@now as [EffectiveDate]
--	  ,[position].[PositionId]
--      ,0 as [IsObsolete]
--      ,0 as [IsOverride]
--	  ,[position].[PrimaryJobIndicator]
--	  ,[position].[EmployeeType]
--	  ,[position].[JobEffectiveDate]
--	  ,[position].[JobStatus]
--	  ,[position].[JobFTE]
--	  ,[position].[PayGroup]
--	  ,[position].[DisbursementPlanPeriodStartDate]
--	  ,[position].[DisbursementPlanPeriodEndDate]
--FROM [eamworker].[Workers] worker WITH (NOLOCK)
--JOIN [eamworker].[EmploymentPosition] [position] WITH (NOLOCK) ON [position].[EmploymentProfileId] = [worker].EmploymentProfileId
--ORDER BY WorkerId





--select top 1000 * FROM [eamworker].[Workers] WITH (NOLOCK) order by 1 
--select top 1000 * FROM [eamworker].[Name] order by 1
-- select top 1000 * FROM [eamworker].[Workers] WITH (NOLOCK) where nameid is null

-- select top 1000 * FROM [eamworker].[Workers] WITH (NOLOCK) where contactid is null
-- select top 1000 * from [eamworker].[Email]
--select top 1000 WorkerContactId, count(*) from [eamworker].[Email] 
--where email.EmailType = 'Work' and PrimaryIndicator = 1
--group by WorkerContactId having count(*) > 1

--select * from eamworker.Email where WorkerContactId = 4314


--SELECT TOP 1000 * FROM [eamworker].contact where not exists ( select * from eamworker.email where email.workercontactid = contact.id )


select top 1000 * from persondb_tint.staging.stagedworkers with (nolock)
select top 1000 * from persondb_tint.staging.stagedworkerids with (nolock)
select top 1000 * from persondb_tint.staging.StagedWorkerDemographics with (nolock)
select top 1000 * from persondb_tint.staging.StagedWorkerProfile with (nolock)
select top 1000 * from persondb_tint.staging.StagedWorkerProfilePostion with (nolock)



select
(select count(*) from persondb_tint.staging.stagedworkers with (nolock) ) as stagedWorkers,
(select count(*) from persondb_tint.staging.stagedworkerids with (nolock) ) as stagedWorkerIds,
(select count(*) from persondb_tint.staging.StagedWorkerDemographics with (nolock)) as stagedWorkerDemographics,
(select count(*) from persondb_tint.staging.StagedWorkerProfile with (nolock) ) as stagedWorkerProfile,
(select count(*) from persondb_tint.staging.StagedWorkerProfilePosition with (nolock) ) as stagedWorkerProfilePosition






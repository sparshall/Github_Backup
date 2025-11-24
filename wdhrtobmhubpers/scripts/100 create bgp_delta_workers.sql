USE [PeopleDB_TINT]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		s.foster
-- Create date: 01/23/2024
-- Description:	delta [eamworker].[*] into [PeopleDb].[dbo].[pdht_*]
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[bgp_delta_workers] 
	@correlationId nvarchar(max) = null
AS
BEGIN

SET NOCOUNT ON

-- presume success
DECLARE @errorCode INT = 0

-- for delta comparisons
DECLARE @nullInt INT = -1
DECLARE @nullBit INT = 0 -- these are never null in our db
DECLARE @nullDTO datetimeoffset(7) = datetimeoffsetfromparts(1853,2,22,0,0,0,0,0,0,0)

-- ==================================================
-- NOTES:
--	 1:	Because the views used by this procedure return only current,
--		it is important that all determinations are made before target tables
--		are updated.  This is why deltas are performed first, and then 
--		phase 6 commits all work.  
--
--	 2:	IsObsolete is honored by the views used by this procedure
-- ==================================================
-- Phase 1: delta workers that do not exist
--	     2: delta worker ids that do not exist or changed
--		 3: delta worker demographics that do not exist or changed
--		 4: delta worker employment profiles and positions that do not exist or changed
--		 5: change status of workers who disapeared from the source
--		 6: apply all changes in a single database transaction
--		 7: generate and return warning messages
-- ==================================================

-- working table
DECLARE @deltas TABLE (
	[BatchOrder] INT NOT NULL IDENTITY(1,1),
	[WorkerId] INT NULL,
	[AuditDate] datetimeoffset(7) NOT NULL DEFAULT CURRENT_TIMESTAMP,
	[AuditTarget] nvarchar(max) NULL,		-- thing touched
	[AuditAction] nvarchar(max) NULL,		-- what was done
	[AuditCorrelation] nvarchar(max) NULL	-- correlation to DRA / Incident
	)

-- messages to return to DRA for emailing
DECLARE @messages TABLE (
	[ID] INT NOT NULL IDENTITY(1,1),
	[WorkerId] INT NULL,
	[Level] nvarchar(max) NOT NULL,
	[Message] nvarchar(max) NOT NULL,
	[WhatToDo] nvarchar(max) NOT NULL
)

-- =========================================
-- Phase 1: delta workers that do not exist
-- =========================================
INSERT INTO @deltas (WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation )
SELECT	staged.WorkerId, staged.CreatedDate, 'pdht_workers','worker created',@correlationId
  FROM  [staging].[StagedWorkers] staged WITH (NOLOCK)
  WHERE NOT EXISTS (select * from [PeopleDb].dbo.[pdhv_workers] active  WITH (NOLOCK) where active.WorkerId = staged.WorkerId)

-- =========================================
-- Phase 2: delta workers ids
-- =========================================
INSERT INTO @deltas (WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation )
SELECT	staged.WorkerId, staged.EffectiveDate, 'pdht_worker_ids','worker ids updated',@correlationId
  FROM  [staging].[StagedWorkerIds] staged WITH (NOLOCK)
  LEFT OUTER JOIN [PeopleDb].dbo.[pdhv_worker_ids] active WITH (NOLOCK) ON active.WorkerId = staged.WorkerId
  WHERE COALESCE(active.IsOverride,0) = 0
	and (    COALESCE(active.WorkerId,@nullInt) <> COALESCE(staged.WorkerId,@nullInt)	    -- detect additions
		  OR COALESCE(active.UniversalId,@nullInt) <> COALESCE(staged.UniversalId,@nullInt)	-- detect changes
		)

-- =========================================
-- Phase 3: delta workers demographics
-- =========================================
INSERT INTO @deltas (WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation )
SELECT	staged.WorkerId, staged.EffectiveDate, 'pdht_worker_demographics','worker demographics updated',@correlationId
  FROM  [staging].[StagedWorkerDemographics] staged WITH (NOLOCK)
  LEFT OUTER JOIN [PeopleDb].dbo.[pdhv_worker_demographics] active WITH (NOLOCK) ON active.WorkerId = staged.WorkerId
  WHERE COALESCE(active.IsOverride,0) = 0
	and (    COALESCE(active.WorkerId,@nullInt) <> COALESCE(staged.WorkerId,@nullInt )	    -- detect additions
		  OR COALESCE(active.Prefix,'null') <> COALESCE(staged.Prefix,'null')	-- detect changes
		  OR COALESCE(active.FirstName,'null') <> COALESCE(staged.FirstName,'null')	
		  OR COALESCE(active.MiddleName,'null') <> COALESCE(staged.MiddleName,'null')	
		  OR COALESCE(active.LastName,'null') <> COALESCE(staged.LastName,'null')	
		  OR COALESCE(active.Suffix,'null') <> COALESCE(staged.Suffix,'null')	
		  OR COALESCE(active.PreferredPrefix,'null') <> COALESCE(staged.PreferredPrefix,'null')	
		  OR COALESCE(active.PreferredFirstName,'null') <> COALESCE(staged.PreferredFirstName,'null')	
		  OR COALESCE(active.PreferredMiddleName,'null') <> COALESCE(staged.PreferredMiddleName,'null')	
		  OR COALESCE(active.PreferredLastName,'null') <> COALESCE(staged.PreferredLastName,'null')	
		  OR COALESCE(active.PreferredSuffix,'null') <> COALESCE(staged.PreferredSuffix,'null')	
		  OR COALESCE(active.EmailAddress,'null') <> COALESCE(staged.EmailAddress,'null')	
		  OR COALESCE(active.Campus,'null') <> COALESCE(staged.Campus,'null')	
		)

-- =========================================
-- Phase 4: delta workers profile
-- =========================================
INSERT INTO @deltas (WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation )
SELECT	staged.WorkerId, staged.EffectiveDate, 'pdht_worker_profile','worker profile updated',@correlationId
  FROM  [staging].[StagedWorkerProfile] staged WITH (NOLOCK)
  LEFT OUTER JOIN [PeopleDb].dbo.[pdhv_worker_profile] active WITH (NOLOCK) ON active.WorkerId = staged.WorkerId
  WHERE COALESCE(active.IsOverride,0) = 0
	and (    COALESCE(active.WorkerId,@nullInt) <> COALESCE(staged.WorkerId,@nullInt)	    -- detect additions
		  OR COALESCE(active.Status,'null') <> COALESCE(staged.Status,'null')	-- detect changes
		  OR COALESCE(active.WorkerType,'null') <> COALESCE(staged.WorkerType,'null')	
		  OR COALESCE(active.CostCenterHierarchyRollup,'null') <> COALESCE(staged.CostCenterHierarchyRollup,'null')	
		  OR COALESCE(active.WorkerPrimaryPositionType,'null') <> COALESCE(staged.WorkerPrimaryPositionType,'null')	
		)

-- for profile position, use FULL OUTER JOIN on worker and position id.  
-- the full outer join ensures we see new or removed positions
-- use a CTE to get distint worker ids and treat as if the profile was updated
-- (because that's ultimatly what happened)
;WITH profilePositionCTE
 AS (
SELECT	staged.WorkerId, 
		staged.EffectiveDate as AuditDate, 
		'pdht_worker_profile' as AuditTarget,
		'worker profile updated' as AuditAction,
		@correlationId as AuditCorrelation
  FROM  [staging].[StagedWorkerProfilePosition] staged WITH (NOLOCK)
  FULL OUTER JOIN [PeopleDb].dbo.[pdhv_worker_profileposition] active WITH (NOLOCK) ON active.WorkerId = staged.WorkerId AND active.PositionId = staged.PositionId
  WHERE (    COALESCE(active.WorkerId,@nullInt) <> COALESCE(staged.WorkerId,@nullInt )	    -- detect additions
		  OR COALESCE(active.PositionId,'null') <> COALESCE(staged.PositionId,'null')	-- detect changes
		  OR COALESCE(active.PrimaryJobIndicator,'null') <> COALESCE(staged.PrimaryJobIndicator,'null')	-- detect changes
		  OR COALESCE(active.EmployeeType,'null') <> COALESCE(staged.EmployeeType,'null')	
		  OR COALESCE(active.JobEffectiveDate,@nullDTO) <> COALESCE(staged.JobEffectiveDate,@nullDTO)
		  OR COALESCE(active.JobStatus,'null') <> COALESCE(staged.JobStatus,'null')	
		  OR COALESCE(active.JobFTE,-1) <> COALESCE(staged.JobFTE,-1)	
		  OR COALESCE(active.PayGroup,'null') <> COALESCE(staged.PayGroup,'null')	
		  OR COALESCE(active.DisbursementPlanPeriodStartDate,@nullDTO) <> COALESCE(staged.DisbursementPlanPeriodStartDate,@nullDTO)	
		  OR COALESCE(active.DisbursementPlanPeriodEndDate,@nullDTO) <> COALESCE(staged.DisbursementPlanPeriodEndDate,@nullDTO)	
		)
 )
INSERT INTO @deltas (WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation )
SELECT	DISTINCT cte.WorkerId, cte.AuditDate, cte.AuditTarget, cte.AuditAction, cte.AuditCorrelation
  FROM  profilePositionCTE cte
 WHERE  NOT EXISTS ( SELECT * FROM @deltas delta WHERE delta.WorkerId = cte.WorkerId and delta.AuditTarget = 'pdht_worker_profile' )



-- =================================================
--	Phase 5: change status of workers who disapeared from the source
-- =================================================


-- =================================================
-- Phase 6: apply all changes in a single database transaction
-- =================================================
BEGIN TRANSACTION;

-- create new workers
INSERT	INTO [PeopleDB].[dbo].pdht_workers 
		(WorkerId, 
		CreatedDate)
SELECT	staged.WorkerId,
		staged.CreatedDate
  FROM	[staging].[StagedWorkers] staged
  JOIN	@deltas delta on delta.WorkerId = staged.WorkerId and delta.AuditTarget = 'pdht_workers'

-- insert new or changed worker ids
INSERT	INTO [PeopleDB].[dbo].pdht_worker_ids 
		(WorkerId, 
		EffectiveDate, 
		EffectiveReason, 
		UniversalId )
SELECT	staged.WorkerId,
		staged.EffectiveDate,
		staged.EffectiveReason,
		staged.UniversalId
  FROM	[staging].[StagedWorkerIds] staged
  JOIN	@deltas delta on delta.WorkerId = staged.WorkerId and delta.AuditTarget = 'pdht_worker_ids'

-- insert new or changed demographics
INSERT	INTO [PeopleDB].[dbo].pdht_worker_demographics 
		(WorkerId, 
		EffectiveDate, 
		EffectiveReason, 
		Prefix,
		FirstName,
		MiddleName,
		LastName,
		Suffix,
		PreferredPrefix,
		PreferredFirstName,
		PreferredMiddleName,
		PreferredLastName,
		PreferredSuffix,
		EMailAddress,
		Campus
		)
SELECT	staged.WorkerId,
		staged.EffectiveDate,
		staged.EffectiveReason,
		staged.Prefix,
		staged.FirstName,
		staged.MiddleName,
		staged.LastName,
		staged.Suffix,
		staged.PreferredPrefix,
		staged.PreferredFirstName,
		staged.PreferredMiddleName,
		staged.PreferredLastName,
		staged.PreferredSuffix,
		staged.EMailAddress,
		staged.Campus
  FROM	[staging].[StagedWorkerDemographics] staged
  JOIN	@deltas delta on delta.WorkerId = staged.WorkerId and delta.AuditTarget = 'pdht_worker_demographics'

-- insert new or changed worker profile
INSERT	INTO [PeopleDB].[dbo].pdht_worker_profile
		(WorkerId, 
		EffectiveDate, 
		EffectiveReason, 
		Status,
		WorkerType,
		CostCenterHierarchyRollup,
		WorkerPrimaryPositionType
		)
SELECT	staged.WorkerId,
		staged.EffectiveDate,
		staged.EffectiveReason,
		staged.Status,
		staged.WorkerType,
		staged.CostCenterHierarchyRollup,
		staged.WorkerPrimaryPositionType
  FROM	[staging].[StagedWorkerProfile] staged
  JOIN	@deltas delta on delta.WorkerId = staged.WorkerId and delta.AuditTarget = 'pdht_worker_profile'

-- insert new or changed worker profile postion (triggered by same target as profile...they are the same in this model)
INSERT	INTO [PeopleDB].[dbo].pdht_worker_profileposition
		(WorkerId, 
		EffectiveDate, 
		PositionId,
		PrimaryJobIndicator,
		EmployeeType,
		JobEffectiveDate,
		JobStatus,
		JobFTE,
		PayGroup,
		DisbursementPlanPeriodStartDate,
		DisbursementPlanPeriodEndDate
		)
SELECT	staged.WorkerId,
		staged.EffectiveDate,
		staged.PositionId,
		staged.PrimaryJobIndicator,
		staged.EmployeeType,
		staged.JobEffectiveDate,
		staged.JobStatus,
		staged.JobFTE,
		staged.PayGroup,
		staged.DisbursementPlanPeriodStartDate,
		staged.DisbursementPlanPeriodEndDate
  FROM	[staging].[StagedWorkerProfilePosition] staged
  JOIN	@deltas delta on delta.WorkerId = staged.WorkerId and delta.AuditTarget = 'pdht_worker_profile'

-- update audit
INSERT INTO [PeopleDB].[dbo].[pdht_worker_audit] (WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation)
     SELECT WorkerId, AuditDate, AuditTarget, AuditAction, AuditCorrelation
	   FROM @deltas
	  ORDER BY BatchOrder

-- =================================================
-- commit all work
COMMIT TRANSACTION;

-- =================================================
-- Phase 7: generate and return warning messages
-- =================================================

-- warn on any worker in this batch without an id
INSERT INTO @messages( WorkerId, Level, Message, WhatToDo )
SELECT DISTINCT delta.WorkerId, 'Warning (No Repeat)', 'This worker does not have a UniversalId', 'Resolve and monitor'
  FROM @deltas delta
  LEFT OUTER JOIN [PeopleDb].dbo.[pdhv_worker_ids] active WITH (NOLOCK) ON active.WorkerId = delta.WorkerId
  WHERE delta.AuditTarget in ('pdht_workers','pdht_worker_ids')
    AND active.UniversalId is null

-- return warnings as the result set for the procedure
SELECT * FROM @messages;


/***********************************************************************/
-- Evaluate results, commit/rollback, and raise errors as needed
--The Print statements allow autosys to capture failed conditions
/***********************************************************************/
EVAL_RESULTS:

IF @errorCode = 0
	BEGIN
		PRINT 'bgp_delta_workers: SUCCESS, Work Commited'
	END
ELSE
	BEGIN
		ROLLBACK TRANSACTION;
		PRINT 'bgp_delta_workers: FAILED, Work Rolled Back'
	END

-- return code (along with result set)
RETURN @errorCode

END
GO



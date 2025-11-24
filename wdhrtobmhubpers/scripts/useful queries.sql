use [PersonDB_Tint]
GO

-- EXECUTE [dbo].[bgp_delta_workers] 

SELECT TOP 100 * FROM [PeopleDB].DBO.pdht_worker_audit with (nolock) order by 1 desc, 2;
SELECT TOP 100 * FROM [PeopleDB].DBO.pdht_workers with (nolock) ORDER BY 1;
SELECT TOP 100 * FROM [PeopleDB].DBO.pdht_worker_ids with (nolock) ORDER BY 1;
SELECT TOP 100 * FROM [PeopleDB].DBO.pdht_worker_demographics with (nolock) ORDER BY 1;
SELECT TOP 100 * FROM [PeopleDB].DBO.pdht_worker_profile with (nolock) ORDER BY 1;
SELECT TOP 100 * FROM [PeopleDB].DBO.pdht_worker_profileposition with (nolock) ORDER BY 1;

select audittarget, count(*) from [PeopleDB].[dbo].[pdht_worker_audit] group by AuditTarget
select status, count(*) from [PeopleDB].[dbo].pdht_worker_profile group by status
select workertype, count(*) from [PeopleDB].[dbo].pdht_worker_profile group by WorkerType

--DELETE FROM [PeopleDB].DBO.pdht_worker_audit;
--DELETE FROM [PeopleDB].DBO.pdht_worker_profileposition;
--DELETE FROM [PeopleDB].DBO.pdht_worker_profile;
--DELETE FROM [PeopleDB].DBO.pdht_worker_demographics;
--DELETE FROM [PeopleDB].DBO.pdht_worker_ids;
--DELETE FROM [PeopleDB].DBO.pdht_workers;

--INSERT INTO [PeopleDb].[dbo].[pdht_workers] SELECT * FROM [PersonDB_TINT].staging.stagedworkers
--INSERT INTO [PeopleDb].[dbo].[pdht_worker_ids] SELECT * FROM [PersonDB_TINT].staging.stagedworkerids
--INSERT INTO [PeopleDb].[dbo].[pdht_worker_demographics] SELECT * FROM [PersonDB_TINT].staging.stagedworkerdemographics
--INSERT INTO [PeopleDb].[dbo].[pdht_worker_profile] SELECT * FROM [PersonDB_TINT].staging.stagedworkerprofile
--INSERT INTO [PeopleDb].[dbo].[pdht_worker_profileposition] SELECT * FROM [PersonDB_TINT].staging.stagedworkerprofileposition


--SELECT * FROM [peopledb].dbo.pdht_worker_ids where workerid = 525096
--SELECT * FROM [peopledb].dbo.pdht_worker_ids where UniversalId is null


--ID	WorkerId	Level	Message	WhatToDo
--1	525096	Warning (No Repeat)	This worker does not have a UniversalId	Resolve and monitor

--select * from [PeopleDB].dbo.pdht_worker_demographics where LastName = 'Foster' and firstname = 'Stephen'
--DELETE FROM [PeopleDB].DBO.pdht_worker_profileposition where WorkerId = 506473
--DELETE FROM [PeopleDB].DBO.pdht_worker_profile where WorkerId = 506473;
--DELETE FROM [PeopleDB].DBO.pdht_worker_demographics where WorkerId = 506473;
--DELETE FROM [PeopleDB].DBO.pdht_worker_ids where WorkerId = 506473;
--DELETE FROM [PeopleDB].DBO.pdht_workers where WorkerId = 506473;


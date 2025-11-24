/*
ACCOUNTS\WUIT-SVC-EA-CICD (needs access to both nonprod and prod)
ACCOUNTS\WUIT-SVC-EAINT-D1 (needs access to nonprod)
ACCOUNTS\WUIT-SVC-EAINT-T1 (needs access to nonprod)
ACCOUNTS\WUIT-SVC-EAINT-P1 (needs access to prod)

*/



/******CREATE ROLE [InstantID]******/

USE [BadgeMasterDB]
GO

IF DATABASE_PRINCIPAL_ID('InstantID') IS NULL CREATE ROLE [InstantID] AUTHORIZATION [dbo];
GRANT VIEW DEFINITION TO [InstantID]  AS [dbo];
--GRANT SELECT ON OBJECT::[dbo].[atv_wupeople_wustlkey]  TO [InstantID]  AS [dbo];
--GRANT VIEW DEFINITION ON OBJECT::[dbo].[atv_wupeople_wustlkey]  TO [InstantID]  AS [dbo];
GRANT UPDATE ON OBJECT::[dbo].[BadgeMaster]  TO [InstantID]  AS [dbo];
GRANT INSERT ON OBJECT::[dbo].[BadgeMaster]  TO [InstantID]  AS [dbo];
GRANT SELECT ON OBJECT::[dbo].[BadgeMaster]  TO [InstantID]  AS [dbo];
--GRANT SELECT ON OBJECT::[dbo].[Badgemaster_BC_CardNumber]  TO [InstantID]  AS [dbo];
GRANT DELETE ON OBJECT::[dbo].[BadgeMaster_Contractor]  TO [InstantID]  AS [dbo];
GRANT INSERT ON OBJECT::[dbo].[BadgeMaster_Contractor]  TO [InstantID]  AS [dbo];
GRANT SELECT ON OBJECT::[dbo].[BadgeMaster_Contractor]  TO [InstantID]  AS [dbo];
GRANT UPDATE ON OBJECT::[dbo].[BadgeMaster_Contractor]  TO [InstantID]  AS [dbo];
--GRANT EXECUTE ON OBJECT::[dbo].[udf_CloudCard_Basename]  TO [InstantID]  AS [dbo];
--GRANT EXECUTE ON OBJECT::[dbo].[bgp_badgemaster_cloudcard_update]  TO [InstantID]  AS [dbo];


/******CREATE SQL LOGIN [InstantID_User]******/
/* For security reasons the login is created with a random password. */

USE [master]
GO

CREATE LOGIN [InstantID_User] WITH PASSWORD=N'GiUWw7UrF76USCa6m+IsdrkBLveOxSxrZN2sFXa17vc=', DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english], CHECK_EXPIRATION=OFF, CHECK_POLICY=OFF
GO

USE [BadgeMasterDB]
GO

IF DATABASE_PRINCIPAL_ID('InstantID_User') IS NULL CREATE USER [InstantID_User] FOR LOGIN [InstantID_User] WITH DEFAULT_SCHEMA =  [dbo];
EXEC sp_addrolemember @rolename = 'InstantID', @membername = 'InstantID_User';
GRANT CONNECT TO [InstantID_User]  AS [dbo];


/******CREATE AD SERVICE ACCOUNT LOGIN [ACCOUNTS\WUIT-SVC-InstantID]******/

USE [master]
GO

CREATE LOGIN [ACCOUNTS\WUIT-SVC-InstantID] FROM WINDOWS WITH DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english]
GO


USE [BadgeMasterDB]
GO

IF DATABASE_PRINCIPAL_ID('ACCOUNTS\WUIT-SVC-InstantID') IS NULL CREATE USER [ACCOUNTS\WUIT-SVC-InstantID] FOR LOGIN [ACCOUNTS\WUIT-SVC-InstantID] WITH DEFAULT_SCHEMA =  [dbo];
EXEC sp_addrolemember @rolename = 'InstantID', @membername = 'ACCOUNTS\WUIT-SVC-InstantID';
GRANT CONNECT TO [ACCOUNTS\WUIT-SVC-InstantID]  AS [dbo];

GRANT SELECT ON OBJECT::[dbo].BadgeMaster  TO [InstantID_User] AS [dbo];
GRANT INSERT ON OBJECT::[dbo].BadgeMaster  TO [InstantID_User] AS [dbo];
GRANT UPDATE ON OBJECT::[dbo].BadgeMaster  TO [InstantID_User] AS [dbo];
GRANT DELETE ON OBJECT::[dbo].BadgeMaster  TO [InstantID_User] AS [dbo];

GRANT SELECT ON OBJECT::[dbo].BadgeMaster_Contractor  TO [InstantID_User] AS [dbo];
GRANT INSERT ON OBJECT::[dbo].BadgeMaster_Contractor  TO [InstantID_User] AS [dbo];
GRANT UPDATE ON OBJECT::[dbo].BadgeMaster_Contractor  TO [InstantID_User] AS [dbo];
GRANT DELETE ON OBJECT::[dbo].BadgeMaster_Contractor  TO [InstantID_User] AS [dbo];




/******CREATE AD SERVICE ACCOUNT LOGIN [ACCOUNTS\WUIT-SVC-EAINT-D1]******/

USE [master]
GO

CREATE LOGIN [ACCOUNTS\WUIT-SVC-EAINT-D1] FROM WINDOWS WITH DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english]
GO
CREATE SERVER ROLE [EA_Dev_ViewServProc]
GO
ALTER SERVER ROLE [EA_Dev_ViewServProc] ADD MEMBER [ACCOUNTS\WUIT-SVC-EAINT-D1]
GO

USE [BadgeMasterDB]
GO

IF DATABASE_PRINCIPAL_ID('RWExecute') IS NULL CREATE ROLE [RWExecute] AUTHORIZATION [dbo];
GRANT ALTER ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT VIEW DEFINITION ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT VIEW CHANGE TRACKING ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT EXECUTE ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT INSERT ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT REFERENCES ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT SELECT ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT TAKE OWNERSHIP ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT UPDATE ON SCHEMA::[dbo]  TO [RWExecute]  AS [dbo];
GRANT EXECUTE TO [RWExecute]  AS [dbo];

IF DATABASE_PRINCIPAL_ID('ACCOUNTS\WUIT-SVC-EAINT-D1') IS NULL CREATE USER [ACCOUNTS\WUIT-SVC-EAINT-D1] FOR LOGIN [ACCOUNTS\WUIT-SVC-EAINT-D1] WITH DEFAULT_SCHEMA =  [ACCOUNTS\WUIT-SVC-EAINT-D1];
GRANT CONNECT TO [ACCOUNTS\WUIT-SVC-EAINT-D1]  AS [dbo];
--GRANT ALTER ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-D1]  AS [dbo];
--GRANT INSERT ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-D1]  AS [dbo];
--GRANT SELECT ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-D1]  AS [dbo];
--GRANT UPDATE ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-D1]  AS [dbo];
--EXEC sp_addrolemember @rolename = 'db_datareader', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-D1';

EXEC sp_addrolemember @rolename = 'db_datareader', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-D1';
EXEC sp_addrolemember @rolename = 'db_datawriter', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-D1';
EXEC sp_addrolemember @rolename = 'db_ddladmin', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-D1';
EXEC sp_addrolemember @rolename = 'RWExecute', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-D1';

/******CREATE AD SERVICE ACCOUNT LOGIN [ACCOUNTS\WUIT-SVC-EAINT-T1]******/

USE [master]
GO

CREATE LOGIN [ACCOUNTS\WUIT-SVC-EAINT-T1] FROM WINDOWS WITH DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english]
GO

ALTER SERVER ROLE [EA_Dev_ViewServProc] ADD MEMBER [ACCOUNTS\WUIT-SVC-EAINT-T1]
GO


--USE [BadgeMasterDB]
--GO

--IF DATABASE_PRINCIPAL_ID('ACCOUNTS\WUIT-SVC-EAINT-T1') IS NULL CREATE USER [ACCOUNTS\WUIT-SVC-EAINT-T1] FOR LOGIN [ACCOUNTS\WUIT-SVC-EAINT-T1] WITH DEFAULT_SCHEMA =  [ACCOUNTS\WUIT-SVC-EAINT-T1];

--EXEC sp_addrolemember @rolename = 'db_datareader', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-T1';
--GRANT CONNECT TO [ACCOUNTS\WUIT-SVC-EAINT-T1]  AS [dbo];
--GRANT ALTER ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-T1]  AS [dbo];
--GRANT INSERT ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-T1]  AS [dbo];
--GRANT SELECT ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-T1]  AS [dbo];
--GRANT UPDATE ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-T1]  AS [dbo];

--EXEC sp_addrolemember @rolename = 'db_datareader', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-T1';
--EXEC sp_addrolemember @rolename = 'db_datawriter', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-T1';
--EXEC sp_addrolemember @rolename = 'db_ddladmin', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-T1';
--EXEC sp_addrolemember @rolename = 'RWExecute', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-T1';

--/******CREATE AD SERVICE ACCOUNT LOGIN [ACCOUNTS\WUIT-SVC-EAINT-P1]******/

--USE [master]
--GO

--CREATE LOGIN [ACCOUNTS\WUIT-SVC-EAINT-P1] FROM WINDOWS WITH DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english]
--GO


--USE [Student_Info]
--GO
USE [BadgeMasterDB]
IF DATABASE_PRINCIPAL_ID('ACCOUNTS\WUIT-SVC-EAINT-P1') IS NULL CREATE USER [ACCOUNTS\WUIT-SVC-EAINT-P1] FOR LOGIN [ACCOUNTS\WUIT-SVC-EAINT-P1] WITH DEFAULT_SCHEMA =  [ACCOUNTS\WUIT-SVC-EAINT-P1];
USE [BadgeMasterDB]
EXEC sp_addrolemember @rolename = 'db_datareader', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-P1';
EXEC sp_addrolemember @rolename = 'db_datawriter', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-P1';
EXEC sp_addrolemember @rolename = 'db_ddladmin', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-P1';
EXEC sp_addrolemember @rolename = 'RWExecute', @membername = 'ACCOUNTS\WUIT-SVC-EAINT-P1';

GRANT CONNECT TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];
GRANT ALTER ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];
GRANT INSERT ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];
GRANT SELECT ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];
GRANT UPDATE ON OBJECT::[dbo].[sb_np_last_run]  TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];

GRANT EXECUTE on OBJECT::[dbo].udf_CloudCard_Basename TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];
GRANT EXECUTE on OBJECT::[dbo].bgp_badgemaster_cloudcard_update TO [ACCOUNTS\WUIT-SVC-EAINT-P1]  AS [dbo];

GRANT EXECUTE on OBJECT::[dbo].udf_CloudCard_Basename TO [InstantID_User]  AS [dbo];
GRANT EXECUTE on OBJECT::[dbo].bgp_badgemaster_cloudcard_update TO [InstantID_User]  AS [dbo];



/******CREATE AD SERVICE ACCOUNT LOGIN [ACCOUNTS\wuit-svc-ea-cicd]******/

USE [master]
GO

CREATE LOGIN [ACCOUNTS\wuit-svc-ea-cicd] FROM WINDOWS WITH DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english]
GO

ALTER SERVER ROLE [EA_Dev_ViewServProc] ADD MEMBER [ACCOUNTS\wuit-svc-ea-cicd]
GO









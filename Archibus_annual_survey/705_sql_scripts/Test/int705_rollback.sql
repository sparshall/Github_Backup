USE [WusmArchibus]
GO
-- rollback scripts for deployment
/****** Object:  Table [afm].[wu_usage]    Script Date: 9/16/2024 1:57:11 PM ******/
-- drop 2 tables
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[[wu_emailtype]') AND type in (N'U'))
DROP TABLE [afm].[wu_emailtype]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[wu_wd_student]') AND type in (N'U'))
DROP TABLE [afm].[wu_wd_student]
GO
-- drop stored procedure
DROP PROCEDURE [afm].[wu_wd_student_load]

-- drop synonyms
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudent_students]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudent_students]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_studentsV2]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_studentsV2]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Name]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_Name]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Emails]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_Emails]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_StudentProfile]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_StudentProfile]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_StudentProfile]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_StudentProfile]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudent_students]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudent_students]
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_workers]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_workers]
GO
WAITFOR DELAY '00:00:02'

--2
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_phonenumber]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_phonenumber]
GO
WAITFOR DELAY '00:00:02'


--3
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_organization]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_organization]
GO
WAITFOR DELAY '00:00:02'

--4
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_name]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_name]
GO
WAITFOR DELAY '00:00:02'

--7
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentprofile]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_employmentprofile]
GO
WAITFOR DELAY '00:00:02'

--6
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentposition]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_employmentposition]
GO
WAITFOR DELAY '00:00:02'

--7
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_email]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_email]
GO
WAITFOR DELAY '00:00:02'

--8
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_contact]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamworker_contact]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudent_students]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamstudent_students] FOR [wdhrsistoarchperslDestination_Prod].[eamstudent].[Students]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_phonenumber]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_phonenumber] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[phonenumber]
GO
WAITFOR DELAY '00:00:02'


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_organization]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_organization] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[organization]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_workers]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_workers] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[Workers]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_name]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_name] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[name]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentprofile]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_employmentprofile] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[employmentprofile]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_employmentposition]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_employmentposition] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[employmentposition]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_email]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_email] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[email]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamworker_contact]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamworker_contact] FOR [wdhrsistoarchperslDestination_Prod].[eamworker].[contact]
GO
WAITFOR DELAY '00:00:02'

--if EXISts (select * from sys.procedures where name = 'wu_data_em_student_load')

--if EXISts (select * from sys.procedures where name = 'wu_data_update_control')
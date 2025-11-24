USE [WUSMArchibus]
GO

-- Scott Parshall
-- date updated 03/18/2024
-- drop and create Synonym's
--****************************************/

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 2/27/2024 8:29:56 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudent_students]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamstudent_students]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_studentsV2]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamstudentV2_studentsV2]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Name]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamstudentV2_Name]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Emails]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamstudentV2_Emails]
GO
WAITFOR DELAY '00:00:02'

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_StudentProfile]') AND type in (N'SN'))
DROP SYNONYM [afm].[eamstudentV2_StudentProfile]
GO
WAITFOR DELAY '00:00:02'
--select * from sys.synonyms



IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudent_students]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamstudent_students] FOR [wdhrstutoarchperslDestination_Prod].[eamstudent].[Students]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_studentsV2]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamstudentV2_studentsV2] FOR [wdhrstutoarchperslDestination_Prod].[eamstudentV2].[StudentsV2]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Name]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamstudentV2_Name] FOR [wdhrstutoarchperslDestination_Prod].[eamstudentV2].[Name]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Emails]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamstudentV2_Emails] FOR [wdhrstutoarchperslDestination_Prod].[eamstudentV2].[Emails]
GO
WAITFOR DELAY '00:00:02'

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_StudentProfile]') AND type in (N'SN'))
CREATE SYNONYM [afm].[eamstudentV2_StudentProfile] FOR [wdhrstutoarchperslDestination_Prod].[eamstudentV2].[StudentProfile]
GO
WAITFOR DELAY '00:00:02'



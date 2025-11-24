USE [WUSMArchibus]
GO

-- Scott Parshall
-- date updated 03/18/2024
-- drop and create Synonym's
-- test environment**********
--Set up variables
--****************************************/

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 2/27/2024 8:29:56 AM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudent_students]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudent_students]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_studentsV2]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_studentsV2]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Name]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_Name]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_Emails]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_Emails]
GO

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[afm].[eamstudentV2_StudentProfile]') AND type in (N'U'))
DROP SYNONYM [afm].[eamstudentV2_StudentProfile]
GO

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 2/27/2024 8:29:56 AM ******/
CREATE SYNONYM [afm].[eamstudent_students] FOR [wdhrsistoarchperslDestination_Test].[eamstudent].[Students]
GO

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 2/27/2024 8:29:56 AM ******/
CREATE SYNONYM [afm].[eamstudentV2_studentsV2] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[StudentsV2]
GO

CREATE SYNONYM [afm].[eamstudentV2_Name] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[Name]
GO

CREATE SYNONYM [afm].[eamstudentV2_Emails] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[Emails]
GO

CREATE SYNONYM [afm].[eamstudentV2_StudentProfile] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[StudentProfile]
GO



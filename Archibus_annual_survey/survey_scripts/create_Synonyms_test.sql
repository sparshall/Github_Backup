USE [WusmArchibus]
GO
-- Cost Centers 
/****** Object:  Synonym [afm].[eamorg_CostCenterHierarchy]    Script Date: 9/23/2024 8:45:12 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamorg_CostCenterHierarchy')
Begin
	DROP SYNONYM [afm].[eamorg_CostCenterHierarchy]
End
GO

/****** Object:  Synonym [afm].[eamorg_CostCenterHierarchy]    Script Date: 9/23/2024 8:45:12 AM ******/
CREATE SYNONYM [afm].[eamorg_CostCenterHierarchy] FOR [wdcchtoarchDestination_Test].[eamorg].[CostCenterHierarchy]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamorg_CostCenterHierarchyAttributes]    Script Date: 9/23/2024 8:46:30 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamorg_CostCenterHierarchyAttributes')
Begin
	DROP SYNONYM [afm].[eamorg_CostCenterHierarchyAttributes]
End


/****** Object:  Synonym [afm].[eamorg_CostCenterHierarchyAttributes]    Script Date: 9/23/2024 8:46:30 AM ******/
CREATE SYNONYM [afm].[eamorg_CostCenterHierarchyAttributes] FOR [wdcchtoarchDestination_Test].[eamorg].[CostCenterHierarchyAttributes]
GO
WAITFOR DELAY '00:00:02'

-- Students
/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 9/23/2024 8:48:06 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamstudent_students')
Begin
	DROP SYNONYM [afm].[eamstudent_students]
End

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 9/23/2024 8:48:06 AM ******/
CREATE SYNONYM [afm].[eamstudent_students] FOR [wdhrstutoarchperslDestination_Test].[eamstudent].[Students]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamstudentV2_Emails]    Script Date: 9/23/2024 8:48:52 AM ******/

if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamstudentV2_Emails')
Begin
	DROP SYNONYM [afm].[eamstudentV2_Emails]
End

/****** Object:  Synonym [afm].[eamstudentV2_Emails]    Script Date: 9/23/2024 8:48:52 AM ******/
CREATE SYNONYM [afm].[eamstudentV2_Emails] FOR [wdhrstutoarchperslDestination_Test].[eamstudentV2].[Emails]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamstudentV2_Name]    Script Date: 9/23/2024 8:50:33 AM ******/

if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamstudentV2_Name')
Begin
	DROP SYNONYM [afm].[eamstudentV2_Name]
End

/****** Object:  Synonym [afm].[eamstudentV2_Name]    Script Date: 9/23/2024 8:50:33 AM ******/
CREATE SYNONYM [afm].[eamstudentV2_Name] FOR [wdhrstutoarchperslDestination_Test].[eamstudentV2].[Name]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamstudentV2_StudentProfile]    Script Date: 9/23/2024 8:53:49 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamstudentV2_StudentProfile')
Begin
	DROP SYNONYM [afm].[eamstudentV2_StudentProfile]
End

/****** Object:  Synonym [afm].[eamstudentV2_StudentProfile]    Script Date: 9/23/2024 8:53:49 AM ******/
CREATE SYNONYM [afm].[eamstudentV2_StudentProfile] FOR [wdhrstutoarchperslDestination_Test].[eamstudentV2].[StudentProfile]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamstudentV2_studentsV2]    Script Date: 9/23/2024 8:57:24 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamstudentV2_studentsV2')
Begin
	DROP SYNONYM [afm].[eamstudentV2_studentsV2]
End

/****** Object:  Synonym [afm].[eamstudentV2_studentsV2]    Script Date: 9/23/2024 8:57:24 AM ******/
CREATE SYNONYM [afm].[eamstudentV2_studentsV2] FOR [wdhrstutoarchperslDestination_Test].[eamstudentV2].[StudentsV2]
GO
WAITFOR DELAY '00:00:02'

-- Workers

/****** Object:  Synonym [afm].[eamworker_contact]    Script Date: 9/23/2024 9:51:20 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamworker_contact')
Begin
	DROP SYNONYM [afm].[eamworker_contact]
End

/****** Object:  Synonym [afm].[eamworker_contact]    Script Date: 9/23/2024 9:51:20 AM ******/
CREATE SYNONYM [afm].[eamworker_contact] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[contact]
GO
WAITFOR DELAY '00:00:02'


/****** Object:  Synonym [afm].[eamworker_email]    Script Date: 9/23/2024 9:52:59 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamworker_email')
Begin
	DROP SYNONYM [afm].[eamworker_email]
End

/****** Object:  Synonym [afm].[eamworker_email]    Script Date: 9/23/2024 9:52:59 AM ******/
CREATE SYNONYM [afm].[eamworker_email] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[email]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamworker_employmentposition]    Script Date: 9/23/2024 9:54:35 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamworker_employmentposition')
Begin
	DROP SYNONYM [afm].[eamworker_employmentposition]
End

/****** Object:  Synonym [afm].[eamworker_employmentposition]    Script Date: 9/23/2024 9:54:35 AM ******/
CREATE SYNONYM [afm].[eamworker_employmentposition] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[employmentposition]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamworker_employmentprofile]    Script Date: 9/23/2024 9:56:24 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamworker_employmentprofile')
Begin
	DROP SYNONYM [afm].[eamworker_employmentprofile]
End

/****** Object:  Synonym [afm].[eamworker_employmentprofile]    Script Date: 9/23/2024 9:56:24 AM ******/
CREATE SYNONYM [afm].[eamworker_employmentprofile] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[employmentprofile]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamworker_name]    Script Date: 9/23/2024 9:57:54 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamworker_name')
Begin
	DROP SYNONYM [afm].[eamworker_name]
End

/****** Object:  Synonym [afm].[eamworker_name]    Script Date: 9/23/2024 9:57:54 AM ******/
CREATE SYNONYM [afm].[eamworker_name] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[name]
GO
WAITFOR DELAY '00:00:02'

/****** Object:  Synonym [afm].[eamworker_organization]    Script Date: 9/23/2024 10:00:42 AM ******/
if EXISTS(select * from sys.synonyms WITH (NOLOCK) where name = 'eamworker_organization')
Begin
	DROP SYNONYM [afm].[eamworker_organization]
End

/****** Object:  Synonym [afm].[eamworker_organization]    Script Date: 9/23/2024 10:00:42 AM ******/
CREATE SYNONYM [afm].[eamworker_organization] FOR [wdhrstutoarchperslDestination_Test].[eamworker].[organization]
GO
WAITFOR DELAY '00:00:02'


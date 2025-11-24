USE [WUSMArchibus]
GO

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 2/27/2024 8:29:56 AM ******/
DROP SYNONYM [afm].[eamstudent_students]
GO

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 2/27/2024 8:29:56 AM ******/
CREATE SYNONYM [afm].[eamstudentV2_studentV2] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[StudentsV2]
GO

CREATE SYNONYM [afm].[eamstudentV2_Name] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[Name]
GO

CREATE SYNONYM [afm].[eamstudentV2_Emails] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[Emails]
GO

CREATE SYNONYM [afm].[eamstudentV2_StudentProfile] FOR [wdhrsistoarchperslDestination_Test].[eamstudentV2].[StudentProfile]
GO



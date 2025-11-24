USE [WusmArchibus]
GO

/****** Object: 1  Synonym [afm].[eamworker_workers]    Script Date: 5/28/2024 8:41:26 AM ******/
DROP SYNONYM [afm].[eamworker_workers]
GO

/****** Object:  Synonym [afm].[eamworker_workers]    Script Date: 5/28/2024 8:41:26 AM ******/
CREATE SYNONYM [afm].[eamworker_workers] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[Workers]
GO

/****** Object: 2 Synonym [afm].[eamworker_phonenumber]    Script Date: 5/28/2024 8:41:16 AM ******/
DROP SYNONYM [afm].[eamworker_phonenumber]
GO

/****** Object:  Synonym [afm].[eamworker_phonenumber]    Script Date: 5/28/2024 8:41:16 AM ******/
CREATE SYNONYM [afm].[eamworker_phonenumber] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[phonenumber]
GO

/****** Object: 3 Synonym [afm].[eamworker_organization]    Script Date: 5/28/2024 8:41:04 AM ******/
DROP SYNONYM [afm].[eamworker_organization]
GO

/****** Object:  Synonym [afm].[eamworker_organization]    Script Date: 5/28/2024 8:41:04 AM ******/
CREATE SYNONYM [afm].[eamworker_organization] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[organization]
GO

/****** Object: 4 Synonym [afm].[eamworker_name]    Script Date: 5/28/2024 8:40:55 AM ******/
DROP SYNONYM [afm].[eamworker_name]
GO

/****** Object:  Synonym [afm].[eamworker_name]    Script Date: 5/28/2024 8:40:55 AM ******/
CREATE SYNONYM [afm].[eamworker_name] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[name]
GO

/****** Object: 5 Synonym [afm].[eamworker_employmentprofile]    Script Date: 5/28/2024 8:40:47 AM ******/
DROP SYNONYM [afm].[eamworker_employmentprofile]
GO

/****** Object:  Synonym [afm].[eamworker_employmentprofile]    Script Date: 5/28/2024 8:40:47 AM ******/
CREATE SYNONYM [afm].[eamworker_employmentprofile] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[employmentprofile]
GO

/****** Object: 6 Synonym [afm].[eamworker_employmentposition]    Script Date: 5/28/2024 8:40:39 AM ******/
DROP SYNONYM [afm].[eamworker_employmentposition]
GO

/****** Object:  Synonym [afm].[eamworker_employmentposition]    Script Date: 5/28/2024 8:40:39 AM ******/
CREATE SYNONYM [afm].[eamworker_employmentposition] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[employmentposition]
GO

/****** Object: 7 Synonym [afm].[eamworker_email]    Script Date: 5/28/2024 8:40:31 AM ******/
DROP SYNONYM [afm].[eamworker_email]
GO

/****** Object:  Synonym [afm].[eamworker_email]    Script Date: 5/28/2024 8:40:31 AM ******/
CREATE SYNONYM [afm].[eamworker_email] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[email]
GO


/****** Object: 8 Synonym [afm].[eamworker_contact]    Script Date: 5/28/2024 8:40:22 AM ******/
DROP SYNONYM [afm].[eamworker_contact]
GO

/****** Object:  Synonym [afm].[eamworker_contact]    Script Date: 5/28/2024 8:40:22 AM ******/
CREATE SYNONYM [afm].[eamworker_contact] FOR [wdhrsistoarchperslDestination_Test].[eamworker].[contact]
GO

/****** Object: 9 Synonym [afm].[eamstudent_students]    Script Date: 5/28/2024 8:40:11 AM ******/
DROP SYNONYM [afm].[eamstudent_students]
GO

/****** Object:  Synonym [afm].[eamstudent_students]    Script Date: 5/28/2024 8:40:11 AM ******/
CREATE SYNONYM [afm].[eamstudent_students] FOR [wdhrsistoarchperslDestination_Test].[eamstudent].[Students]
GO

/****** Object: 10 Synonym [afm].[eamorg_CostCenterHierarchyAttributes]    Script Date: 5/28/2024 8:40:03 AM ******/
DROP SYNONYM [afm].[eamorg_CostCenterHierarchyAttributes]
GO

/****** Object:  Synonym [afm].[eamorg_CostCenterHierarchyAttributes]    Script Date: 5/28/2024 8:40:03 AM ******/
CREATE SYNONYM [afm].[eamorg_CostCenterHierarchyAttributes] FOR [wdcchtoarchDestination_Test].[eamorg].[CostCenterHierarchyAttributes]
GO

/****** Object: 11 Synonym [afm].[eamorg_CostCenterHierarchy]    Script Date: 5/28/2024 8:39:48 AM ******/
DROP SYNONYM [afm].[eamorg_CostCenterHierarchy]
GO

/****** Object:  Synonym [afm].[eamorg_CostCenterHierarchy]    Script Date: 5/28/2024 8:39:48 AM ******/
CREATE SYNONYM [afm].[eamorg_CostCenterHierarchy] FOR [wdcchtoarchDestination_Test].[eamorg].[CostCenterHierarchy]
GO

/*	Script to create [bgt_idt_workday_worker_core_stage]

	*** Validate data types against ida registry

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[bgt_idt_workday_worker_core_stage](
	[Worker_Id] [nvarchar](30) NULL,
	[Universal_Id] [nvarchar](30) NULL,
	[Legacy_Employee_Id] [nvarchar](30) NULL,
	[NamePrefix] [nvarchar](30) NULL,
	[FirstName] [nvarchar](255) NULL,
	[PreferredFirstName] [nvarchar](255) NULL,
	[MiddleName] [nvarchar](255) NULL,
	[LastName] [nvarchar](255) NULL,
	[NameSuffix] [nvarchar](30) NULL,
	[ReportingName] [nvarchar](2000) NULL,
	[SSN] [nvarchar](30) NULL,
	[BirthDate] [date] NULL,
	[WorkerType] [nvarchar](30) NULL,
	[WorkerStatus] [nvarchar](30) NULL,
	[WorkerPrimaryPositionType] [nvarchar](30) NULL,
	[EmployeeType] [nvarchar](30) NULL,
	[RetireeIndicator] [bit] NULL,
	[SuppressExchange] [bit] NULL,
	[OptOutTotalDirectoryInfo] [bit] NULL,
	[OptOutEmailVisibleDirectory] [bit] NULL,
	[EmailAddress] [nvarchar](1000) NULL,
	[EmailRoutingAddress] [nvarchar](256) NULL,
	[PhoneNumber] [nvarchar](30) NULL,
	[FaxNumber] [nvarchar](30) NULL,
	[Campus] [nvarchar](30) NULL,
	[CampusMailstop] [nvarchar](30) NULL,
	[ManagerWorkerId] [nvarchar](30) NULL,
	[SupervisoryOrganizationId] [nvarchar](255) NULL,
	[SupervisoryOrganizationName] [nvarchar](1000) NULL,
	[JobCode] [nvarchar](30) NULL,
	[JobStatus] [nvarchar](30) NULL,
	[JobEffectiveDate] [date] NULL,
	[JobEndDate] [date] NULL,
	[BusinessTitle] [nvarchar](255) NULL,
	[JobTitle] [nvarchar](1000) NULL,
	[BuildingNumber] [nvarchar](30) NULL,
	[BuildingName] [nvarchar](255) NULL,
	[FloorNumber] [nvarchar](255) NULL,
	[RoomNumber] [nvarchar](255) NULL,
	[AddressLine1] [nvarchar](255) NULL,
	[AddressLine2] [nvarchar](255) NULL,
	[AddressLine3] [nvarchar](255) NULL,
	[AddressLine4] [nvarchar](255) NULL,
	[City] [nvarchar](60) NULL,
	[StateProvinceCode] [nvarchar](30) NULL,
	[PostalCode] [nvarchar](30) NULL,
	[CountryCode] [nvarchar](30) NULL,
	[isCurrentEmployee] [bit] NULL,
	[isEmeritus] [bit] NULL,
	[CostCenterHierarchyRollup] [nvarchar](30) NULL,
	[AcademicUnit_ID] [nvarchar](30) NULL,
	[AppointmentIdentifier] [nvarchar](30) NULL,
	[TrackType] [nvarchar](30) NULL,
	[TotalFTE] [decimal](10, 2) NULL,
	[isManager] [bit] NULL,
	[SupOrgArray] [nvarchar](1000) NULL,
	[Former_ManagerWorkerId] [nvarchar](30) NULL,
	[Former_CCHRU] [nvarchar](30) NULL,
	[Former_AU] [nvarchar](30) NULL,
	[NonCurrentEmployeeDate] [datetime2](3) NULL,
	[CampusAffiliation] [nvarchar](255) NULL,
	[SchoolAffiliation] [nvarchar](255) NULL,
	[DepartmentAffiliation] [nvarchar](255) NULL
) ON [PRIMARY]
GO



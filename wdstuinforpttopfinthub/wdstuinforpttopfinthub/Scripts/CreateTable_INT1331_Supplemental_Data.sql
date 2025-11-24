USE [SUNRISE_POWERFAIDS]
GO


/****** Object:  Table [dbo].[INT1331_StudentSupplemental_Data]    Script Date: 5/3/2024 11:19:05 AM ******/

DROP TABLE IF  EXISTS [dbo].[INT1331_SupplementalStudentData]
GO

/****** Object:  Table [dbo].[INT1331_SupplementalStudentData]    Script Date: 5/3/2024 11:19:05 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE TABLE [dbo].[INT1331_SupplementalStudentData](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[UniversalID] [bigint] NULL,
	[StudentID] [varchar](20)  NOT NULL,
	[LastName] [nvarchar](max) NULL,
	[FirstName] [nvarchar](max) NULL,
	[CurrentStandardAcademicPeriod] [nvarchar](max) NULL,
	[LifetimeCredits] [decimal](18, 2) NULL,
	[FallLoadStatusProcessing] [nvarchar](max) NULL,
	[FallLoadStatusActual] [nvarchar](max) NULL,
	[SpringLoadStatusProcessing] [nvarchar](max) NULL,
	[SpringLoadStatusActual] [nvarchar](max) NULL,
	[SummerLoadStatusProcessing] [nvarchar](max) NULL,
	[SummerLoadStatusActual] [nvarchar](max) NULL,
	[MedicineYearLoadStatusProcessing] [nvarchar](max) NULL,
	[MedicineYearLoadStatusActual] [nvarchar](max) NULL,
	[POE1_6YearinSchool] [nvarchar](max) NULL,
	[Fall1HoursEnrolled] [decimal](18, 2) NULL,
	[Fall2HoursEnrolled] [decimal](18, 2) NULL,
	[FallTotalHoursEnrolled] [decimal](18, 2) NULL,
	[Spring1HoursEnrolled] [decimal](18, 2) NULL,
	[Spring2HoursEnrolled] [decimal](18, 2) NULL,
	[SpringTotalHoursEnrolled] [decimal](18, 2) NULL,
	[Summer1] [decimal](18, 2) NULL,
	[Summer2] [decimal](18, 2) NULL,
	[Summer3] [decimal](18, 2) NULL,
	[Summer4] [decimal](18, 2) NULL,
	[Summer5] [decimal](18, 2) NULL,
	[SummerOthers] [decimal](18, 2) NULL,
	[SummerTotalHoursEnrolled] [decimal](18, 2) NULL,
	[SummerActualStartDate] [datetime2](7) NULL,
	[AcademicPeriodTotalHours] [decimal](18, 2) NULL,
	[CumulativeHours] [decimal](18, 2) NULL,
	[CumulativeGPA] [decimal](18, 2) NULL,
	[SatisfactoryAcademicProgress] [nvarchar](max) NULL,
	[GradActualGraduationDate] [datetime2](7) NULL,
	[UndergradActualGraduationDate] [datetime2](7) NULL,
	[DateStudentWithdrew] [datetime2](7) NULL,
	[DateSchoolDeterminedStudentWithdrew] [datetime2](7) NULL,
	[DateStudentSuspended] [datetime2](7) NULL,
	[DateSchoolDeterminedStudentSuspended] [datetime2](7) NULL,
	[StudentLeaveDate] [datetime2](7) NULL,
	[DateSchoolDeterminedStudentLeave] [datetime2](7) NULL,
	[FallTuitionFee] [decimal](18, 2) NULL,
	[FallHealthFee] [decimal](18, 2) NULL,
	[SpringTuitionFee] [decimal](18, 2) NULL,
	[SpringHealthFee] [decimal](18, 2) NULL,
	[SummerTuitionFee] [decimal](18, 2) NULL,
	[Summer_Health_Fee] [decimal](18, 2) NULL,
	[AcademicPeriodTuitionTotalFee] [decimal](18, 2) NULL,
	[AcademicPeriodHealthTotalFee] [decimal](18, 2) NULL,
	[EMBACohort] [nvarchar](max) NULL,
	[IsInMedSchool] [bit] NULL,
	[MedicineYearCredits] [decimal](18, 2) NULL,
	[IsCurrentWUEmployee] [bit] NULL,
	[ExpectedGraduationDate] [datetime2](7) NULL,
	[ApplicantType] [nvarchar](max) NULL,
	[ClassStanding] [nvarchar](max) NULL,
	[FirstAcademicPeriodfortheAcademicRecord] [nvarchar](max) NULL,
	[MaintenanceDate] [datetime2](7) NULL,
 CONSTRAINT [PK_DbInputModels] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO



USE [WUSMArchibus]
GO

select wk.UniversalId,pos.EmployeeType, pro.Status,pos.TimeType,nm.ReportingName,pro.TotalFTE, pos.JobFTE from [afm].[eamworker_employmentprofile] pro
join [afm].[eamworker_employmentposition] pos on pos.EmploymentProfileId = pro.id
join [afm].[eamworker_workers] wk on pos.EmploymentProfileId = wk.EmploymentProfileId
join [afm].[eamworker_name] nm on wk.NameId = nm.id

USE [WUSMArchibus_dev]
GO

/****** Object:  View [afm].[wu_department_change_vw]    Script Date: 4/23/2024 3:44:57 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create view [afm].[wu_wd_em_status_change_audit_vw] as

SELECT  *
  FROM [afm].[wu_wd_em_status_change_audit] 

  Go
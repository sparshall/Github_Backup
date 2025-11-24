USE [WUSMArchibus]
GO

/****** Object:  View [afm].[wu_department_change_vw]    Script Date: 4/23/2024 3:44:57 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

create or ALTER view [afm].[wu_batch_log_detail_vw] as

select * from afm.wu_batch_log_detail order by CreatedDate desc

Go
/*	Script to create [bgt_pt_person_ids]

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[bgv_idav_uid_name_ssn_obsN]
AS
SELECT  ius.uss_uid_id_no, 
		ius.uss_id_no, 
		ius.uss_ssn, 
		ius.uss_sor_source_id, 
		iun.un_first_name, 
		iun.un_middle_name, 
		iun.un_last_name, 
		iun.un_title
FROM    dbo.bgt_ida_uid_ssn AS ius 
		INNER JOIN dbo.bgt_ida_uid_name AS iun ON iun.un_uid_id_no = ius.uss_uid_id_no AND iun.un_obsolete = 'N' AND ius.uss_obsolete = 'N'
GO

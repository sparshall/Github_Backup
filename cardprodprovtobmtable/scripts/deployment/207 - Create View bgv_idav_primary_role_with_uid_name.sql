/*	Script to create [bgv_idav_primary_role_with_uid_name]

	History
	2024-01-11	svf	Created
*/

USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[bgv_idav_primary_role_with_uid_name]
AS
SELECT  bm.pid_uid, 
		bm.pid_username, 
		uidname.un_first_name, 
		uidname.un_middle_name, 
		uidname.un_last_name, 
		uidname.un_familar_name, 
		uidname.un_suffix, 
		perAttr.pat_primary_role AS priroleid, 
		LEFT(RTRIM(uidname.un_first_name + CASE WHEN ISNULL(un_middle_name, '') = '' THEN '' ELSE ' ' + ISNULL(un_middle_name, '') END), 25) AS ptbm_firstname, 
		LEFT(RTRIM(uidname.un_last_name + CASE WHEN ISNULL(un_suffix, '') = '' THEN '' ELSE ' ' + ISNULL(un_suffix, '') END), 25) AS ptbm_lastname, LEFT(RTRIM(uidname.un_first_name + CASE WHEN ISNULL(un_middle_name, '') = '' THEN '' ELSE ' ' + ISNULL(un_middle_name, '') END) + ' ' + RTRIM(uidname.un_last_name + CASE WHEN ISNULL(un_suffix, '') = '' THEN '' ELSE ' ' + ISNULL(un_suffix, '') END), 65) AS ptbm_fullnameofrecord
FROM    dbo.bgt_person_ids AS bm 
		INNER JOIN dbo.bgt_ida_uid_name AS uidname ON bm.pid_uid = uidname.un_uid_id_no AND bm.pid_id_type = 'BMID' AND bm.pid_is_primary = 'Y' AND uidname.un_obsolete = 'N' AND uidname.un_name_type = 'ENTITYNAME' AND uidname.un_primary = 'Y' 
		INNER JOIN dbo.bgt_person_attributes AS perAttr ON bm.pid_uid = perAttr.pat_uid
GO

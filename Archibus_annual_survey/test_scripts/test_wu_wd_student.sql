select 'Student' as em_std, EmailAddr as email, firstname as name_first, lastname as name_last, substring( middlename,1,1) as name_mi
, 'Active' as Status, universalID as em_id, EnrollmentStatus as wu_enrollment_status -- StudentTypeName as em_title ,
,  lastname + ', '+firstname+' '+ isnull(MiddleName,'') as name_full,  PreferredFirstName + ' ' + PreferredLastName as name_display
, StudentId as wu_sis_id, 1 as wu_is_student
,AcademicUnit as wu_primary_unit, PreferredFirstName as name_familiar, 'Student' as wu_employee_type 
--,DoNotReleaseToDirectory as wu_dir_priv_flag
--select *
		FROM afm.wu_wd_student as wds
		join afm.em as em on em.em_id = wds.em_id
		((isnull(TAR.wu_Enrollment_Status,'')	<> isnull(src.wu_enrollment_Status,'') or
		isnull(tar.wu_sis_id,'') <> isnull(src.wu_sis_id,'') or
	--	isnull(tar.wu_prime_div,'') <> isnull(src.wu_prime_div,'') or
		isnull(tar.wu_is_student,0) <> 1))

-- 1.1 SELECT
--TRUNCATE TABLE dbo.bgt_person_attributes 

SELECT 
	DISTINCT (uat_uid_id_no ) pat_uid, 
	GETDATE() pat_create_dt, 
   ( CASE WHEN (SELECT MAX(x.uat_id_no) FROM IdaServer.IDA_Registry.dbo.ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND x.uat_attr_code = 11 AND x.uat_obsolete = 'N') IS NOT NULL THEN 'Y' 	ELSE 'N' END ) pat_is_curr_stdt,
   ( CASE WHEN (SELECT MAX(x.uat_id_no) FROM IdaServer.IDA_Registry.dbo.ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND x.uat_attr_code = 17 AND x.uat_obsolete = 'N') IS NOT NULL THEN 'Y' 	ELSE 'N' END ) pat_is_curr_empl,
   ( CASE WHEN (SELECT MAX(x.uat_id_no) FROM IdaServer.IDA_Registry.dbo.ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt_emp.uat_uid_id_no AND x.uat_attr_code = 17 AND x.uat_obsolete = 'N') IS NOT NULL THEN 'Y' 	ELSE 'N' END ) pat_is_curr_empl,




	'N', -- from student-info
	'N'
  FROM IdaServer.IDA_Registry.dbo.ida_uid_attributes curr_stdt_emp
  WHERE curr_stdt_emp.uat_obsolete = 'N'
    AND curr_stdt_emp.uat_attr_code IN (11,17,12,22)
  ORDER BY uat_uid_id_no

-- 2.1 Update Employee flag
UPDATE dbo.test_bgt_person_attributes 
  SET pat_is_curr_empl = 'Y'  
FROM 
         dbo.test_bgt_person_attributes curr_empl
    JOIN dbo.test_ida_uid_attributes iua
      ON iua.uat_id_no = (SELECT MAX(x.uat_id_no) FROM test_ida_uid_attributes x WHERE x.uat_uid_id_no = curr_empl.pat_uid AND x.uat_attr_code = 17 AND x.uat_obsolete = 'N')

-- 2.2  Update Current Student flag, Prime Div and Status
UPDATE dbo.test_bgt_person_attributes
SET   pat_is_curr_stdt = 'Y'
    , pat_stdt_prime_div = stdt_prime_div.uat_attr_value
	, pat_enroll_status = enroll_status.uat_attr_value
  FROM 
         dbo.test_bgt_person_attributes curr_stdt
    JOIN dbo.test_ida_uid_attributes iua
      ON iua.uat_id_no = (SELECT MAX(x.uat_id_no) FROM test_ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt.pat_uid AND x.uat_attr_code = 11 AND x.uat_obsolete = 'N')

    JOIN dbo.test_ida_uid_attributes stdt_prime_div 
      ON stdt_prime_div.uat_id_no = (SELECT MAX(x.uat_id_no) FROM test_ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt.pat_uid AND x.uat_attr_code = 1 AND x.uat_obsolete = 'N')

	JOIN dbo.test_ida_uid_attributes enroll_status 
      ON enroll_status.uat_id_no = (SELECT MAX(x.uat_id_no) FROM test_ida_uid_attributes x WHERE x.uat_uid_id_no = curr_stdt.pat_uid AND x.uat_attr_code = 2 AND x.uat_obsolete = 'N')


-- 3.0 Update Athletic Complex access
UPDATE dbo.test_bgt_person_attributes
SET pat_is_ac_stdt_eligible =
   CASE
	     WHEN stdt_ac.sisid IS NOT NULL 
	        THEN 'Y' 
   END 
FROM   
       test_bgt_person_ids perids
  JOIN test_bgt_person_attributes pattr
    ON perids.pid_uid = pattr.pat_uid

   LEFT JOIN dbo.test_student_info_atv_wupeople_ac_stdt_eligible stdt_ac
     ON stdt_ac.sisid = perids.pid_username

WHERE 
        perids.pid_id_type = 'SISID'
    AND perids.pid_is_primary = 'Y'
    AND pattr.pat_is_curr_stdt = 'Y'
    
-- 4.0  Primary Role
UPDATE dbo.test_bgt_person_attributes 
SET pat_primary_role = iua.uat_attr_value
  FROM 
         dbo.test_bgt_person_attributes curr_person
    JOIN dbo.test_ida_uid_attributes iua
      ON iua.uat_id_no = (SELECT MAX(x.uat_id_no) FROM test_ida_uid_attributes x WHERE x.uat_uid_id_no = curr_person.pat_uid AND x.uat_attr_code = 12 AND x.uat_obsolete = 'N')


-- 5.0  Is Eliot
UPDATE dbo.test_bgt_person_attributes 
SET pat_is_eliot = 'Y'
  FROM 
         dbo.test_bgt_person_attributes curr_rec
    JOIN dbo.test_ida_uid_attributes iua
      ON iua.uat_id_no = (SELECT MAX(x.uat_id_no) FROM test_ida_uid_attributes x WHERE x.uat_uid_id_no = curr_rec.pat_uid AND x.uat_attr_code = 22 AND x.uat_obsolete = 'N' )
  WHERE 
	iua.uat_attr_value = 'ELIOT'

    
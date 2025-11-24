-- ******** NOTE: MUST LOAD BGT_PERSON_IDS AS PREREQUISITE *******************

/**
   1.0  Find all Employees OR Students
   1.1  DISTINCT records only??

   2.0  Update all Student records with their prime division and status
   2.1  Update Employee flag to 'Y' where record exists
   2.2  Update Current Student flag, Prime Div and Status where record exists

   3.0  Update Athletic Complex access
   4.0  Primary Role (12)
   5.0  Is Eliot (22)
*/

TRUNCATE TABLE dbo.test_bgt_person_ids
INSERT INTO dbo.test_bgt_person_ids (pid_uid, pid_id_type, pid_username, pid_is_primary)  
SELECT aid_uid_id_no
  , CASE 
		WHEN aid_id_type = 4 THEN 'SISID'
		WHEN aid_id_type = 9 THEN 'BMID'
		WHEN aid_id_type = 23 THEN 'HRID'
		WHEN aid_id_type = 11 THEN 'ELID'
	END	aid_id_type
  , aid_username
  , aid_primary
  FROM dbo.test_ida_alternative_id
  WHERE
        aid_id_type IN (4,9,23,11)
	AND aid_id_no = (SELECT MAX( x.aid_id_no ) FROM dbo.test_ida_alternative_id x where x.aid_uid_id_no = test_ida_alternative_id.aid_uid_id_no and x.aid_id_type = test_ida_alternative_id.aid_id_type )
	AND aid_obsolete = 'N' 
  ORDER BY aid_uid_id_no

-- 1.1 SELECT
TRUNCATE TABLE dbo.test_bgt_person_attributes 
INSERT INTO dbo.test_bgt_person_attributes (pat_uid, pat_create_dt, pat_is_curr_stdt, pat_is_curr_empl,pat_is_ac_stdt_eligible, pat_is_eliot)
SELECT DISTINCT (uat_uid_id_no ), GETDATE(), 'N', 'N', 'N','N'
  FROM dbo.test_ida_uid_attributes curr_stdt_emp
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

    
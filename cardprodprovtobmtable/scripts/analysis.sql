;with query_cte as (

SELECT tbm.*
		, uidreg.* 
FROM 
        dbo.bgt_person_ids bm  
   JOIN 
        BadgeMaster tbm
	 ON tbm.identno = CAST(bm.pid_username AS integer)  
    AND tbm.bmobsolete = 'N'  
    AND ISNULL(tbm.CardType, '') NOT IN ('G', 'T')  
	AND tbm.BMCardSource IN ('M', 'D')           -- only update M or D cards  
--	AND tbm.TypeStudent IS NULL                  -- They are a current student, but not marked in BM  

	AND bm.pid_id_type = 'BMID'                  /* @BM_IDTYPE */  
	AND bm.pid_is_primary = 'Y'     
	
   JOIN dbo.bgv_idav_primary_role_with_uid_name uidreg
     ON uidreg.pid_username = tbm.IdentNo

   LEFT JOIN dbo.bgt_person_attributes curstdt
     ON curstdt.pat_uid = bm.pid_uid
	AND curstdt.pat_is_curr_stdt = 'Y'    -- current student 
	
	
   LEFT JOIN dbo.bgt_person_attributes curempl
     ON curempl.pat_uid = bm.pid_uid
	AND curempl.pat_is_curr_empl = 'Y'    -- current employee  
  
WHERE   
(uidreg.ptbm_firstname <> ISNULL(tbm.FirstName, ''))  
  OR (uidreg.ptbm_lastname <> ISNULL(tbm.LastName, ''))  
  OR 
	(CASE  when ( (uidreg.priroleid = 2 AND curstdt.pat_uid IS NOT NULL)   
     -- OR (uidreg.priroleid = 3 AND curempl.uat_uid_id_no IS NOT NULL))  
      OR (uidreg.priroleid = 20 AND curempl.pat_uid IS NOT NULL))  
     THEN case when  isnull(uidreg.un_familar_name,'') <> ''  
        THEN  Left(Rtrim(uidreg.un_familar_name), 25)  
        ELSE  Left(Rtrim(uidreg.un_first_name), 25)  
        END  
     ELSE Left(Rtrim(uidreg.un_first_name), 25)  
     END   <> ISNULL(tbm.FirstNamePrefSub, '')
)   
  OR 
  (uidreg.ptbm_fullnameofrecord <> ISNULL(tbm.FullNameofRecord, ''))  		
  
)

SELECT	  IdentNo, FirstName, LastName, FirstNamePrefSub
		, FullNameofRecord, ptbm_fullnameofrecord
		, priroleid, un_familar_name, un_first_name
		, *
from query_cte
ORDER BY 1 desc
--SELECT identno, count(*) from query_cte group by identno having count(*) > 1


--select * from badgemaster where identno in (241972,254152)

select top 100 * from bgt_ida_uid_name where un_uid_id_no = 1648940368
select top 100 * from bgt_ida_uid_ssn where uss_uid_id_no = 1648940368
select top 100 * from bgt_person_attributes where pat_uid = 1648940368
select top 100 * from bgt_person_ids where pid_uid = 1648940368
select * from badgemaster where identno in (241972,254152)


-- for student
--begin transaction
--insert into bgt_person_ids
--	([pid_uid]
--	,[pid_id_type]
--	,[pid_username]
--	,[pid_is_primary]
--	,[pid_create_dt])
--SELECT bgt_pi.pid_uid, 'BMID', bm.IdentNo, 'Y', getdate()
--FROM BadgeMaster bm
--join bgt_person_ids bgt_pi on bgt_pi.pid_username = bm.StudentId and pid_id_type ='SISID'
--WHERE not exists (select x.pid_uid from bgt_person_ids x where x.pid_id_type ='BMID' and x.pid_uid =  bgt_pi.pid_uid)

-- commit -- rollback

SELECT bgt_pi.pid_uid, 'BMID', bm.IdentNo, 'Y', getdate()
FROM BadgeMaster bm
join bgt_person_ids bgt_pi on bgt_pi.pid_username = bm.EmpID  and pid_id_type ='HRID'
WHERE not exists (select x.pid_uid from bgt_person_ids x where x.pid_id_type ='BMID' and x.pid_uid =  bgt_pi.pid_uid)
and identno in (241972,254152)

select pid_id_type, pid_username, count(*) from bgt_person_ids group by pid_id_type, pid_username having count(*) > 1



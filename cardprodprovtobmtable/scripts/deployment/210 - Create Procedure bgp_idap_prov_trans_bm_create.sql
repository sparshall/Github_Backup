USE [BadgeMasterDB]
GO

/****** Object:  StoredProcedure [dbo].[bgp_idap_prov_trans_bm_create]    Script Date: 2/20/2024 5:32:06 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO





-- =============================================  
-- Author:  Jason Clevenger  
-- Create date: 5/4/2007  
-- Description:   
/*  
   
 This procedue create Provisioning Transaction for Badgemaster from  
 UID data  
 -- History  
 20070913 jdc Modified to use BM card source to pickthe "right" card. This should  
    provision D (Danforth) and M (Medical). Not E (Eliot)  
   
    To do this, we need to look at the System Ent attribute (not the UID)  
    for the BadgeMaster ID  
      
 20100318 jwj Added creation of UPDATEFMTNAME transactions  
 20100510 jwj Added ISNULL check on CardType to prevent spurious inserts  
 20100514 jwj Removed restriction on updating only names for 'M', 'D' cards  
     to allow Eliot card records to update names  
 20100611 jwj Added filters to not set N% employee IDs on records  
 20120201 jwj Added collation to name comparisons  
 20120907 jwj Added check for retiree on removing employee status  
 20120911 jwj Added retiree card setup; added conversion on EMPID to prevent spurious update transaction creation  
 20140603 jwj Commented out section 2.4; added exclusions for Guest and Trustee cards  
 20140820 jwj Added left outer join to insert blocks to exclude inserts where BadgeMaster alternative IDs are already present  
 20140826 jwj Improved join to BadgeMaster logic for performance in section 5  
 20140902 jwj Added ISNULL to comparisons in student update section 3.2/3.3; changed CardType comparison to ISNULL in section 5.1/5.2  
 20150602 slj Updated 3.3/5.1 to pass over data for preferred name and full name (SIS Student Primary Role)  
 20150728 slj Updated 3.3/5.1 to pass over data for preferred name and full name (HRMS Faculty and Staff Primary Roles)  
 20150819 slj optimized use of linked server view "wepa" using temp table and index/include UID/wuPriRole  
 20160203 slj/tt introduced way for pre-existing Eliot Badge holders who become employees to get a new employee based row in BM  
 20160907 slj more speed optimizations  
 20160911 slj changed linkedserver connection from student_info to sis (uses native sql type)  
 20160918 slj updated 3.3/5.1 to use ida reg views instead of wepa based temp table for optimization  
 20160918 slj updated 1.2 to use indexed view for optimization  
 20161125 slj repalced student_info. with sis. (replaced MSDASQL to native sql linked server connection).  
     1.2 updated to include sdnt/resd  
 20170404 slj/tt introduce new check in 3.4 and 3.1 for handling cases where BM ssn is not current for employees and students  
 20170605 slj/tt introduce UFEL to employee create block (to account for SDNT/UFEL emp role/types before they are sourced from SIS)  
 20190611 slj introduce expanded view for inactive/active status for students (previously only depended on attribute 11)  
 20200817 slj updated to support workday  
 20200211    slj/rb updated campus logic and modified an "isnull" where clause criteria for an Employee related update block  
  
  
    also adding a primary source criteria to the adis related formatted name section for eliot to reduce "flipping" records every 10 mintues...  
    also added a check in actstdt for non-obsolete uids so we don't get stuck updating obsolete entities that sis still claims as eligible   
 -   todo: determine whether something about workday retirement indicator for those that return to a new primary job  
    would force multiple updates every 10 mins for the existing primary job and the retirement field data  
 20200831 slj refactored retire section to require 'Retired' in status as well as the retiree indicator  
      that said, how do the retirees get back to a normal badge once they have been marked retiree?  
 20201007 slj/rb update section to handle null employee type for academic affiliate entities   
 20201202 slj removed exception for Classified_investigator contingent worker type in workday per Daniel Hammound Teams message 5:43 PM 12/1/2020 based upon Alan confirming that Classified Investigators/FAO will need badge access  
 20200812 slj/rb updated section 3.4 for the update HR data criteria to expand to better cover entities whose ssn was not provided when they were first created  
 20220215 slj/htl/mrw updated initial temp table with criteria to avoid loading obsolete rows, impacts later sections like 1.1, 1.2  
 - Average Execution time: 2:00  
  

 20231210 jdc/ad refactored for PhysOps data hub

 20240111 svf	renamed and migrated to BadgeMasterDB
 20240124 svf	ignored students with BMID when looking for new students
 20240220 svf	removed filter on student status for UpdateName (around line 777 )

 --Testing  
 exec idap_prov_trans_bm_create Null, 1559804, Null  
 
  
   
  
 -- Outline of Process  
 1.1 Create New Student records (0)  
 1.2 Create New HR records (266)  
 2.1 Mark the Student data on new records (266)  
 2.2 Mark the HR data on new records (266)  
 2.2.2 (266)  
 2.3 Mark Name and SSN data on new records (266)  
 --2.4 Double check the new (I) records to see if they should be Updates  
   
 3.1 Update records for different SIS ID (27)  
 3.2 Create Updates for different PDiv or Student Status (0)  
 3.3 (1210)  
 3.3.2 (6)  
 3.4 (19)  
 4.1 Reactivate Students (3)  
 4.2 Reactivate Employees (1944)  
  
 5.1 Fill in student data for all update and reactivate records (1993)  
 5.2 Fill in hr data for all update and reactivate records (1972)  
  
 6.1 Deactivate Students (4)  
 6.2 Deactivate HR (129)  
   
 7.1 Retiree card setup (172)  
  
 Start Cleanup  
 (3780)  
  
 Log the sproc (1)  
  
*/  
-- =============================================  
CREATE OR ALTER   PROCEDURE [dbo].[bgp_idap_prov_trans_bm_create]   
 -- Add the parameters for the stored procedure here  
 @batchid INT = NULL,   
 @userid  INT = NULL,  
 @waction VARCHAR(15) = NULL  
WITH RECOMPILE  
AS  
DECLARE_VARIABLES:  
-- Control Variables  
Declare @returncode  int,  
  @err_cd   int,  
  @rc    int,  
  @parmAction  varchar(15)  
    
Set @returncode = 0  
  
-- Count Variables  
DECLARE @totalcnt  int,  
  @activitycnt int,  
  @ExceptionCnt int,  
  @bmtotalcnt  int  
  
-- Main Variables  
DECLARE @batchtype  varchar(15);  
 -- @sorid   int,  
 -- @SIS_IDTYPE  int,  
 -- @HR_IDTYPE  int,  
 -- @BM_IDTYPE  int,  
 -- @UID_SORID  int,  
 -- @BM_SORID  int,  
 -- @BM_ATTR_CardSource  int  
  
-- SET @sorid  = 5   -- Badgemaster  
-- SET @SIS_IDTYPE  = 4  
-- SET @HR_IDTYPE = 3  
-- SET @BM_IDTYPE = 9  
-- SET @UID_SORID = 4  
-- SET @BM_SORID = 5  
-- SET @BM_ATTR_CardSource = 20  
  
-- Attribute Variables  
--DECLARE   
 -- @attr_is_current_stdt int,  
 -- @attr_stdt_prime_div int,  
 -- @attr_enroll_status  int,  
 -- @attr_is_curr_empl  int,  
 -- @attr_empl_status  int,  
 -- @attr_empl_role   int,  
 -- @attr_empl_campus  int,  
 -- @attr_empl_dept   int,  
 -- @attr_is_retiree  int  
  
-- SIS  
--SET @attr_is_current_stdt = 11  
--SET @attr_stdt_prime_div = 1  
--SET @attr_enroll_status = 2  
  
-- HR  
--SET @attr_is_curr_empl = 17  
--SET @attr_empl_status = 13  
--SET @attr_empl_role = 14  
--SET @attr_empl_campus = 18  
--SET @attr_empl_dept = 15  
--SET @attr_is_retiree = 31  
  
-- Declare Logging  Variables  
Declare @Logtype   varchar(15),  
  @LogAction   varchar(15),  
  @LogSubtype   varchar(15),  
  @LogMessage   varchar(255)  
  
Set @Logtype   = 'ACTLACTION'  
SET @LogSubtype   = ''  
  
  
CHECK_PARMS:  
-- If batchid is Null, create a new batch.  
If @batchid is null  
BEGIN  
 SET @batchtype = 'PROVTRANS_BM'  
 INSERT dbo.bgt_ida_reg_batch  
 (rb_sor_id_no,  
 rb_batch_type,  
 rb_batch_status,  
 rb_process_start_dt,  
 rb_last_chg_id)  
 VALUES (5 /* @sorid */,  
   @batchtype,  
   'START',  
   getdate(),  
   @userid)  
  
 SET @batchid = SCOPE_IDENTITY()  
END   
  
BEGIN_DB_WORK:  
  
-- Get a count on Badgemaster recrods and compare ;(0 secs) 201594  
--DECLARE @bmtotalcnt  int  
SELECT @bmtotalcnt = COUNT(*)  
FROM dbo.BadgeMaster
PRINT @bmtotalcnt  
  
/**
  -- Verify the SOR Control Count  
  EXEC @rc = idap_reg_verify_cnt @bmtotalcnt, 5 /* @sorid */, @batchtype, @userid, @batchid, Null, @parmAction  
  IF @rc < 0  
  BEGIN  
    GOTO CLEAN_UP  
  END

*/
  
--PRINT '0.5 - after SOR Control Count check.  Before #tmpUidWuPR create/populate/index.';  
  
----7 secs for table creation and indexing... maybe this is too much?  
  
--create table #tmpUidWuPR ([uid] int, wuPriRole varchar(255))  
--insert into #tmpUidWuPR ([uid], wuPriRole)  
--select wepa.[uid], wepa.wuPriRole  
--from wupeople.wupeople.dbo.wpv_ent_profile_attributes wepa WITH ( NOLOCK );  
--create index tmpUidWuPR_uid_include_wuPriRole  on #tmpUidWuPR  ([uid] asc) include ([wuPriRole]);  
  
PRINT '01 - Before #tmpbm create.';  
  
--SELECT COUNT(*) FROM #tmpUidWuPR AS tuwp;  
-- DROP TABLE #tmpbm;  
  
--creating badgemaster storage table for optimization for below inserts   
--collation issues on name data?  
CREATE TABLE #tmpbm ( IdentNo int NOT NULL PRIMARY KEY  
     ,LastName  varchar(25) NOT NULL  
     ,FirstName VARCHAR(25) NULL  
     ,CardType CHAR(3) NULL  
     ,CardStatus CHAR(1) NOT NULL  
     ,ExpirationDate Datetime NULL  
     ,TypeStudent CHAR(1) null   
     ,StudentID INT NULL  
     ,StudentStatus char(1) NULL  
     ,StudentPrimeDiv char(2) NULL  
     ,TypeEmployee CHAR(1) NULL  
     ,EmployeeStatus CHAR(1) NULL  
     ,Affiliation varchar(20) NULL  
     ,EmpID int NULL  
     ,NationalID VARCHAR(9) null  
     ,BMCardSource CHAR(1) null  
     ,BMObsolete CHAR(1) NULL  
     ,EliotFormattedName varchar(255) null  
     ,FirstNamePrefSub varchar(25) null  
     ,FullNameofRecord varchar(65) NULL  
     );  
PRINT '02 - After #tmpbm create - before popualte.';  
  
INSERT INTO #tmpbm (  
IdentNo,  
LastName,  
FirstName,  
CardType,  
CardStatus,  
ExpirationDate,  
TypeStudent,  
StudentID,  
StudentStatus,  
StudentPrimeDiv,  
TypeEmployee,  
EmployeeStatus,  
Affiliation,  
EmpID,  
NationalID,  
BMCardSource,  
BMObsolete,  
EliotFormattedName,  
FirstNamePrefSub,  
FullNameofRecord  
)  
SELECT bm.IdentNo,  
bm.LastName,  
bm.FirstName,  
bm.CardType,  
bm.CardStatus,  
bm.ExpirationDate,  
bm.TypeStudent,  
bm.StudentID,  
bm.StudentStatus,  
bm.StudentPrimeDiv,  
bm.TypeEmployee,  
bm.EmployeeStatus,  
bm.Affiliation,  
bm.EmpID,  
bm.NationalID,  
bm.BMCardSource,  
bm.BMObsolete,  
bm.EliotFormattedName,  
bm.FirstNamePrefSub,  
bm.FullNameofRecord  
FROM dbo.[BadgeMaster] bm  
WHERE bm.BMObsolete='N' ;  


PRINT '03 - populate #tmpbm complete. Beginning indexing.';  
  
--12 seconds  
--filtered indexes don't support or's https://connect.microsoft.com/SQLServer/feedback/details/666238  
--removing the not guest filter  
CREATE INDEX tmpbm_studentID_CS_CT_fltr_SrcInDM   
ON #tmpbm (StudentID ASC,BMCardSource ASC, CardType ASC)   
INCLUDE (IdentNo)   
WHERE /*ISNULL(CardType, '') <> 'G'  AND*/ BMCardSource IN ( 'D', 'M' );  
  
CREATE INDEX tmpbm_NationalID_CS_CT_fltr_SrcInDM   
ON #tmpbm (NationalID ASC,BMCardSource ASC, CardType ASC)   
INCLUDE (IdentNo)   
WHERE /*ISNULL(CardType, '') <> 'G'  AND*/ BMCardSource IN ( 'D', 'M' );  
  
CREATE INDEX tmpbm_IdentNo_CS_fltr_SrcNotE   
ON #tmpbm (IdentNo ASC,BMCardSource ASC)   
WHERE BMCardSource <> 'E';  
  
CREATE INDEX tmpbm_IdentNo_CT_Obs_fltr_ObsN  
ON #tmpbm (IdentNo ASC, CardType ASC, BMObsolete ASC)   
WHERE bmobsolete = 'N'; /*AND isnull(cardtype, '') NOT IN ('G', 'T')*/  
  
CREATE INDEX tmpbm_IdentNo_CT_Obs_TypeSdt_fltr_ObsN_TypSdtIsNull  
ON #tmpbm (IdentNo ASC, CardType ASC, BMObsolete ASC, TypeStudent asc)   
WHERE bmobsolete = 'N' AND /*isnull(cardtype, '') NOT IN ('G', 'T') AND*/ TypeStudent IS NULL;  
  
CREATE INDEX tmpbm_IdentNo_CT_Obs_TypeSdt_CS_fltr_ObsN_TypSdtIsNotNull_SrcInDM  
ON #tmpbm (IdentNo ASC, CardType ASC, BMObsolete ASC, TypeStudent ASC, BMCardSource ASC)   
WHERE bmobsolete = 'N' AND /*ISNULL(cardtype, '') NOT IN ('G', 'T') AND*/ TypeStudent IS NOT NULL AND BMCardSource IN ( 'D', 'M' );  
  
  
CREATE INDEX tmpbm_Studentid_CT_Obs_TypeSdt_CS_fltr_ObsN_TypSdtIsNotNull_SrcInDM  
ON #tmpbm (Studentid ASC, CardType ASC, BMObsolete ASC, TypeStudent ASC, BMCardSource ASC)   
WHERE bmobsolete = 'N' AND /*ISNULL(cardtype, '') NOT IN ('G', 'T') AND*/ TypeStudent IS NOT NULL AND BMCardSource IN ( 'D', 'M' );  
  
CREATE INDEX tmpbm_IdentNo_CT_Obs_TypeEmp_CS_fltr_ObsN_TypEmpIsNotNull_SrcInDM  
ON #tmpbm (IdentNo ASC, CardType ASC, BMObsolete ASC, TypeEmployee ASC, BMCardSource ASC)   
WHERE bmobsolete = 'N' AND/* isnull(cardtype, '') NOT IN ('G', 'T') AND */ TypeEmployee IS NOT NULL AND BMCardSource IN ( 'D', 'M' );  
  
--forgo the retiree filter  
--CREATE INDEX tmpbm_IdentNo_CT_Obs_TypEmp_CS_CardStatus_fltr_ObsN_TypNotInGT_TypEmpIsNotNull_SrcInDM_CS_CstatNotA  
--ON #tmpbm (IdentNo ASC, CardType ASC, BMObsolete ASC, TypeEmployee ASC, BMCardSource ASC, CardStatus ASC)   
--WHERE bmobsolete = 'N' AND isnull(cardtype, '') NOT IN ('G', 'T', 'FN') AND TypeEmployee IS NOT NULL AND BMCardSource IN ( 'D', 'M' )  
--AND ISNULL(CardStatus, '') <> 'A'  
  
  
--  
CREATE INDEX tmpbm_IdentNo_CT_fltr  
ON #tmpbm (IdentNo ASC, CardType ASC);  
--WHERE (isnull(cardtype, '') NOT IN ('G', 'T'))  
  
CREATE INDEX tmpbm_IdentNo_BMObsolete_fltr_ObsN_inc_StSt_StPrDiv  
ON #tmpbm (IdentNo ASC, BMObsolete ASC)   
INCLUDE (StudentStatus,StudentPrimeDiv)  
WHERE bmobsolete = 'N';  
  
PRINT '04 - Indexing on #tmpbm complete.';  
  
SELECT @bmtotalcnt = COUNT(*) FROM #tmpbm AS t;  
PRINT '#tmpbm count: ' + CAST(@bmtotalcnt AS varchar(256));  
PRINT '@userid = ' + CAST(@userid AS varchar(256)) + ' : @batchid = ' + CAST(@batchid AS varchar(256));  

--SELECT * FROM #tmpbm

-- 1. Create Insert Transaction (ptbm_action = I)  
-- 1.1 Students  
PRINT 'Section 1.1 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
(ptbm_uid_id_no,  
 ptbm_action,  
 ptbm_sis_id_no,  
 ptbm_card_status,  
 ptbm_student_type,  
 ptbm_last_chg_id,  
 ptbm_last_chg_batch_id)  
Select stdtcur.pat_uid,  
  'I',  
  Cast(iai.pid_username AS Integer),  
  'A',  
  3,  
  @userid,  
  @batchid  
  --5 secs initially 0 rows, 6 secs after index added go figure, 2nd filtered index not chosen by optimizer  
  --select stdtcur.uat_uid_id_no,iai.aid_username  
  -- SELECT *
FROM  
    dbo.bgt_person_attributes stdtcur WITH ( NOLOCK )  
	JOIN dbo.bgt_person_ids iai WITH ( NOLOCK )
      ON iai.pid_uid = stdtcur.pat_uid
        AND iai.pid_is_primary = 'Y'  
		AND iai.pid_id_type = 'SISID'                          /* @SIS_IDTYPE */  

        AND stdtcur.pat_is_curr_stdt = 'Y'                     /* @attr_is_current_stdt */  

	LEFT OUTER JOIN dbo.bgt_person_ids iaibm WITH ( NOLOCK )  
	  ON iaibm.pid_uid = iai.pid_uid
		AND iaibm.pid_id_type = 'BMID'                         /* @BM_IDTYPE */ 
WHERE  
    NOT EXISTS ( SELECT 
                   1  
                 FROM
				    #tmpbm tbm
                 WHERE  
                    -- CAST(iai.aid_username AS INTEGER) = tbm.StudentId  
					iai.pid_username = CAST(tbm.StudentId AS VARCHAR)
					AND tbm.BMCardSource IN ( 'D', 'M' )     -- Just provision D or M   
                    AND ISNULL(tbm.CardType, '') <> 'G'      -- Ignore Guest cards  
	)    
   AND iaibm.pid_id_no IS NULL  -- NOT A NEW PERSON IF THEY HAVE A BMID (see LEFT OUTER above)

COMMIT TRANSACTION
  
-- SELECT * FROM dbo.bgt_ida_prov_trans_badgemaster

-- 1. Create Insert Transaction (ptbm_action = I)  
-- 1.2 Hill Top and Med School Employees
PRINT 'Section 1.2 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
(ptbm_uid_id_no,  
 ptbm_action,  
 ptbm_card_status,  
 ptbm_last_chg_id,  
 ptbm_last_chg_batch_id)  
Select empl_id.pid_uid,  
  'I',  
  'A',  
  @userid,  
  @batchid  

-- SELECT *
FROM  dbo.bgt_idt_workday_worker_core_stage iwwcs WITH ( NOLOCK )  
JOIN dbo.bgt_person_ids empl_id with(nolock)   
ON iwwcs.Worker_Id = empl_id.pid_username   
  AND empl_id.pid_is_primary = 'Y'  
  AND empl_id.pid_id_type = 'HRID'  /* @WD_IDTYPE */  

JOIN dbo.bgt_person_attributes cur_empl WITH ( NOLOCK ) --continue to use attribute 17 for workday!  
  ON  empl_id.pid_uid = cur_empl.pat_uid 
  AND cur_empl.pat_is_curr_empl = 'Y'

LEFT OUTER JOIN dbo.bgv_idav_uid_name_ssn_obsN u ON cur_empl.pat_uid = u.uss_uid_id_no  

LEFT OUTER JOIN  ( SELECT iaibm.pid_uid FROM dbo.bgt_person_ids iaibm WITH ( NOLOCK )  

     INNER JOIN #tmpbm tbm
     ON tbm.identno = iaibm.pid_username
     AND tbm.BMCardSource <> 'E'  
     WHERE iaibm.pid_id_type = 'BMID'  /* @BM_IDTYPE */  
         ) A  
    ON A.pid_uid = u.uss_uid_id_no      


WHERE /* @attr_is_curr_empl */
  ISNULL(iwwcs.EmployeeType,'') NOT IN ('Collaborating_Investigator') --updated 12/2/2020  
  AND iwwcs.JobTitle NOT IN ('NID')  
  AND NOT EXISTS ( SELECT  
                     1  
                   FROM  
                     #tmpbm tbm  
                   WHERE  
				      (u.uss_ssn = tbm.NATIONALID  
                      --new workday alternative matching pattern based on workerid  

					  OR empl_id.pid_username = tbm.EmpID) 
					 
                      AND tbm.BMCardSource IN ( 'D', 'M' )  -- Just provision D or M   
                      AND ISNULL(tbm.CardType, '') <> 'G'   -- Ignore Guest cards  
					  )    
   AND NOT EXISTS ( SELECT  
                      1  
                    FROM  
                       dbo.bgt_ida_prov_trans_badgemaster WITH ( NOLOCK )  
                    WHERE  
                       ptbm_last_chg_batch_id = @batchid  
                       AND ptbm_uid_id_no =u.uss_uid_id_no   -- don't add entry a second time  
					   ) 
  AND A.pid_uid IS NULL  

COMMIT TRANSACTION

-- SELECT * FROM dbo.bgt_ida_prov_trans_badgemaster

-- 2.1 Mark the Student values for all Insert Transactions  
PRINT 'Section 2.1 Begin.';  
BEGIN Transaction  
UPDATE dbo.bgt_ida_prov_trans_badgemaster
SET ptbm_student_status = stdt_pd_es.pat_enroll_status,  
 ptbm_student_primediv = stdt_pd_es.pat_stdt_prime_div  
 --select stdt_es.uat_attr_value,stdt_pd.uat_attr_value  
-- SELECT stdt_es.pat_enroll_status, stdt_pd.pat_stdt_prime_div, ptbm_last_chg_batch_id, * 
-- SELECT *
FROM dbo.bgt_ida_prov_trans_badgemaster
   LEFT OUTER JOIN dbo.bgt_person_attributes stdt_pd_es WITH(NOLOCK) ON  
        ptbm_uid_id_no = stdt_pd_es.pat_uid 
    AND stdt_pd_es.pat_is_curr_stdt = 'Y'

WHERE ptbm_status IS NULL  
	AND ptbm_action = 'I'  
	AND ptbm_last_chg_batch_id = @batchid  

COMMIT TRANSACTION  



-- 2.2 Mark the HR values for all Insert Transactions  
PRINT 'Section 2.2 Begin.';  
BEGIN TRANSACTION   
UPDATE dbo.bgt_ida_prov_trans_badgemaster

SET ptbm_empl_id_no = Cast(empl_id.pid_username AS Integer),    
 ptbm_empl_type = CASE iwwcs.EmployeeType  
  WHEN 'Academic'THEN '1'ELSE '2'END,  
 ptbm_empl_facstaffdept = RIGHT(iwwcs.CostCenterHierarchyRollup,6),  
 ptbm_empl_campus = CASE isnull(iwwcs.Campus,'')  
  --WHEN 'Danforth' THEN 'D'  
  WHEN 'Med School' THEN 'M'  
  ELSE 'D'  
  END   
  --select distinct iwwcs.campus from dbo.idt_workday_worker_core_stage iwwcs WITH(NOLOCK)  
  --select  Cast(empl_id.aid_username AS Integer) as  ptbm_empl_id_no, CASE iwwcs.EmployeeType WHEN 'Academic'THEN '1'ELSE '2'END as ptbm_empl_type,RIGHT(iwwcs.CostCenterHierarchyRollup,6) as ptbm_empl_facstaffdept,CASE isnull(iwwcs.Campus,'') WHEN 'Danforth' THEN 'D' WHEN '' THEN 'D' ELSE 'M' END  AS 'ptbm_empl_campus'  
-- SELECT *
FROM dbo.bgt_ida_prov_trans_badgemaster

JOIN dbo.bgt_person_ids empl_id with(nolock) ON  
      empl_id.pid_uid = ptbm_uid_id_no
  AND empl_id.pid_is_primary = 'Y'
  AND empl_id.pid_id_type = 'HRID'           /* @WD_IDTYPE */  

JOIN dbo.bgt_person_attributes cur_empl with(nolock) ON  
      cur_empl.pat_uid = ptbm_uid_id_no  
  AND cur_empl.pat_is_curr_empl = 'Y'        /* @attr_is_curr_empl */      

JOIN dbo.bgt_idt_workday_worker_core_stage iwwcs WITH(NOLOCK) ON 
   iwwcs.Worker_Id = empl_id.pid_username  

WHERE ptbm_status IS NULL  
 AND ptbm_action = 'I'  
 AND empl_id.pid_username NOT LIKE 'E%'
 AND ISNULL(iwwcs.EmployeeType,'') NOT IN ('Collaborating_Investigator') --updated 12/2/2020  
 AND iwwcs.JobTitle NOT IN ('NID')  
 AND ptbm_last_chg_batch_id = @batchid  

COMMIT  TRANSACTION   




-- 20070913 JDC Set the Card Source Explicitly. For employees it will  
-- marked as empl_campus. If it is null, then set to 'D' (Danforth)  
-- May need to adjust Student settings latter based on Med School  
PRINT 'Section 2.2.2 Begin.';  
BEGIN TRANSACTION  
UPDATE dbo.bgt_ida_prov_trans_badgemaster
SET ptbm_bm_card_source = COALESCE (ptbm_empl_campus, 'D')  
WHERE ptbm_status IS NULL  
 AND ptbm_action = 'I'  
 AND ptbm_last_chg_batch_id = @batchid  
 AND ptbm_bm_card_source IS Null  

COMMIT TRANSACTION  



-- 2.3 Mark the Name and SSN values for all Insert Transactions  
PRINT 'Section 2.3 Begin.';  
BEGIN TRANSACTION  
UPDATE dbo.bgt_ida_prov_trans_badgemaster
SET ptbm_lastname = LEFT (un_last_name, 25),  
 ptbm_firstname = LEFT (Coalesce(un_first_name, '') + ' ' + Coalesce(un_middle_name, ''), 25),  
 ptbm_national_id = uss_ssn  
 --select un_last_name,un_first_name,un_middle_name,uss_ssn  
FROM dbo.bgt_ida_prov_trans_badgemaster
LEFT OUTER JOIN dbo.bgt_ida_uid_name with(nolock) ON  
 un_uid_id_no = ptbm_uid_id_no  
 AND un_obsolete = 'N'  
 AND un_name_type = 'ENTITYNAME'  
LEFT OUTER JOIN dbo.bgt_ida_uid_ssn with(nolock) ON  
 uss_uid_id_no = ptbm_uid_id_no  
 AND uss_obsolete = 'N'  
WHERE ptbm_status IS NULL  
 AND ptbm_action = 'I'  
 AND ptbm_last_chg_batch_id = @batchid  

COMMIT TRANSACTION  


--2.4 Double check the INsert Transaction. Some may actually already exist in BM  
-- If they do then change the status to Update 'U'.  
-- This happens when there are mismatchs on SIS ID. This is a legacy  
-- issue but also can happen on ID changes.  
-- COMMENTED OUT 6/3/2014 JWJ; this check seems to occur better at the insert level  
--BEGIN TRANSACTION  
--UPDATE dbo.ida_prov_trans_badgemaster  
--SET ptbm_action = 'U',  
-- ptbm_bm_id_no = Cast(aid_username AS Integer)  
--FROM dbo.ida_prov_trans_badgemaster  
--JOIN dbo.ida_alternative_id with(nolock) ON  
-- aid_uid_id_no = ptbm_uid_id_no  
-- AND aid_obsolete = 'N'  
-- AND aid_id_type = @BM_IDTYPE  
-- AND aid_primary = 'Y'  
--WHERE ptbm_last_chg_batch_id = @batchid  
-- AND ptbm_action = 'I'     -- just look at Inserts  
--COMMIT TRANSACTION  
  

--resume here 9/8/2016 for optimization   
--refactor to not use the view if we can help it...  
--well FRICK the view has schema binding but no indexes added to it... go figure...  
--well on that entertaining note I'll head home and return 9/8  
--note some notice with(noexpand) may help in guiding a query to use a filtered index or an index on a view  
--http://sqlperformance.com/2013/04/t-sql-queries/optimizer-limitations-with-filtered-indexes  
-- 3.1  
-- Update People who have a different SIS ID in BM  
PRINT 'Section 3.1 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
(ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_action,  
 ptbm_last_chg_id,  
 ptbm_last_chg_batch_id)  
Select 
  -- bm.aid_uid_id_no,  
  bm.pid_uid,  
  tbm.identno,  
  'U',  
  @userid,  
  @batchid  
  --select bm.aid_uid_id_no, tbm.identno,tbm.StudentID,Cast(sisid.aid_username AS Integer) as ida_sisid,tbm.nationalID,ISNULL(uss.uss_ssn,tbm.nationalID) as 'coalesce ssn', LEFT(uss.uss_ssn,1) 'left 1 ida sssn', LEFT(tbm.nationalID,1) as 'left 1 tbm ssn' 
-- SELECT *
FROM 
        dbo.bgt_person_ids bm  

   JOIN 
     #tmpbm tbm
	 ON tbm.identno = Cast(bm.pid_username AS integer)  
    AND tbm.bmobsolete = 'N'  
    AND isnull(tbm.cardtype, '') NOT IN ('G', 'T')  
	AND tbm.BMCardSource IN ('M', 'D')     -- only update M or D cards  
	AND bm.pid_id_type = 'BMID'            -- /* @BM_IDTYPE */
	AND bm.pid_is_primary = 'Y'            -- /* @BM_IDTYPE */

   JOIN dbo.bgt_person_ids sisid ON  
        bm.pid_uid = sisid.pid_uid

    AND sisid.pid_id_type = 'SISID'              /* @SIS_IDTYPE */  
	AND sisid.pid_is_primary = 'Y'  

    LEFT OUTER JOIN dbo.bgt_ida_uid_ssn uss ON  
	    bm.pid_uid = uss.uss_uid_id_no  
    AND uss.uss_obsolete = 'N'   
    --AND uss.uss_sor_source_id IN (2,3) --to do: consider whether procedures outside of this one look for source in 2,3 to expand to 20 to cover workday; we could leave the 3 in place  
    AND uss.uss_sor_source_id IN (2,20)  

WHERE  
   (  tbm.StudentID <> Cast(sisid.pid_username AS Integer)  
		OR tbm.StudentID IS NULL AND sisid.pid_username IS NOT NULL  
		OR (tbm.nationalID <> ISNULL(uss.uss_ssn,tbm.nationalID) AND LEFT(uss.uss_ssn,1) <> '9')
		OR (tbm.nationalID <> ISNULL(uss.uss_ssn,tbm.nationalID)  AND LEFT(tbm.nationalID,1) = '9')
   )  

COMMIT TRANSACTION  

--	 ( tbm.StudentID <> Cast(sisid.aid_username AS Integer)
--		OR tbm.StudentID IS NULL AND sisid.aid_username IS NOT NULL

--        OR (tbm.nationalID <> ISNULL(uss.uss_ssn,tbm.nationalID) AND LEFT(uss.uss_ssn,1) <> '9')
--		OR (tbm.nationalID <> ISNULL(uss.uss_ssn,tbm.nationalID)  AND LEFT(tbm.nationalID,1) = '9')
--	)



--3.2 People who have different PDiv or Different Status  
-- Don't Change Null Status. This is a different process.  
PRINT 'Section 3.2 Begin.';  
Begin TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
(ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_action,  
 ptbm_last_chg_id,  
 ptbm_last_chg_batch_id)  

Select bm.pid_uid,  
  tbm.identno,  
  'U',  
  @userid,  
  @batchid  

-- SELECT tbm.StudentStatus, stdt_pd_es.pat_enroll_status, tbm.StudentPrimeDiv, stdt_pd_es.pat_stdt_prime_div, *
FROM dbo.bgt_person_ids bm  
   JOIN 
        #tmpbm AS tbm ON 
        tbm.identno = CAST(bm.pid_username AS integer)  
    AND tbm.bmobsolete = 'N'  
    AND ISNULL(tbm.CardType, '') NOT IN ('G', 'T')  
	AND tbm.BMCardSource IN ('M', 'D')           -- only update M or D cards  
	AND tbm.TypeStudent IS NOT NULL              -- TypeStudent can not be NULL.  Carried over from se_attributes.  see v4 test data for more detail.  confer w/Jason to understand why.

	AND bm.pid_id_type = 'BMID'                  /* @BM_IDTYPE */  
	AND bm.pid_is_primary = 'Y'      

   JOIN dbo.bgt_person_attributes stdt_pd_es with(nolock) ON  
        bm.pid_uid = stdt_pd_es.pat_uid
    AND stdt_pd_es.pat_is_curr_stdt = 'Y'        -- @attr_enroll_status &  @attr_stdt_prime_div

WHERE  
    (( ISNULL(tbm.StudentStatus, '') <> ISNULL(stdt_pd_es.pat_enroll_status,'') )         -- Student Status is Different  
    OR (    ISNULL(tbm.StudentPrimeDiv, '') <> ISNULL(stdt_pd_es.pat_stdt_prime_div,'') ))   -- Student PDiv is Different  
   -- not already in the list to be updated  
  AND NOT EXISTS (SELECT 1  
                    FROM dbo.bgt_ida_prov_trans_badgemaster with(nolock)  
                    WHERE bm.pid_uid = ptbm_uid_id_no  
                      AND ptbm_action = 'U'  
                      AND ptbm_last_chg_batch_id = @batchid 
			      )  

COMMIT TRANSACTION  



--3.3 Names  
-- Insert Name Change Data  
PRINT 'Section 3.3 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
(ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_action,  
 ptbm_firstname,  
 ptbm_lastname,  
 ptbm_firstnameprefsub,  
 ptbm_fullnameofrecord,    
 ptbm_last_chg_id,  
 ptbm_last_chg_batch_id)  
 SELECT DISTINCT  
uidreg.pid_uid,  
uidreg.pid_username,  
'UPDATENAME',  
uidreg.ptbm_firstname,  
uidreg.ptbm_lastname,  
case when (  (uidreg.priroleid = 2 AND curstdt.pat_uid IS NOT NULL)   
   --OR (uidreg.priroleid = 3 AND curempl.uat_uid_id_no IS NOT NULL))  
   OR (uidreg.priroleid = 20 AND curempl.pat_uid IS NOT NULL))  
        then case when  isnull(uidreg.un_familar_name,'') <> ''  
           then  Left(Rtrim(uidreg.un_familar_name), 25)  
           else  Left(Rtrim(uidreg.un_first_name), 25)  
           end  
        else Left(Rtrim(uidreg.un_first_name), 25)  
        end ,  
uidreg.ptbm_fullnameofrecord ,  
@userid,  
@batchid  
-- SELECT uidreg.aid_uid_id_no, tbm.IdentNo, uidreg.ptbm_firstname, tbm.FirstName,uidreg.ptbm_lastname , tbm.LastName  
-- SELECT *
FROM 
        dbo.bgt_person_ids bm  
   JOIN 
        #tmpbm tbm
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
  OR (CASE  when ( (uidreg.priroleid = 2 AND curstdt.pat_uid IS NOT NULL)   
     -- OR (uidreg.priroleid = 3 AND curempl.uat_uid_id_no IS NOT NULL))  
      OR (uidreg.priroleid = 20 AND curempl.pat_uid IS NOT NULL))  
     THEN case when  isnull(uidreg.un_familar_name,'') <> ''  
        THEN  Left(Rtrim(uidreg.un_familar_name), 25)  
        ELSE  Left(Rtrim(uidreg.un_first_name), 25)  
        END  
     ELSE Left(Rtrim(uidreg.un_first_name), 25)  
     END   <> ISNULL(tbm.FirstNamePrefSub, ''))  
  OR (uidreg.ptbm_fullnameofrecord <> ISNULL(tbm.FullNameofRecord, ''))  


COMMIT Transaction  





-- 3.4 HR Data  
-- Update People who have a different HR ID in BM and ssn comparisons...  
PRINT 'Section 3.4 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
(ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_action,  
 ptbm_last_chg_id,  
 ptbm_last_chg_batch_id)  
Select bm.pid_uid,  
  identno,  
  'U',  
  @userid,  
  @batchid  
-- select bm.aid_uid_id_no, identno  
-- SELECT *
FROM 
        dbo.bgt_person_ids bm  
   JOIN 
        #tmpbm tbm  
	 ON tbm.identno = Cast(bm.pid_username AS integer)  
    AND tbm.bmobsolete = 'N'  
    AND isnull(tbm.cardtype, '') NOT IN ('G', 'T')  
	AND tbm.BMCardSource IN ('M', 'D')           -- only update M or D cards  
	AND bm.pid_id_type = 'BMID'                  -- /* @BM_IDTYPE */
	AND bm.pid_is_primary = 'Y'            

   JOIN dbo.bgt_person_ids hrid
     ON hrid.pid_uid = bm.pid_uid
    AND hrid.pid_id_type = 'HRID'
    AND hrid.pid_is_primary = 'Y'
    AND hrid.pid_username NOT LIKE 'E%' --consider left(x,1) = 'E' for performance "sargable"  

   JOIN dbo.bgt_idt_workday_worker_core_stage iwwcs WITH(NOLOCK)  
     ON iwwcs.Worker_Id = hrid.pid_username
     --potentially redundant if we block them from inserts...  
     --AND iwwcs.EmployeeType NOT IN ('Collaborating_Investigator','Classified_Investigator')  
    AND iwwcs.EmployeeType NOT IN ('Collaborating_Investigator') --updated 12/2/2020  
    AND iwwcs.JobTitle NOT IN ('NID')  

   LEFT OUTER JOIN dbo.bgt_ida_uid_ssn uss  
     ON bm.pid_uid = uss.uss_uid_id_no  
    AND uss.uss_obsolete = 'N'   
    --AND uss.uss_sor_source_id IN (2,3)  
    AND uss.uss_sor_source_id IN (2,20)  
    --select distinct uss_sor_source_id from dbo.ida_uid_ssn uss  

WHERE   
  (   
    
  RIGHT('000000' + CONVERT(VARCHAR(10),ISNULL(tbm.EmpID,0)), 6) <> RTRIM(hrid.pid_username)  --is this workday worker_id compatable? Todo : review this logic for workday  
  --OR tbm.EmpID IS NULL AND hrid.aid_username IS NOT NULL  
        OR (tbm.nationalID <> ISNULL(uss.uss_ssn,tbm.nationalID) AND LEFT(uss.uss_ssn,1) <> '9')  
  OR (tbm.nationalID <> ISNULL(uss.uss_ssn,tbm.nationalID)  AND LEFT(tbm.nationalID,1) = '9')  
  --added below 8/12/2021  
  OR (tbm.nationalid IS NULL AND uss.uss_ssn IS NOT NULL)  
 )   
   

COMMIT TRANSACTION   




-- ***************************************************  
-- 4.1 ReActivate Student Fields  
PRINT 'Section 4.1 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
( ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_action,  
 ptbm_last_chg_batch_id)  
SELECT bm.pid_uid,  
  IdentNo,  
  'ACTSTDT',  
  @batchid  
-- select aid_uid_id_no, identno  
-- SELECT *
FROM 
        dbo.bgt_person_ids bm  
   JOIN 
        #tmpbm AS tbm ON 
        tbm.identno = CAST(bm.pid_username AS integer)  
    AND tbm.bmobsolete = 'N'  
    AND ISNULL(tbm.CardType, '') NOT IN ('G', 'T')  
	AND tbm.BMCardSource IN ('M', 'D')           -- only update M or D cards  
	AND tbm.TypeStudent IS NULL                  -- They are a current student, but not marked in BM  
	AND bm.pid_id_type = 'BMID'                  /* @BM_IDTYPE */  
	AND bm.pid_is_primary = 'Y'     

   JOIN dbo.bgt_person_attributes stdt_es
	 ON bm.pid_uid = stdt_es.pat_uid
	AND stdt_es.pat_is_curr_stdt = 'Y'           /* @attr_is_current_stdt */ 

WHERE
   stdt_es.pat_is_ac_stdt_eligible = 'Y'         /* @attr_is_ac_stdt_eligible */ 


COMMIT TRANSACTION  




-- 4.2 ReActivate Employee Fields  
PRINT 'Section 4.2 Begin.';  
BEGIN TRANSACTION  
  
INSERT dbo.bgt_ida_prov_trans_badgemaster
( ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_action,  
 ptbm_last_chg_batch_id)  
SELECT bm.pid_uid,  
  tbm.IdentNo,  
  'ACTEMPL',  
  @batchid  
-- select bm.aid_uid_id_no, identno  
--SELECT *
FROM 
        dbo.bgt_person_ids bm  
   JOIN 
        #tmpbm AS tbm ON 
        tbm.identno = CAST(bm.pid_username AS integer)  
    AND tbm.bmobsolete = 'N'  
    AND ISNULL(tbm.CardType, '') NOT IN ('G', 'T')  
	AND tbm.BMCardSource IN ('M', 'D')           -- only update M or D cards  
	AND tbm.TypeEmployee IS NULL                 -- They are a current Employee, but not marked in BM  
	AND bm.pid_id_type = 'BMID'                  /* @BM_IDTYPE */  
	AND bm.pid_is_primary = 'Y'  

   JOIN dbo.bgt_person_attributes cur_empl with(nolock) on  
        cur_empl.pat_uid = bm.pid_uid
	AND cur_empl.pat_is_curr_empl = 'Y'          /* @attr_is_curr_empl */  

   JOIN dbo.bgt_person_ids empl_id with(nolock)  ON  
        empl_id.pid_uid = cur_empl.pat_uid
    AND empl_id.pid_id_type = 'HRID'             /* @WD_IDTYPE */
	AND empl_id.pid_is_primary = 'Y'

   JOIN dbo.bgt_idt_workday_worker_core_stage iwwcs WITH(NOLOCK) ON 
        iwwcs.Worker_Id = empl_id.pid_username

    --AND ISNULL(iwwcs.EmployeeType,'') NOT IN ('Student','WashU_Student','Student_Clerkship','Collaborating_Investigator','Classified_Investigator') --to do review this list (compare against primary affiliation logic too?) should we include these student related contingent worker types?  
    AND ISNULL(iwwcs.EmployeeType,'') NOT IN ('Student','WashU_Student','Student_Clerkship','Collaborating_Investigator') --updated 12/2/20  
    --alternatively we could have checked workertype academic affiliate with an (x OR Y) block instead of the isnull(x,'') ... to support academic affiliates; they have null employee types  
    AND iwwcs.JobTitle NOT IN ('NID')  
    --select distinct employeetype from dbo.idt_workday_worker_core_stage iwwcs WITH(NOLOCK)  
 
COMMIT TRANSACTION  



-- 5.1  Update the data values for 'U', "ACTSTDT', and ACTEMPL records  
-- This is the Student Data  
-- For 'U' (update) we get the existing Type Student value which is the  
-- "key" value for decideing if the student is active or not.   
-- For the Card Status, If we have already set it in the trans table, then use that value.  
 -- Otherwise use the existing value in Badgemaster.  
-- All of the rest use the Attribute data values.  
PRINT 'Section 5.1 Begin.';  
Begin TRANSACTION  
UPDATE dbo.bgt_ida_prov_trans_badgemaster 
SET  ptbm_sis_id_no = CAST(sisid.pid_username AS integer)  
    ,ptbm_national_id = ssn.uss_ssn  
    ,ptbm_student_status = stdt_pd_es.pat_enroll_status  
    ,ptbm_student_primediv = stdt_pd_es.pat_stdt_prime_div
    ,ptbm_firstname =uidreg.ptbm_firstname  
    ,ptbm_lastname = uidreg.ptbm_lastname  
    ,ptbm_firstnameprefsub = CASE WHEN ( (uidreg.priroleid = 2 AND stdt_pd_es.pat_uid IS NOT NULL)   
                 --OR (uidreg.priroleid = 3 AND curempl.uat_uid_id_no IS NOT NULL))  
                 OR (uidreg.priroleid = 20 AND curempl.pat_uid IS NOT NULL))  
                THEN CASE WHEN ISNULL(uidreg.un_familar_name,'') <> ''  
                   THEN LEFT(RTRIM(uidreg.un_familar_name),25)  
                   ELSE LEFT(RTRIM(uidreg.un_first_name),25)  
                   END  
                ELSE LEFT(RTRIM(uidreg.un_first_name), 25)  
                END  
    ,ptbm_fullnameofrecord = uidreg.ptbm_fullnameofrecord  
    ,ptbm_student_type = CASE ptbm_action  
         WHEN 'U' THEN tbm.TypeStudent  
         WHEN 'ACTSTDT' THEN '3'  
         WHEN 'ACTEMPL' THEN tbm.TypeStudent  
       END  
    ,ptbm_card_status = CASE WHEN ptbm_card_status IS NOT NULL  
        THEN ptbm_card_status  
        ELSE tbm.CardStatus  
         END  
--select CAST (sisid.aid_username AS integer), ssn.uss_ssn,stdt_es.uat_attr_value,stdt_pd.uat_attr_value,uidreg.ptbm_firstname,uidreg.ptbm_lastname,uidreg.priroleid,curstdt.uat_uid_id_no ,curempl.uat_uid_id_no,uidreg.un_familar_name,uidreg.un_first_name,uidreg.ptbm_fullnameofrecord, ptbm_action, tbm.TypeStudent, ptbm_card_status,tbm.CardStatus  
--SELECT *
FROM dbo.bgt_ida_prov_trans_badgemaster prov_bm

    JOIN dbo.bgv_idav_primary_role_with_uid_name uidreg 
	  ON uidreg.pid_username = prov_bm.ptbm_bm_id_no

	JOIN 
         #tmpbm AS tbm 
	  ON tbm.IdentNo = prov_bm.ptbm_bm_id_no  
     AND ( tbm.CardType IS NULL  
      OR tbm.CardType NOT IN ( 'G', 'T' )  
         )  

   LEFT OUTER JOIN dbo.bgt_person_attributes stdt_pd_es WITH(NOLOCK) ON  
         stdt_pd_es.pat_uid = prov_bm.ptbm_uid_id_no
     AND stdt_pd_es.pat_is_curr_stdt = 'Y'                                -- current student     

   LEFT OUTER JOIN dbo.bgt_person_attributes curempl WITH(NOLOCK) ON
         curempl.pat_uid = uidreg.pid_uid  
     AND curempl.pat_is_curr_empl = 'Y'                                   -- current employee

   LEFT OUTER JOIN dbo.bgt_person_ids sisid ON                   -- sis id
         ptbm_uid_id_no = sisid.pid_uid
     AND sisid.pid_id_type = 'SISID'                                      /* @SIS_IDTYPE */
	 AND sisid.pid_is_primary = 'Y'

   LEFT OUTER JOIN dbo.bgt_ida_uid_ssn ssn WITH ( NOLOCK ) ON  -- SSN  
         ssn.uss_uid_id_no = ptbm_uid_id_no  
     AND ssn.uss_obsolete = 'N'  

WHERE 
		 ptbm_last_chg_batch_id =  @batchid
     AND ptbm_action IN ( 'U', 'ACTSTDT', 'ACTEMPL' )  

COMMIT TRANSACTION 




-- 5.2 Now update Employee data for 'U', "ACTSTDT', and ACTEMPL records  
PRINT 'Section 5.2 Begin.';  
Begin TRANSACTION  
Update dbo.bgt_ida_prov_trans_badgemaster
SET ptbm_empl_id_no = Cast(empl_id.pid_username AS Integer),  
 ptbm_empl_type = Case cur_empl.pat_is_curr_empl
     WHEN 'Y' /* @attr_is_curr_empl */ then CASE iwwcs.EmployeeType --empl_role.uat_attr_value  
            WHEN 'Academic' THEN '1' --WHEN 'ACAD' THEN '1'  
            ELSE '2'  
            END  
     Else Null  
     End,  
 ptbm_empl_facstaffdept = RIGHT(iwwcs.CostCenterHierarchyRollup,6),--empl_dept.uat_attr_value,  
 ptbm_empl_campus = CASE iwwcs.Campus --campus.uat_attr_value  
  --WHEN 'H' THEN 'D'  
 -- WHEN 'Danforth' THEN 'D'  
  WHEN 'Med School' THEN 'M'  
 -- WHEN '' THEN 'D'  
  ELSE 'D'  
  END   
--select Cast(empl_id.aid_username AS Integer) as 'ptbm_empl_id_no', Case cur_empl.uat_attr_code  When 17 then CASE iwwcs.EmployeeType WHEN 'Academic' THEN '1' ELSE '2' END Else Null End as ptbm_empl_type, RIGHT(iwwcs.CostCenterHierarchyRollup,6) as ptbm_empl_facstaffdept, CASE iwwcs.Campus WHEN 'Danforth' THEN 'D' WHEN '' THEN 'D' ELSE 'M' END as 'ptbm_empl_campus'  
--SELECT *  

FROM dbo.bgt_ida_prov_trans_badgemaster
   JOIN 
        #tmpbm AS tbm ON  
        tbm.IdentNo = ptbm_bm_id_no  
    AND (tbm.CardType IS NULL  
     OR tbm.CardType NOT IN ('G', 'T'))  

   LEFT OUTER JOIN dbo.bgt_person_ids empl_id WITH(NOLOCK) ON
        empl_id.pid_uid = ptbm_uid_id_no  
	AND empl_id.pid_id_type = 'HRID'                                      /* @WD_IDTYPE */  
	AND empl_id.pid_is_primary = 'Y'

   LEFT OUTER JOIN dbo.bgt_person_attributes cur_empl WITH(NOLOCK) ON
        cur_empl.pat_uid = ptbm_uid_id_no  
	AND cur_empl.pat_is_curr_empl = 'Y'                                   /* @attr_is_curr_empl */

   LEFT OUTER JOIN dbo.bgt_idt_workday_worker_core_stage iwwcs WITH(NOLOCK) ON 
        iwwcs.Worker_Id = empl_id.pid_username

--WHERE ISNULL(iwwcs.EmployeeType,'') NOT IN ('Collaborating_Investigator','Classified_Investigator')  
WHERE ISNULL(iwwcs.EmployeeType,'') NOT IN ('Collaborating_Investigator') --updated 12/2/2020  
    AND iwwcs.JobTitle NOT IN ('NID')  
    AND  ptbm_action IN ( 'U', 'ACTSTDT', 'ACTEMPL')  
	AND empl_id.pid_username NOT LIKE 'E%' --IN ('E01234','E01235','E01236') --Ken Koch created these with an E...so I'm tossing them out  
	AND ptbm_last_chg_batch_id = @batchid  
  
COMMIT TRANSACTION  




-- Create Deactive transaction ptbm_action = 'DELSTDT'  
-- 6.1 The DS action blanks out the TypeStudent field for non-students  
PRINT 'Section 6.1 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
( ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_sis_id_no,  
 ptbm_action,  
 ptbm_last_chg_batch_id)  
SELECT stdtdel.pid_uid,  
  IdentNo,  
  StudentId,  
  'DELSTDT',  
  @batchid  
-- select aid_uid_id_no, identno  
-- SELECT *
FROM   
       #tmpbm AS tbm  
  JOIN dbo.bgt_person_ids stdtdel WITH(NOLOCK) ON
	   CAST(stdtdel.pid_username AS Integer) = tbm.StudentId  
   AND stdtdel.pid_id_type = 'SISID'             /* @SIS_IDTYPE */ 
   AND stdtdel.pid_is_primary = 'Y'
   AND tbm.TypeStudent IS NOT NULL
   AND tbm.BMObsolete = 'N'
   AND tbm.BMCardSource IN ('M', 'D')            -- provision D and M only  
   AND ISNULL(tbm.CardType, '') NOT IN ('G', 'T')

WHERE NOT EXISTS 
    (SELECT 1  
     FROM dbo.bgt_person_attributes stdtcurr WITH(NOLOCK)  
     WHERE   
            stdtdel.pid_uid = stdtcurr.pat_uid  
	    AND stdtcurr.pat_is_curr_stdt = 'Y')       /* @attr_is_current_stdt */   

  AND NOT EXISTS 
    (SELECT 1  
     FROM dbo.bgt_person_attributes awase
     WHERE 
	        stdtdel.pid_uid = awase.pat_uid
	    AND awase.pat_is_ac_stdt_eligible = 'Y')  /* @attr_is_ac_stdt_eligible */     

COMMIT TRANSACTION  




-- 6.2 The DEL action blanks out the TypeEmployee for non-employee  
PRINT 'Section 6.2 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
( ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_empl_id_no,  
 ptbm_action,  
 ptbm_last_chg_batch_id)  
SELECT bmid.pid_uid,  
  IdentNo,  
  emplid.pid_username,  
  'DELEMPL',  
  @batchid  
-- select bmid.aid_uid_id_no, identno  
-- SELECT *
FROM   
        #tmpbm AS tbm  
   JOIN dbo.bgt_person_ids bmid WITH(NOLOCK) ON  
        CAST(bmid.pid_username AS INTEGER) = tbm.IdentNo
	AND bmid.pid_id_type = 'BMID'                /* @BM_IDTYPE */  
	AND bmid.pid_is_primary = 'Y'
    AND tbm.TypeEmployee IS NOT NULL  
    AND tbm.BMObsolete = 'N'  
    AND tbm.BMCardSource IN ('M', 'D')  
    AND ISNULL(tbm.CardType, '') NOT IN ('G', 'T')  

   JOIN dbo.bgt_person_ids emplid WITH(NOLOCK) ON  
        emplid.pid_uid = bmid.pid_uid
    -- AND emplid.aid_id_type = 3                /* @HR_IDTYPE */  
    AND emplid.pid_id_type = 'HRID'              /* @WD_IDTYPE */
    AND emplid.pid_is_primary = 'Y'
	AND emplid.pid_username NOT LIKE 'E%'        --introduced during testing ....grrr  

   JOIN dbo.bgt_idt_workday_worker_core_stage iwwcs WITH(NOLOCK) ON 
        iwwcs.Worker_Id = emplid.pid_username
    AND iwwcs.JobTitle NOT IN ('NID')  
    --for workday exclude retirees similar to not existence check below for hrms  
    AND ISNULL(iwwcs.RetireeIndicator,0) = 0  

WHERE NOT EXISTS 
      (  SELECT 1  
         FROM 
                dbo.bgt_person_attributes curr_empl WITH(NOLOCK)
         WHERE   
                bmid.pid_uid = curr_empl.pat_uid  
		    AND curr_empl.pat_is_curr_empl = 'Y'    /* @attr_is_curr_empl */  
      )  

AND NOT EXISTS 
      ( SELECT 1  
        FROM 
              dbo.bgt_person_attributes awase
        WHERE
		      bmid.pid_uid = awase.pat_uid
		  AND awase.pat_is_ac_stdt_eligible = 'Y'   /* @attr_is_ac_stdt_eligible */     
      )  

COMMIT TRANSACTION




-- 7.1 Use RETIREE to set up retiree cards for printing  
PRINT 'Section 7.1 Begin.';  
BEGIN TRANSACTION  
INSERT dbo.bgt_ida_prov_trans_badgemaster
( ptbm_uid_id_no,  
 ptbm_bm_id_no,  
 ptbm_empl_id_no,  
 ptbm_action,  
 ptbm_last_chg_batch_id)  
SELECT bmid.pid_uid,  
  tbm.IdentNo,  
  CAST(emplid.pid_username AS INTEGER), --emplid.aid_username,  
  'RETIREE',  
  @batchid  
-- select bmid.aid_uid_id_no, bm.identno 
-- SELECT *
FROM   
        --select * from #tmpbm where identno in (50760,2441,147354,68355,708)  
        #tmpbm AS tbm  

   JOIN dbo.bgt_person_ids bmid WITH(NOLOCK) ON
        bmid.pid_username = CONVERT(VARCHAR(256), tbm.IdentNo)  
	AND bmid.pid_id_type = 'BMID'                   /* @BM_IDTYPE */
	AND bmid.pid_is_primary = 'Y'
    AND tbm.bmobsolete = 'N'  
    AND tbm.BMCardSource IN ('M', 'D')  
    AND ISNULL(tbm.cardtype, '') NOT IN ('G', 'T')  
    AND ( ISNULL(tbm.CardType, '') <> 'FN'  
     OR ISNULL(tbm.CardStatus, '') <> 'A'  
     OR ISNULL(tbm.TypeEmployee, '') <> '1'   
     OR ISNULL(tbm.EmployeeStatus, '') <> 'R'    --I don't think we would expect an 'R' from workday anymore  
     OR ISNULL(tbm.Affiliation, '') <> 'Retiree'  
     OR tbm.ExpirationDate IS NULL)  

   JOIN dbo.bgt_person_ids emplid WITH(NOLOCK) ON
        emplid.pid_uid = bmid.pid_uid
	AND emplid.pid_id_type = 'HRID'              /* @HR_IDTYPE */
	AND emplid.pid_is_primary = 'Y'
	--AND emplid.aid_username NOT LIKE 'N%'
	AND emplid.pid_username NOT LIKE 'E%'        --introduced during testing ....grrr  

   JOIN dbo.bgt_idt_workday_worker_core_stage iwwcs WITH(NOLOCK) ON 
		iwwcs.Worker_Id = emplid.pid_username
    AND iwwcs.JobTitle NOT IN ('NID')  
    AND ISNULL(iwwcs.RetireeIndicator,0) = 1  
    AND iwwcs.WorkerStatus = 'Retired'  
    
COMMIT TRANSACTION  



CLEAN_UP:  
-- Mark the status of the Transactions as NEW, which makes them ready for processing  
PRINT 'Start Cleanup.';  
  
UPDATE dbo.bgt_ida_prov_trans_badgemaster  
SET ptbm_status = 'New'  
WHERE ptbm_last_chg_batch_id = @batchid  
  
  
-- Set the end state on the batch record  
SELECT @totalcnt = COUNT(*)  
FROM dbo.bgt_ida_prov_trans_badgemaster WITH(NOLOCK)  
WHERE ptbm_last_chg_batch_id = @batchid  
  
UPDATE dbo.bgt_ida_reg_batch  
SET rb_process_end_dt = GETDATE(),  
 rb_batch_status = 'END',  
 rb_transaction_cnt = @totalcnt,  
 rb_user_batch_id = @userid,  
 rb_maint_dt = GETDATE()  
WHERE rb_id_no = @batchid  
  
-- drop temp tables  
--DROP TABLE #tmpUidWuPR;  
IF OBJECT_ID('tempdb..#tmpbm') IS NOT NULL  
    DROP TABLE #tmpbm  
;  
  
--DROP TABLE #tmpbm;  
  
EVAL_RESULTS:  
 IF @err_cd < -1    
  BEGIN  
  RAISERROR('',2,-1,@err_cd)  
  SELECT @returncode = @err_cd  
  GOTO RET_TO_CALLER  
  END  
  
RET_TO_CALLER:  
-- SELECT @returncode AS 'ReturnValue', @err_cd AS 'Error'
  
RETURN @returncode  

GO



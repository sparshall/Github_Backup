SELECT stdt_prime_div.uat_attr_value 
FROM dbo.ida_uid_attributes stdt_prime_div 
WHERE stdt_prime_div.uat_uid_id_no = 1000001332 
AND stdt_prime_div.uat_id_no = (SELECT MAX(x.uat_id_no) FROM dbo.ida_uid_attributes  x WHERE x.uat_uid_id_no = stdt_prime_div.uat_uid_id_no AND x.uat_attr_code = 1 AND x.uat_obsolete = 'N')

SELECT TOP 10 * FROM dbo.ida_uid_ssn 
            WHERE uss_id_no = 
                ( SELECT MAX( x.uss_id_no ) 
                    FROM dbo.ida_uid_ssn x 
                    WHERE x.uss_uid_id_no = ida_uid_ssn.uss_uid_id_no 
                )
--				AND uss_obsolete = 'N'
				and uss_uid_id_no = 1000001332

select uss_obsolete, count(*) from dbo.ida_uid_ssn group by uss_obsolete
select uss_uid_id_no, count(*) from dbo.ida_uid_ssn group by uss_uid_id_no having count(*) > = 1

SELECT count(*) FROM dbo.ida_uid_ssn y
	where y.uss_obsolete = 'Y' 
	and not exists ( select 1 from dbo.ida_uid_ssn x where x.uss_uid_id_no = y.uss_uid_id_no and isnull(x.uss_obsolete,'N') = 'N' )
SELECT count(*) FROM dbo.ida_uid_ssn y
	where y.uss_obsolete = 'Y' 
	and exists ( select 1 from dbo.ida_uid_ssn x where x.uss_uid_id_no = y.uss_uid_id_no and isnull(x.uss_obsolete,'N') = 'N' )
-- 
select count(distinct uss_uid_id_no) from dbo.ida_uid_ssn -- 500K
select count(distinct uss_ssn) from dbo.ida_uid_ssn -- 500K
select uss_ssn,count(*) from dbo.ida_uid_ssn group by uss_ssn having count(*) > 1

SELECT * FROM dbo.ida_uid_ssn where uss_ssn = '001626901'
SELECT * FROM dbo.ida_uid_ssn where uss_ssn = '619217481'


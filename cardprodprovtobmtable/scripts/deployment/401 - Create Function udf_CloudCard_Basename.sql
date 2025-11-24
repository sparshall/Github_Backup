USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


--Take the WUPeopleID CloudCard uses to identify the student pictures and convert it to a text string containing
--the common name for the individual from active directory, the wupeopleid, and a download timestamp
-- Match test: SELECT Student_Info.dbo.udf_CloudCard_Basename( 1 ) 
-- No-match test: SELECT Student_Info.dbo.udf_CloudCard_Basename( 123 ) 

--7.26.23 Stephen Foster CHG0046778
--8.22.23 Stephen Foster CHG0047277, changed filename

CREATE FUNCTION [dbo].[udf_CloudCard_Basename] (@CCidentifier varchar(32))
RETURNS varchar(120)
WITH EXECUTE AS CALLER
AS
BEGIN
return(	select
isnull( 
		(
		 select top 1 @CCidentifier 
		 FROM bgt_wupeopleid_xref
		 where cast(wupeopleid as varchar(32)) = @CCidentifier
		)
        , '_NO-MATCH_' + @CCidentifier 
	  )
)
END;
GO

--select ( select dbo.udf_CloudCard_Basename( '1353726414' ) as basename )




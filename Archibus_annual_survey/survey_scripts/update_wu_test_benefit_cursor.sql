/****** Script for SelectTopNRows command from SSMS  ******/
use [WusmArchibus]
Go

Declare @bl_id varchar(100)
Declare @fl_id  varchar(100)
Declare @rm_id varchar(100)
Declare @dv_id varchar(100)
Declare @serv_rm_id varchar(100)

Declare rmList cursor for
SELECT  [bl_id]
      ,[fl_id]
      ,[rm_id]     
  FROM afm.wu_test_data_benefit

  open rmList

Fetch Next from rmList into @bl_id,@fl_id,@rm_id
      

While (@@FETCH_STATUS = 0)
Begin
	select @serv_rm_id = serv_rm_id from WusmArchibus.afm.survey_serv_rm where survey_bl = @bl_id and 
      survey_fl = @fl_id and survey_rm = @rm_id
	update afm.wu_test_data_benefit set  serv_rm_id = @serv_rm_id where bl_id = @bl_id and 
      fl_id = @fl_id and rm_id = @rm_id
	Fetch Next from rmList into @bl_id,@fl_id,@rm_id
End

CLOSE rmList

DEALLOCATE rmlist
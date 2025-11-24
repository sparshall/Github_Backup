use
WusmArchibus_dev
-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Scott Parshall
-- Create date: 04-22-2025
-- Description:	Stored procedure to insert values into em status audit table 
-- =============================================
create PROCEDURE afm.insert_into_wu_wd_em_status_change_audit
	-- Add the parameters for the stored procedure here
			@em_id char(64),
			 @em_number char(64),
			  @em_std char(64),
			   @wu_loa int,
			    @wu_is_employee int,
				 @wu_is_student int,
		@wu_type char(20),
		@wu_current_status_old varchar(50),
		 @status_old varchar(50),
		 @wu_current_status varchar(50),
		 @status varchar(50),		 
		 @wu_date_maint DATETIME 		
			
		

		
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	insert into wu_wd_em_status_change_audit([em_id]
      ,[em_number]
      ,[em_std]
      ,[wu_loa]
      ,[wu_is_employee]
      ,[wu_is_student]
	  ,[wu_type]
      ,[wu_current_status_old]
      ,[wd_status_old]
      ,[wu_current_status]
      ,[wd_status]
      ,[wu_date_maint]
      ,[changedatetime])
	  values
	  (@em_id, @em_number,@em_std,  @wu_loa,  @wu_is_employee, @wu_is_student, @wu_type, @wu_current_status_old, @status_old, @wu_current_status, @status,  @wu_date_maint, GetDate())
		
END
GO

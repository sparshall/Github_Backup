USE [WUSMArchibus_dev]
GO
/****** Object:  StoredProcedure [afm].[wu_log_open]    Script Date: 4/12/2024 2:15:26 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Scott Parshall
-- Create date: 2024-04-12
-- Description:	Termination cleanup and change roles
-- Returns:     terminated employees and changes roles
-- Parameters: @SearchStr: text to search for
--				
-- =============================================
create or alter PROCEDURE [afm].[wu_termination_cleanup_chg_roles]
	 
	 
AS
BEGIN
	Declare @em_id char(64);
	Declare @wu_term_date DATETIME ;
	Declare @wu_date_maint DATETIME ;
	Declare @role_name char(64)

	Declare emList cursor for

	select  [em_id] ,[wu_term_date],[wu_date_maint]
		FROM [afm].[em] as em
		where (wu_current_status is null
		or (wu_current_status not like 'Active' and wu_current_status Not Like 'On Leave')) 
		and wu_term_date is null
	
	open emList

	Fetch Next From emList into @em_id, @wu_term_date, @wu_date_maint

	While (@@FETCH_STATUS = 0)
		Begin
		update [afm].[em] set wu_term_date = @wu_date_maint where  em_id = @em_id
		Fetch Next From emList into @em_id, @wu_term_date, @wu_date_maint
		End

	CLOSE emList

	DEALLOCATE emList

	Declare rlList cursor for
	
     SELECT 
	  a_user.role_name
      ,[em_id]     
		FROM [afm].[em] as em
		join afm.afm_users as a_user on em.em_id = a_user.user_name
		where (wu_current_status is null
		or (wu_current_status not like 'Active' and wu_current_status Not Like 'On Leave')) 
		and a_user.role_name != 'GENERAL BOOKING - WUSTL'
 
 	open rlList

	Fetch Next From rlList into @role_name, @em_id

	While (@@FETCH_STATUS = 0)
	Begin
		update afm.afm_users set role_name =  'GENERAL BOOKING - WUSTL' where user_name = @em_id 
		Fetch Next From rlList into @role_name, @em_id
		End
	CLOSE rlList

	DEALLOCATE rlList

 END
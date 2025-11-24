USE [WusmArchibus_dev]
GO
/****** Object:  StoredProcedure [afm].[wu_log_open]    Script Date: 4/12/2024 2:15:26 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Scott Parshall
-- Create date: 2024-04-12
-- Description:	Searches for text search in objects
-- Returns:     object list with text in it
-- Parameters: @SearchStr: text to search for
--				
-- =============================================
create PROCEDURE [afm].[wu_text_search_in_objects]
	 @SearchStr varchar(250)
	
AS
BEGIN


SELECT OBJECT_NAME(object_id) as 'Object_Name', definition, *
  FROM sys.sql_modules
 WHERE definition LIKE '%'+@SearchStr+'%'

 END
/*
 * Created On: 2024/03/19
 * Created By: Christopher Ternovan
 */
USE [BadgeMasterDB]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE dbo.bgt_prod_batch (
	pb_id_no				int	IDENTITY(1,1)	NOT NULL,
    pb_batch_type           varchar(15)			NOT NULL,
    pb_batch_status         varchar(15)			NOT NULL,
    pb_transaction_cnt      int,
    pb_transaction_error    int,
    pb_process_start_dt     datetime			NOT NULL,
    pb_process_end_dt       datetime,
    pb_log_sent             bit,
    pb_orig_dt              datetime,
    pb_maint_dt             datetime,
    pb_last_chg_id          int
)
GO

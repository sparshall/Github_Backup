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

CREATE TABLE dbo.bgt_prod_log (
    ppl_pb_id_no            int             NOT NULL,
    ppl_process_name        varchar(50)     NOT NULL,
    ppl_process_step        varchar(50)     NOT NULL,
    ppl_process_action      varchar(50)     NOT NULL,
    ppl_process_status      varchar(50)     NOT NULL,
    ppl_insert_cnt          int,
    ppl_update_cnt          int,
    ppl_delete_cnt          int,
    ppl_activity_cnt        int,
    ppl_orig_dt             datetime        NOT NULL,
    ppl_maint_dt            datetime,
    ppl_last_chg_id         int             NOT NULL
)
GO

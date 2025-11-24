/****** Script for SelectTopNRows command from SSMS  ******/
USE [WUSMArchibus]

SELECT TOP (1000) bl_id,*
  FROM [afm].[bl]
  order by 1 desc

SELECT TOP (1000) bl_id,fl_id,*
  FROM [afm].[fl]
  order by 1 desc, 2 desc


SELECT TOP (1000) bl_id,fl_id,rm_id,*
  FROM [afm].[rm]
  order by 1 desc, 2 desc, 3 desc

SELECT bl_id, count(*)
  FROM [afm].[fl]
  group by bl_id
  order by 2 desc

SELECT bl_id,fl_id,count(*)
  FROM [afm].[rm]
  group by bl_id, fl_id
  order by 3 desc


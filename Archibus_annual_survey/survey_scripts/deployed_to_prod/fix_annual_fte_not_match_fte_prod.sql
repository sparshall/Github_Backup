USE [WUSMArchibus]
-- Reset the annual_fte to match the FTE. DO this at the start of every survey.
-- Further adjustments to this field will be made in wu_date_em_update
-- SEP 04-23-2024 - add the missing update to set Annual_FTE to match the FTE

update em set annual_fte = isnull(fte,0)
-- select em_std, em.em_id, fte, annual_fte, em.status
from afm.em
where em.status = 'Active'
and isnull(annual_fte,0) <> isnull(fte,0)
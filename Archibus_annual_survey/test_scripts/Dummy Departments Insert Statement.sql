/******************************************************************************************
Purpose: Adds values to required tables to create dummy departments
Author: Eric Hammann
Date: 4/10/2024
******************************************************************************************/

INSERT INTO [afm].[md]
           ([name]
           ,[md_id]
           ,[md_occ_rollup]
           ,[wusm_flag]
           ,[school_admin_other])
         
     VALUES
           ('Barnes-JewishHospital','BJH10000','Dean','Y','School of Medicine'),
		   ('BJC Healthcare','BJC10000','Dean','Y','School of Medicine')
		   --('Deans Available','WUSM0002','Dean','Y','School of Medicine'),
		   --('Lactation Room','WUSM0003','Dean','Y','School of Medicine'),
		   --('University of Health Sciences and Pharma','UHSP1000','UHSP','Y','School of Medicine'),
		   --('Central Institute for the Deaf','CID10000','CID','Y','School of Medicine'),
		   --('Barnes-Jewish Hospital','BJH10000','BJC','Y','School of Medicine'), ALREADY EXISTS
		   --('St. Louis Childrens Hospital','SLCH1000','SLCH','Y','School of Medicine')
		   --('St. Louis Childrens Hospital','SLCH1000','SLCH','Y','School of Medicine'), DUPLICATE OF 21
		   --('St. Louis Childrens Hospital','SLCH1000','SLCH','Y','School of Medicine') DUPLICATE OF 21
           


INSERT INTO [afm].[bu]
           ([name],[bu_id],[md_id])
     VALUES
		   ('BJH Outpatient Services','BJH20009','BJH10000'),
		   ('BJC Healthcare','BJC20001','BJC10000')
		   --('Deans Available','WUSM20002','WUSM0002'),
		   --('Lactation Room','WUSM20003','WUSM0003'),
		   --('University of Health Sciences and Pharma','UHSP20001','UHSP1000'),
		   --('Central Institute for the Deaf','CID20001','CID10000'),
		   --('St. Louis Childrens Hospital','SLCH20001','SLCH1000'),
		   --('SLCH Radiology-MIR Clin','SLCH20002','SLCH1000'),
		   --('SLCH Radiology Nuclear Med','SLCH20003','SLCH1000')
		   --('BJH Diagnostic & Treatment','BJH20003','BJH10000')



INSERT INTO [afm].[dv]		
           ([bu_id],[name],[dv_id])		
           		
     VALUES	
			('BJH20005','BJH Executive Directors','BJH00050'),
			('BJH20005','BJH Clinical Directors','BJH00051'),
			('BJH20005','BJH Oncology Offices','BJH00052'),
			('BJH20003','BJH Ultrasound','BJH00053'),
			('BJH20009','BJH Psychiatry Clinic','BJH00054'),
			('BJH20009','BJH Surgery Specialty Clinic','BJH00056'),
			('BJH20009','BJH Surgical Care Clinic','BJH00057'),
			('BJH20009','BJH OB/GYN Clinic','BJH00058'),
			('BJH20009','BJH Medicine Clinic','BJH00059'),
			('BJH20004','Panera','BJH00060'),
			('BJC20001','BJC Community Health','BJC00200'),
			('BJC20001','BJC Executive Admin','BJC00201'),
			('BJC20001','BJC Government Relations','BJC00202'),
			('BJC20001','BJC Stratic Planning / Real Estate','BJC00203'),
			('BJC20001','BJC Managed Care','BJC00204'),
			('BJC20001','BJC Communications & Marketing','BJC00205'),
			('BJC20001','BJC Legal & Risk','BJC00206')
		   --('WUSM20001','Space Plan Reserve','WUSM0001'),
		   --('WUSM20002','Deans Available Space','WUSM0002'),
		   --('WUSM20003','Lactation Room','WUSM0003'),
		   --('UHSP20001','University of Health Sciences and Pharma','UHSP0001'),
		   --('CID20001','Central Institute for the Deaf Space','CID00001'),
		   --('BJH20003','BJH Radiology Nuclear Med','BJH00050'),
		   --('SLCH20001','St. Louis Childrens Hospital','SLCH0001'),
		   --('SLCH20002','SLCH Radiology-MIR Clin','SLCH0002'),
		   --('SLCH20003','SLCH Radiology Nuclear Med','SLCH0003'),
		   --('BJH20003','BJH Ambulatory Services','BJH00051')


--A note, the reason there are massive spaces is because someone didn't trim the dp_id in this table so the safer bet is to just leave the spaces in
INSERT INTO [afm].[dp]
           ([name],[dv_id],[dp_id],[manual],[active])
     VALUES
			('BJH Executive Directors','BJH20005','BJH00050'),
			('BJH Clinical Directors','BJH20005','BJH00051'),
			('BJH Oncology Offices','BJH20005','BJH00052'),
			('BJH Ultrasound','BJH20003','BJH00053'),
			('BJH Psychiatry Clinic','BJH20009','BJH00054'),
			('BJH Surgery Specialty Clinic','BJH20009','BJH00056'),
			('BJH Surgical Care Clinic','BJH20009','BJH00057'),
			('BJH OB/GYN Clinic','BJH20009','BJH00058'),
			('BJH Medicine Clinic','BJH20009','BJH00059'),
			('Panera','BJH20004','BJH00060'),
			('BJC Community Health','BJC20001','BJC00200'),
			('BJC Executive Admin','BJC20001','BJC00201'),
			('BJC Government Relations','BJC20001','BJC00202'),
			('BJC Stratic Planning / Real Estate','BJC20001','BJC00203'),
			('BJC Managed Care','BJC20001','BJC00204'),
			('BJC Communications & Marketing','BJC20001','BJC00205'),
			('BJC Legal & Risk','BJC20001','BJC00206')
		   --('Deans Available Space','WUSM0002                                                        ','WUSM0002',1,1),
		   --('Lactation Room','WUSM0003                                                        ','WUSM0003',1,1),
		   --('University of Health Sciences and Pharma','UHSP0001','UHSP0001',1,1),
		   --('Central Institute for the Deaf Space','CID00001                                                        ','CID00001',1,1),
		   --('BJH Radiology Nuclear Med','BJH00050','BJH00050                                                        ',1,1),
		   --('St. Louis Childrens Hospital','SLCH0001                                                        ','SLCH0001',1,1),
		   --('SLCH Radiology-MIR Clin','SLCH0002                                                        ','SLCH0002',1,1),
		   --('SLCH Radiology Nuclear Med','SLCH0003                                                        ','SLCH0003',1,1),
		   --('BJH Sickle Cell','BJH00051','BJH00051',1,1)

		   
--This should be irrelevant and not needed, leaving in just incase
--INSERT INTO afm.wu_cch_hierarchy --IF YOU DON'T WANT THE NEW DEPARTMENTS TO SHOW ON THE SURVEY REPORT YOU HAVE TO ADD THEM TO THE WU_CCH TABLE YOU HAVE TO RUN THE QUERY IN ADD TO WU_CCH

--	VALUES
--		--CCHRID,CCHR,dv_id,dv_name,bu_id,bu_name,md_id,md_name,	MedSw,MedType,Schoold_id,School,UFC
--		('WUSM0001','???','WUSM0001','Space Plan Reserve','WUSM20001','Space Plan Reserve', 'WUSM0001', 'Space Plan Reserve', 'Y', '???', 'WUSM0001', '???', '???'),
--		('WUSM0002','???','WUSM0002','Deans Available','WUSM20002','Deans Available', 'WUSM0002', 'Deans Available', 'Y', '???', 'WUSM0002', '???', '???'),
--		('WUSM0003','???','WUSM0003','Lactation Room','WUSM20003','Lactation Room', 'WUSM0003', 'Lactation Room', 'Y', '???', 'WUSM0003', '???', '???'),
--		('UHSP0001','???','UHSP0001','University of Health Sciences and Pharma','UHSP20001','University of Health Sciences and Pharma', 'UHSP1000', 'University of Health Sciences and Pharma', 'Y', '???', 'UHSP1000', '???', '???'),
--		('CID00001','???','CID00001','Central Institute for the Deaf','CID20001','Central Institute for the Deaf', 'CID10000', 'Central Institute for the Deaf', 'Y', '???', 'CID10000', '???', '???'),
--		('BJH00050','???','BJH00050','Barnes-Jewish Hospital','BJH20003','BJH Diagnostic & Treatment', 'BJH10000', 'Barnes-Jewish Hospital', 'Y', '???', 'BJH10000', '???', '???'),
--		('SLCH0001','???','SLCH0001','St. Louis Childrens Hospital','SLCH20001','St. Louis Childrens Hospital', 'SLCH1000', 'St. Louis Childrens Hospital', 'Y', '???', 'SLCH1000', '???', '???'),
--		('SLCH0002','???','SLCH0002','St. Louis Childrens Hospital','SLCH20002','SLCH Radiology-MIR Clin', 'SLCH1000', 'St. Louis Childrens Hospital', 'Y', '???', 'SLCH1000', '???', '???'),
--		('SLCH0003','???','SLCH0003','St. Louis Childrens Hospital','SLCH20003','SLCH Radiology Nuclear Med', 'SLCH1000', 'St. Louis Childrens Hospital', 'Y', '???', 'SLCH1000', '???', '???')

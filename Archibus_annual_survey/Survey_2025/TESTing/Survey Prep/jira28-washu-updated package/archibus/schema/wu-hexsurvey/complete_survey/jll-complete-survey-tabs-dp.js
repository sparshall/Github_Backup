/*@JLL - W4HSP2-22 - added buttons, Set Available, Mark Completed? Submit, Accepted to allow user to update status in bulk
					Button           - status                                    -> status to be moved to
					Set Available    - incomplete , completed, ready for review  -> Availiable
					Mark completed   - ready for review                          -> Complete
					Submit           - completed                                 -> ready for review
					Accept           - complete, ready for review                -> Accepted
					- only show these buttons if the user role is SURVEY GATEKEEPER and it is base year
		W4HSP2-57 - survey_rm_grid_onCompleteSelected - added canUserCompleteSurveyRmStatus flag and getSplitAccess() to so that
									the survey_pct.status set to completed only if the record can be accessed by the user
									the survey_rm.status set to completed only if all the record are set to completed status
									

*/
var srvTabsDpCtrl = View.createController('srvTabsDpCtrl', {
	selRowInd: -1,
	projId: null,
	surveyType: null,
	isBaseYear: null,
	userRole: null,
	locArray:[],
	
	afterViewLoad: function(){
		this.userRole = View.user.role;
	},
	afterInitialDataFetch: function() {
		
		if (this.rmsurvey_grid.rows.length > 0) {
			this.projId = this.rmsurvey_grid.rows[0]["survey_pct.survey_proj_id"];
			//this.surveyType = this.rmsurvey_grid.rows[0]["survey_pct.survey_type"];
			
			var restriction = new Ab.view.Restriction();
			restriction.addClause("survey_proj.survey_proj_id", this.projId, '=');
			var surveyProjRec = View.dataSources.get("surveyProjDs").getRecords(restriction);
			this.surveyType = surveyProjRec[0].values['survey_proj.survey_type'];

		} else{
			View.showMessage(getMessage("noDp"));
		}
		
		if (this.surveyType == 0) {
			this.isBaseYear = false;
		} else {
			this.isBaseYear = true;
		}
		
		this.survey_rm_grid.showColumn("survey_rm.my_split_status", this.isBaseYear);
		
		this.hideShowButtonsInRmsurvey_grid();
	},
	
	rmsurvey_grid_afterRefresh: function() {
		//this.survey_rm_grid.refresh();
	},
	
	survey_rm_grid_onService_room_image: function(row) {
		openServRmDialog(row);
	},
	
	survey_rm_grid_onBenefit_room_image: function(row) {
		var blId = row.record['survey_rm.bl_id'];
		var flId = row.record['survey_rm.fl_id'];
		var rmId = row.record['survey_rm.rm_id'];
		
		var restriction = (" benefit_bl = '" + blId + "' and benefit_fl = '"+ flId+"' and benefit_rm = '"+ rmId+"'");
		
		View.openDialog('jll-survey-srv-bnft-view.axvw', restriction, false, {
			width: 1200,
			height: 1200,
			closeButton: true,
			maximize: false
		});
		
		
	},

	survey_rm_grid_afterRefresh: function() {
		var imageIndex = null;
		var imageBftIndex = null;
		var ctrl = this;
		this.survey_rm_grid.gridRows.each(function (row) {
			var innerHTML = row.dom.innerHTML;
			var service_rm_eligible = row.record['survey_rm.service_rm_eligible'];
			var benefit_room = row.record['survey_rm.benefit_room'];
			var benefit_room = row.record['survey_rm.benefit_room'];
			//var recharge_center = row.record['survey_rm.recharge_center'];
			var recharge_center = row.record['survey_rm.rechargeCenterList']; //W4HSP2-44 - use rechargeCenterList because the rule is that as long as one split has recharge_center, it shouldn't show service room icon
			var is_benefit_rm = row.record['survey_rm.is_benefit_rm'];
			
			if(imageIndex == null){
				for(var i = 0 ; i <row.dom.children.length ; i++){
					if(row.dom.children[i].innerHTML.includes("Service Room")){
						imageIndex = i;
						continue;
					}
				}				
			}
			
			if (service_rm_eligible == 1 && (benefit_room == null || benefit_room == 0) && recharge_center == "" && is_benefit_rm == 0) { //has no recharge account assigned also logic needs to be added
				row.dom.children[imageIndex].children[0].src = row.dom.children[imageIndex].children[0].src.replace("blank.png","service.png");
				document.getElementById("survey_rm_grid_row"+row.record.index+"_service_room_image").style.opacity = "0.25";
			} else if (service_rm_eligible == 1 && benefit_room == 1 && is_benefit_rm == 0) {
				row.dom.children[imageIndex].children[0].src = row.dom.children[imageIndex].children[0].src.replace("blank.png","service.png");
				//Should not be able to edit
			}
			
			if(imageBftIndex == null){
				for(var i = 0 ; i <row.dom.children.length ; i++){
					if(row.dom.children[i].innerHTML.includes("Benefiting Room")){
						imageBftIndex = i;
						continue;
					}
				}				
			}
			
			if(is_benefit_rm == 1){
				row.dom.children[imageBftIndex].children[0].src = row.dom.children[imageBftIndex].children[0].src.replace("blank.png","service.png");
			}

		}); 
		
		//Check to see if survey project is non base year vs base year
		//var survey_proj_id = this.rmsurvey_grid.rows[0]["survey_pct.survey_proj_id"];
/* 		var restriction = new Ab.view.Restriction();
		restriction.addClause("survey_proj.survey_proj_id", this.projId, '=');
		var surveyProjRec = View.dataSources.get("surveyProjDs").getRecords(restriction);
		var surveyProjType = surveyProjRec[0].values['survey_proj.survey_type']; */
		//var byear = this.rmsurvey_grid.rows[0]["survey_pct.isBaseYear"];
		//this.isBaseYear =  byear === "1" ? true : false;
		
		if (!this.isBaseYear) {
			this.survey_rm_grid.actions.get('completeSelected').show(false);
			this.survey_rm_grid.actions.get('submit').show(false);
			
		}else{
			if(this.userRole == 'SURVEY CENTRAL ADMIN' || this.userRole == 'SURVEY GATEKEEPER'){
				this.survey_rm_grid.actions.get('accept').show(true);
			}
		}
	},
	
	showRmForDpButton: function(){
		if(this.rmsurvey_grid.getSelectedRecords().length == 0 ){
			View.showMessage(getMessage("noDpSelected"));
			return;
		}
		this.showRmForDp();
	},

	showRmForDp: function() {
		if (this.rmsurvey_grid.rows.length > 0) {

			this.survey_rm_grid.addParameter("departmentRestriction", this.getSelectedInDp());
			this.survey_rm_grid.addParameter("replaceAmpersand", "replace(dpNames, '&amp;', '&') dpNames");
		    let roleName = View.user.role;
			if(roleName === 'WU SPACE MANAGER' || roleName === 'WUSTL ARCHIBUS ADMINISTRATOR'|| roleName === 'ACTIVITY LICENSEE'|| roleName === 'SURVEY GATEKEEPER'){
				this.survey_rm_grid.addParameter("activeBlClasue", "survey_rm.bl_id in (select bl_id from bl where status in ('Future','Active'))"); //fix ampersand error
			}else{
				this.survey_rm_grid.addParameter("activeBlClasue", "survey_rm.bl_id in (select bl_id from bl where status = 'Active')"); 
			} 
			this.survey_rm_grid.refresh();
		} else{
			View.showMessage(getMessage("noDp"));
		}
	},

	getSelectedInDp: function() {
		var inS = "dp_id IN (''"
		var recs = this.rmsurvey_grid.getSelectedRecords();

		if (recs.length > 0) {
			for (var i = 0; i < recs.length; i++) {
				inS += ",'" + recs[i].getValue("survey_pct.dp_id") + "'";
			}
			inS += ")"
		} else {
			inS = "dp_id = '" + this.rmsurvey_grid.rows[this.rmsurvey_grid.selectedRowIndex]["survey_pct.dp_id"] + "'";
		}
		return inS;

	},

	gotoDetailsTab: function() {
		this.selRowInd = this.survey_rm_grid.selectedRowIndex;
		var row = this.survey_rm_grid.rows[this.selRowInd];
		var restriction = this.getRmRestrictionForIndex();
		var tabs = View.getView('parent').panels.get("tabs");
		tabs.selectTab('srvTabsDet', restriction);
	},

	getRmRestrictionForIndex: function() {
		var row = this.survey_rm_grid.rows[this.selRowInd];
		var r = new Ab.view.Restriction();
		r.addClause("survey_rm.survey_proj_id", row['survey_rm.survey_proj_id'], "=");
		r.addClause("survey_rm.bl_id", row['survey_rm.bl_id'], "=");
		r.addClause("survey_rm.fl_id", row['survey_rm.fl_id'], "=");
		r.addClause("survey_rm.rm_id", row['survey_rm.rm_id'], "=");
		return r;
	},

	survey_rm_grid_onBulkFunction: function() {
		var recs = this.survey_rm_grid.getPrimaryKeysForSelectedRows();
		if (recs.length < 1) {
			View.showMessage(getMessage("oneOcc"));
			return;
		}

		//check if any selected records have future date start
		var blId = "";
		var flId = "";
		var rmId = "";
		var rmpctRecords = "";
		var hasFutureDates = false;
		var notAllowedStatus = false;
		var notAllowedSubmittedStatus = false;
		var not100Status = false;
		var listOfRooms = "";
		var listofRoomsByStatus = ""; 
		var listOfRooms100 = ""
		var listofRoomsBySubmittedStatus = ""; 
		var status = "";
		for (var i = 0; i < recs.length; i++) {
			blId = recs[i]["survey_rm.bl_id"];
			flId = recs[i]["survey_rm.fl_id"];
			rmId = recs[i]["survey_rm.rm_id"];
			rmpctRecords = this.rmpctDs.getRecords("rmpct.bl_id = '" + blId + "' and rmpct.fl_id = '" + flId + "' and rmpct.rm_id = '" + rmId + "' and date_end is null and Convert(date,date_start) > CONVERT(date,getdate()) ");
			if (rmpctRecords.length > 0){
				hasFutureDates = true;
				listOfRooms += "[" + blId + " - " + rmId + "] ";
			}
			
			status = this.surveyRmDs.getRecord("survey_rm.bl_id = '" + blId + "' and survey_rm.fl_id = '" + flId + "' and survey_rm.rm_id = '" + rmId + "' and survey_proj_id ='" + recs[i]["survey_rm.survey_proj_id"] + "'").getValue("survey_rm.status");
			
			if((status == 'Ready for Review' || status == 'Accepted') && this.isBaseYear){
				notAllowedStatus = true;
				listofRoomsByStatus += "[" + blId + " - " + rmId + "] ";
			}
			
			if(status == 'Submitted - Pending Approval'){
				notAllowedSubmittedStatus = true;
				listofRoomsBySubmittedStatus += "[" + blId + " - " + rmId + "] ";
			}
			
			if (!is100Rec(recs[i], this.projId)) {
				not100Status = true;
				listOfRooms100 += "[" + blId + " - " + rmId + "] ";
			}
		}
		if(hasFutureDates){
			View.showMessage("The following Rooms have future dated transactions and cannot be Bulk Functionalized.  Please remove them from selection and try again please. " + listOfRooms);
			return;
		}
		
		if(notAllowedStatus){
			View.showMessage("The following Rooms have status Ready for Review or Accepted and cannot be Bulk Functionalized.  Please remove them from selection and try again please. " + listofRoomsByStatus);
			return;
		}
		
		if(notAllowedSubmittedStatus){
			View.showMessage("The following Rooms have status Submitted - Pending Approval and cannot be Bulk Functionalized.  Please remove them from selection and try again please. " + listofRoomsBySubmittedStatus);
			return;
		}
		
		if(not100Status){
			//View.showMessage("The following Rooms do not have sum of space = 100%.  Please remove them from selection and try again please. " + listOfRooms100);
			View.showMessage("The following Rooms do not have sum of space = 100%.  Please note that these rooms will only be updating the Responible party and date effective. " + listOfRooms100);
			//return;
		}
		

		View.confirm(getMessage("isOcc"), function(button) {
			if (button == 'yes') {
				View.openDialog('jll-survey-fnctnlz.axvw', null, true, {
					width: 800,
					height: 400,
					closeButton: true,
					maximize: false,
					rmRecs: recs,
					isBaseYear: srvTabsDpCtrl.isBaseYear
				});
			}
		});

	},

	haveMoreSplits: function(recs){
		for (var i = 0; i < recs.length; i++) {
			if (parseInt(recs[i]["survey_rm.countSplits"]) > 1)
				return true;
			
			}
			return false; 
	},

	survey_rm_grid_onCompleteSelected: function() {
		var recs = this.survey_rm_grid.getSelectedRecords();
		if (recs.length < 1) {
			View.showMessage(getMessage("oneOcc"));
			return;
		}
		var rmsIncomplete = [];
		var rmFCIncomplete = "";
		var canUserCompleteSurveyRmStatus = true;	 //W4HSP2-57
		var rec = null;

		for (var i = 0; i < recs.length; i++) {
			rec = recs[i];
			//if (!isRmCompletable([rec], this.projId) || !is100([rec], this.projId)) {
			if (!is100singleRec(rec, this.projId)) {

				rmsIncomplete.push(rec.getValue("survey_rm.bl_id") + "-" + rec.getValue("survey_rm.fl_id") + "-" + rec.getValue("survey_rm.rm_id"));
				continue;
			}
			
			var blId = rec.getValue("survey_rm.bl_id");
			var flId = rec.getValue("survey_rm.fl_id");
			var rmId = rec.getValue("survey_rm.rm_id");
			
			var surveyPctRecords = this.surveyPctDs.getRecords("survey_pct.bl_id = '" + blId + "' and survey_pct.fl_id = '" + flId + "' and survey_pct.rm_id ='" + rmId + "' and survey_pct.survey_proj_id ='" + this.projId + "'");
			var surveyPctRec = null;
			
			var service_rm_eligible = rec.values['survey_rm.service_rm_eligible'];
			var benefit_room = rec.values['survey_rm.benefit_room'];
			
			var restriction = new Ab.view.Restriction();
			restriction.addClause("survey_pct.bl_id", blId, '=');
			restriction.addClause("survey_pct.fl_id", flId, '=');
			restriction.addClause("survey_pct.rm_id", rmId, '=');
			restriction.addClause("survey_pct.survey_proj_id", this.projId, '=');

			//validating sum of pct space of Function Code on every split records of the room, also removing the Service Room flag to include Service Rooms for validation
			if(this.isBaseYear){
				var sum_recs = this.sumFC100Ds.getRecords(restriction);
			
				var total_space = 0;
				var num_fc = 0;
				var saved_status = 0;
				var dv_id = null;
				var dp_id = null;
				var readyForComplete = true;
				
				for(var a = 0 ; a < sum_recs.length; a++){
					total_space = sum_recs[a].getValue("survey_pct.total_space");
					total_space = parseFloat(total_space).toFixed(5); //W4HSP2-65 - to resolve a problem with parseFloat when adding values with decimal digits
					total_space = parseFloat(total_space);
					num_fc = sum_recs[a].getValue("survey_pct.num_fc");
					saved_status = sum_recs[a].getValue("survey_pct.saved_status");
					dv_id = sum_recs[a].getValue("survey_pct.dv_id");
					dp_id = sum_recs[a].getValue("survey_pct.dp_id");
					if(getSplitAccess(dv_id,dp_id)){ //W4HSP2-57 - only check the function call for the ones that are belong to the user
						if(num_fc != saved_status || num_fc == 0){
							readyForComplete = false;
							break;
						}
						else if (total_space != 100){
							readyForComplete = false;
							break;
						}
					}
				}
				
				if(!readyForComplete){
					rmFCIncomplete += "[" + blId + " - " + rmId + "] ";
					continue;
				}
			}
			
			for(var j = 0 ; j < surveyPctRecords.length; j++){
				surveyPctRec = surveyPctRecords[j];
				var dv_id = surveyPctRec.getValue("survey_pct.dv_id");
				var dp_id = surveyPctRec.getValue("survey_pct.dp_id");
				var status = surveyPctRec.getValue("survey_pct.status");
				if(getSplitAccess(dv_id,dp_id)){ //W4HSP2-57 - only set the split to complete if the split is belong to the user
					surveyPctRec.setValue("survey_pct.status", 'Completed');
					surveyPctRec.setValue("survey_pct.surveyed_by", View.user.employee.id);
					surveyPctRec.setValue("survey_pct.date_surveyed", new Date());
					surveyPctRec.isNew = false;
					this.surveyPctDs.saveRecord(surveyPctRec);
				}
				else{
					//W4HSP2-57 - if the record that is not belong to the user and it is not in completed status, do not let user to update the survey_rm.status
					if(status != 'Completed'){ 
						canUserCompleteSurveyRmStatus =  false;
					}
				}
			}

			
			if(canUserCompleteSurveyRmStatus){ //W4HSP2-57 - only set the room to complete if all split record can be accessed by the user or all survey_pct.status are equal to Completed
				rec.setValue("survey_rm.status", 'Completed');
				rec.setValue("survey_rm.surveyed_by", View.user.employee.id);
				rec.setValue("survey_rm.completed_by", View.user.employee.id);
				rec.setValue("survey_rm.date_surveyed", new Date());
				rec.isNew = false;
				this.surveyRmDs.saveRecord(rec);
			}
		}
		if (rmFCIncomplete!=""){
			View.showMessage("The following rooms have not been completed as they have split records that do not have Function Codes totaling at 100% :" + rmFCIncomplete);
		}
		else if (rmsIncomplete.length > 0) {
			View.showMessage(getMessage("notComp") + rmsIncomplete.toString());
		} else {
			View.showMessage(getMessage("completeSuccess"));
		}
		this.survey_rm_grid.refresh();
	},

	survey_rm_grid_onSubmit: function() {
		var recs = this.survey_rm_grid.getSelectedRecords();
		if (recs.length < 1) {
			View.showMessage(getMessage("selOne"));
			return;
		}
		
		var rmsIncomplete = [];
		var rec = null;

		for (var i = 0; i < recs.length; i++) {
			rec = recs[i];
			if (rec.getValue("survey_rm.status") != 'Completed') {

				rmsIncomplete.push(rec.getValue("survey_rm.bl_id") + "-" + rec.getValue("survey_rm.fl_id") + "-" + rec.getValue("survey_rm.rm_id"));
				continue;
			}

			
			var blId = rec.getValue("survey_rm.bl_id");
			var flId = rec.getValue("survey_rm.fl_id");
			var rmId = rec.getValue("survey_rm.rm_id");
			
			var surveyPctRecords = this.surveyPctDs.getRecords("survey_pct.bl_id = '" + blId + "' and survey_pct.fl_id = '" + flId + "' and survey_pct.rm_id ='" + rmId + "' and survey_pct.survey_proj_id ='" + this.projId + "'");
			var surveyPctRec = null;
			for(var j = 0 ; j < surveyPctRecords.length; j++){
				surveyPctRec = surveyPctRecords[j];
				surveyPctRec.setValue("survey_pct.status", 'Ready for Review');
				surveyPctRec.isNew = false;
				this.surveyPctDs.saveRecord(surveyPctRec);
			}
			rec.setValue("survey_rm.status", 'Ready for Review');
			rec.isNew = false;
			this.surveyRmDs.saveRecord(rec);
		}
		if (rmsIncomplete.length > 0) {
			View.showMessage(getMessage("notReady") + rmsIncomplete.toString());
		} else {
			//View.showMessage(getMessage("completeSuccess"));
		}
		this.survey_rm_grid.refresh();
		
		return;
	},
	
	survey_rm_grid_onAccept: function() {
		var recs = this.survey_rm_grid.getSelectedRecords();
		if (recs.length < 1) {
			View.showMessage(getMessage("selOne"));
			return;
		}
		
		var rmsReadyForReview = [];
		var rec = null;
		
		for (var i = 0; i < recs.length; i++) {
			rec = recs[i];
			if (rec.getValue("survey_rm.status") != 'Ready for Review') {

				rmsReadyForReview.push(rec.getValue("survey_rm.bl_id") + "-" + rec.getValue("survey_rm.fl_id") + "-" + rec.getValue("survey_rm.rm_id"));
				continue;
			}
			var blId = rec.getValue("survey_rm.bl_id");
			var flId = rec.getValue("survey_rm.fl_id");
			var rmId = rec.getValue("survey_rm.rm_id");
			
			var surveyPctRecords = this.surveyPctDs.getRecords("survey_pct.bl_id = '" + blId + "' and survey_pct.fl_id = '" + flId + "' and survey_pct.rm_id ='" + rmId + "' and survey_pct.survey_proj_id ='" + this.projId + "'");
			var surveyPctRec = null;
			var pctId = null;
			var surveyPctId = null;
			for(var j = 0 ; j < surveyPctRecords.length; j++){
				surveyPctRec = surveyPctRecords[j];
				pctId = surveyPctRec.getValue("survey_pct.pct_id");
				if(pctId != ""){
					surveyPctId = surveyPctRec.getValue("survey_pct.survey_pct_id");
					try{
						var result = Workflow.callMethod('AbSpaceRoomInventoryBAR-jllSurveyHandler-acceptSurvey',surveyPctId, null, pctId);
						if (result.code = "executed") {
							surveyPctRec.setValue("survey_pct.status", 'Accepted');
							surveyPctRec.isNew = false;
							this.surveyPctDs.saveRecord(surveyPctRec);
						}
						
					}catch (e) {
						Workflow.handleError(e);

					}		
				}else{
					surveyPctRec.setValue("survey_pct.status", 'Accepted');
					surveyPctRec.isNew = false;
					this.surveyPctDs.saveRecord(surveyPctRec);
				}
			}
			var surveyRmRecord = this.surveyRmDs.getRecord("survey_rm.bl_id = '" + blId + "' and survey_rm.fl_id = '" + flId + "' and survey_rm.rm_id ='" + rmId + "' and survey_rm.survey_proj_id ='" + this.projId + "'");
			surveyRmRecord.setValue("survey_rm.status", "Accepted");
			this.surveyRmDs.saveRecord(surveyRmRecord);
			
		}
		if (rmsReadyForReview.length > 0) {
			View.showMessage(getMessage("notReadyForReview") + rmsReadyForReview.toString());
		}
		this.survey_rm_grid.refresh();
	},

	checkRms: function(rmRecs) {
		var r = getRmRestrictionForRecs(rmRecs);

		var parameters = {
			tableName: 'survey_emloc',
			fieldNames: toJSON(['survey_emloc.em_id']),
			restriction: r
		};
		try {
			var result = Workflow.call('AbCommonResources-getDataRecords', parameters);
			if (result.dataSet.records.length > 0) {
				return true;
			}
		} catch (e) {
			Workflow.handleError(e);

		}

		return false;
	},
	
	
	//W4HSP2-22
	hideShowButtonsInRmsurvey_grid: function(){
		var show = false;
		if(View.user.role == 'SURVEY GATEKEEPER'){
			if(this.isBaseYear){
				show = true;
			}
		}
		this.rmsurvey_grid.actions.get('setAvailable').show(show);
		this.rmsurvey_grid.actions.get('markCompleted').show(show);
		this.rmsurvey_grid.actions.get('submit').show(show);
		this.rmsurvey_grid.actions.get('accept').show(show);
	},
	//W4HSP2-22
	bulkUpdateSurveyRmStatus: function(actionButton){
		if(this.rmsurvey_grid.getSelectedRecords().length == 0 ){
			View.showMessage(getMessage("pleaseSelectDp"));
			return;
		}
		var message = this.getBulUpdateStatusMessage(actionButton);
		var workflowName = srvTabsDpCtrl.getBulkUpdateStatusWorkflowName(actionButton);
		
		View.confirm(message, function(button) {
			if (button == 'yes') {
				try {
					var recs = srvTabsDpCtrl.rmsurvey_grid.getSelectedRecords();
					
					var result = Workflow.callMethod('AbSpaceRoomInventoryBAR-jllSurveyHandler-'+workflowName, recs);
					if (result.code = "executed") {
						try{
							srvTabsDpCtrl.showRmForDp();
						}
						catch(ex){
						}
						srvTabsDpCtrl.rmsurvey_grid.refresh();
					}
				} catch (e) {
					Workflow.handleError(e);
				}
			}
		});
		
	},
	//W4HSP2-22
	getBulkUpdateStatusWorkflowName: function(button){
		switch(button){
			case 'setAvailable':
				return "updateSurveyRmStatusToAvailable";
				break;
			case 'markCompleted':
				return "updateSurveyRmStatusToCompleted";
				break;
			case 'submit':
				return "updateSurveyRmStatusToReadyForReview";
				break;
			case 'accept':
				return "updateSurveyRmStatusToAccepted";
				break;
		}
	},
	//W4HSP2-22
	getBulUpdateStatusMessage: function(button){
		switch(button){
			case 'setAvailable':
				return "This action will move all records from Accepted, Ready to Review and Completed, to Available.";
				break;
			case 'markCompleted':
				return "This action will move all records from Ready to Review or Accepted, to Complete.";
				break;
			case 'submit':
				return "This action will move all records from the status of Completed, to Ready to Review.";
				break;
			case 'accept':
				return "This action will move all records from the status of Completed or Ready to Review, to Accepted. ";
				break;
		}
	}
});

function is100Rec(rec, proj) {
	var r = " (bl_id = '" + rec["survey_rm.bl_id"]+ "' AND fl_id = '" + rec["survey_rm.fl_id"] + "' and rm_id = '" + rec["survey_rm.rm_id"] + "') ";
	r += " AND survey_proj_id = '" + proj + "'";
	var ds = View.dataSources.get("sum100Ds");
	ds.addParameter("rest", r);
	var rec = ds.getRecord();
	var sumPct = rec.getValue("survey_pct.survey_pct_id");
	sumPct = valueExistsNotEmpty(sumPct) ? parseFloat(sumPct) : 0;
	if (sumPct === 100) {
		return true;
	}

	return false;
}


function getSplitAccess(dv_id, dp_id) {	

	var parameters = {
		tableName: 'em_dp',
		fieldNames: toJSON(['em_dp.em_id']),
		restriction: toJSON("em_dp.em_id = '"+View.user.employee.id+"' AND em_dp.dv_id = '"+dv_id+"' AND em_dp.dp_id = '"+dp_id+"'")
	};
	
	try {
		var result = Workflow.call('AbCommonResources-getDataRecords', parameters);
		if (result.dataSet.records.length < 1) {
			return false;
		} else {
			return true;
		}
	} catch (e) {
		Workflow.handleError(e);

	}
}
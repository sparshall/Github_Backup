/**
 * @author keven.xi
 */
var defineLocRMController = View.createController('defineLocationRM', {

    //Current Selected Node 
    curTreeNode: null,
    
    //The tree panel 
    treeview: null,
    
    //Operation Type // "INSERT", "UPDATE", "DELETE"
    operType: "",
    
    //Operaton Data Type //'SITE','BUILDING','FLOOR','ROOM'
    operDataType: "",
    
    //siteCode changed
    siteCodeChanged: false,
    
    //kb#3047415: the Ab.arcgis.Geocoder control
	geocodeControl: null,

	ctryId: "",
	stateId: "",
	regnId: "",
	cityId: "",
	selectedRmCat: "",
	
	// Building Id
	blId: "",
	
	isLabelAlreadySet: false,
	
	isPopUpView: false,
    
    //----------------event handle--------------------
    afterViewLoad: function(){
        this.site_tree.addParameter('sitetIdSql', "");
        this.site_tree.addParameter('blId', "IS NOT NULL");
        this.site_tree.addParameter('flId', "IS NOT NULL");
        this.site_tree.createRestrictionForLevel = createRestrictionForLevel;

        //kb#3047415: create geocoder control
  		//kb#3049869: do not create geocoder until it is needed
        //this.geocodeControl = new Ab.arcgis.Geocoder();
  		//this.geocodeControl.callbackMethod = refreshBlDetailPanel;
		
		formatOwnershipPanel();
		document.getElementById('bl_detail_bl.ownership').style.backgroundColor = '#FFFF99';
		// document.getElementById('bl_detail_bl.space_office').style.backgroundColor = '#FFFF99';
		document.getElementById('bl_detail_bl.status').style.backgroundColor = '#FFFF99';
		
		checkAndHandleUserGrps();
		
		// Add blank option to bl.status
        var option = document.createElement('option');
        option.text = '';
		option.value = '';
        document.getElementById('bl_detail_bl.status').add(option, 0);
		
		// Hide one of the checkBoxes so they only see 1
		var e = document.getElementsByName("rm_detail_rm.not_billable_sw");
		
		
		if(e != null && e[0].value == "0")
		{
			e[0].parentNode.style.display = "none"; // hide no 
			e[1].nextSibling.style.display = "none";  // hide yes text
			e[1].style.marginTop = "4px"; // align checkBox
		}
		else
		{
			e[1].parentNode.style.display = "none"; // hide no
			e[0].nextSibling.style.display = "none"; // hide yes text
			e[0].style.marginTop = "4px"; // align checkbox
		}
		
    },
    
    afterInitialDataFetch: function(){
        var titleObj = Ext.get('addNew');
        titleObj.on('click', this.showMenu, this, null);
        
        this.treeview = View.panels.get('site_tree');
        
        //show specified room when current view is opened as pup up to edit a room
        var parentView = View.getOpenerView();
        if(parentView && parentView.editRoomRestriction!=null){
        	this.isPopUpView = true;
        	this.showSpecifiedRoom(parentView.editRoomRestriction);
        }
        
    },
    
    showSpecifiedRoom: function(restriction){
        var console = this.sbfFilterPanel;
        for(var i=0; i< restriction.clauses.length;i++){
    		console.setFieldValue(restriction.clauses[i].name,restriction.clauses[i].value);
    		
    	}
        this.sbfFilterPanel_onShow();
        this.expandTreeToFirstNode();
        
        //hide the filter console and tree panel
		var layoutManager = View.getLayoutManager('mainLayout');
		if (!layoutManager.isRegionCollapsed('north')) {
			layoutManager.collapseRegion('north');
		}
		var layoutManager = View.getLayoutManager('centerLayout');
		if (!layoutManager.isRegionCollapsed('west')) {
			layoutManager.collapseRegion('west');
		}
    },
    
    expandTreeToFirstNode: function(){
    	var root=this.treeview.treeView.getRoot();
    	var siteNode = root.children[0]
    	this.treeview.refreshNode(siteNode);
    	siteNode.expand();
    	var blNode = siteNode.children[0];
    	this.treeview.refreshNode(blNode);
    	blNode.expand();
    	var flNode = blNode.children[0];
    	this.treeview.refreshNode(flNode);
    	flNode.expand();
    	var roomNode = flNode.children[0];
    	roomNode.onLabelClick(roomNode);
    	$(roomNode.labelElId).command.handle();
    },
    
    showMenu: function(e, item){
        var menuItems = [];
        var menutitle_newSite = getMessage("site");
        var menutitle_newBuilding = getMessage("building");
        var menutitle_newFloor = getMessage("floor");
        var menutitle_newRoom = getMessage("room");
        
        menuItems.push({
            text: menutitle_newSite,
            handler: this.onAddNewButtonPush.createDelegate(this, ['SITE'])
        });
        menuItems.push({
            text: menutitle_newBuilding,
            handler: this.onAddNewButtonPush.createDelegate(this, ['BUILDING'])
        });
        menuItems.push({
            text: menutitle_newFloor,
            handler: this.onAddNewButtonPush.createDelegate(this, ['FLOOR'])
        });
        
        menuItems.push({
            text: menutitle_newRoom,
            handler: this.onAddNewButtonPush.createDelegate(this, ['ROOM'])
        });
        
        var menu = new Ext.menu.Menu({
            items: menuItems
        });
        menu.showAt(e.getXY());
        
    },
    
    onAddNewButtonPush: function(menuItemId){
		var blRecord;
		var blName;
        var siteId = "";
        var buildingId = "";
        var floorId = "";
        var nodeLevelIndex = -1;
        if (this.curTreeNode) {
            nodeLevelIndex = this.curTreeNode.level.levelIndex;
            switch (nodeLevelIndex) {
                case 0:
                    siteId = this.curTreeNode.data["site.site_id"];
                    break;
                case 1:
                    siteId = this.curTreeNode.data["bl.site_id"];
                    buildingId = this.curTreeNode.data["bl.bl_id"];
                    break;
                case 2:
                    siteId = this.curTreeNode.data["bl.site_id"];
                    buildingId = this.curTreeNode.data["fl.bl_id"];
                    floorId = this.curTreeNode.data["fl.fl_id"];
                    break;
                case 3:
                    siteId = this.curTreeNode.data["bl.site_id"];
                    buildingId = this.curTreeNode.data["rm.bl_id"];
                    floorId = this.curTreeNode.data["rm.fl_id"];
                    break;
            }
        }
		// 02/17/2010 IOAN DRAGHICI KB 3024508 - pass region id from site to building
		// 04/09/2010 Cristina MOLDOVAN KB 3024508/3024954 - pass ctry, state, city ids from site to building
		this.regnId = "";
		this.ctryId = "";
		this.stateId = "";
		this.cityId = "";
		if(valueExistsNotEmpty(siteId)){
			var ds = View.dataSources.get('ds_ab-sp-def-loc-rm_form_site');
			var rec = ds.getRecord(new Ab.view.Restriction({'site.site_id':siteId}));
			this.regnId = rec.getValue('site.regn_id');
			this.ctryId = rec.getValue('site.ctry_id');
			this.stateId = rec.getValue('site.state_id');
			this.cityId = rec.getValue('site.city_id');
		}        
		
        var restriction = new Ab.view.Restriction();
        switch (menuItemId) {
            case "SITE":
                this.sbfDetailTabs.selectTab("siteTab", null, true, false, false);
                break;
            case "BUILDING":
				this.regnId = "Midwest";
				this.ctryId = "USA";
                restriction.addClause("bl.site_id", siteId, '=');
				restriction.addClause("bl.ctry_id", this.ctryId, '=');
				restriction.addClause("bl.state_id", this.stateId, '=');
				restriction.addClause("bl.regn_id", this.regnId, '=');
				restriction.addClause("bl.city_id", this.cityId, '=');
				restriction.addClause("bl.status", "", '=');
                this.sbfDetailTabs.selectTab("blTab", restriction, true, false, false);
				//this.bl_detail.enableField('bl.net_sq_ft', true);
				setButtonLabels(new Array('geocode','locate'), new Array('geocode','locate'));
                break;
            case "FLOOR":
                if (nodeLevelIndex == 0 || nodeLevelIndex == -1) {
                    View.showMessage(getMessage("errorSelectBuilding"));
                    return;
                }
                restriction.addClause("fl.bl_id", buildingId, '=');
                this.sbfDetailTabs.selectTab("flTab", restriction, true, false, false);
				blName =  this["ds_ab-sp-def-loc-rm_form_bl"].getRecord("bl.bl_id = '" + buildingId + "'").values['bl.name'];
				this.fl_detail.setFieldValue('bl.name', blName);
                
                break;
            case "ROOM":
                if (nodeLevelIndex == 0 || nodeLevelIndex == 1 || nodeLevelIndex == -1) {
                    View.showMessage(getMessage("errorSelectFloor"));
                    return;
                }
				
				if(this.ownershipPanel.getFieldValue("bl.ownership") == "Joint")
					this.ownershipPanel.setFieldValue("rm.rm_ownership", ""); 
				else
					this.ownershipPanel.setFieldValue("rm.rm_ownership", "");
	
				blRecord = this["ds_ab-sp-def-loc-rm_form_bl"].getRecord("bl.bl_id = '" + buildingId + "'");
				this.ownershipPanel.setFieldValue("bl.ownership", blRecord.values["bl.ownership"]);
				this.ownershipPanel.setFieldValue("bl.owner_other", blRecord.values["bl.owner_other"]);
				
                restriction.addClause("rm.bl_id", buildingId, '=');
                restriction.addClause("rm.fl_id", floorId, '=');
                this.sbfDetailTabs.selectTab("rmTab", restriction, true, false, false);
                break;
        }
    },
    
    sbfFilterPanel_onShow: function(){
        this.refreshTreeview();
        this.site_detail.show(false);
        this.bl_detail.show(false);
        this.fl_detail.show(false);
        this.rm_detail.show(false);
    },
    
    site_detail_onDelete: function(){
        this.operDataType = "SITE";
        this.commonDelete("ds_ab-sp-def-loc-rm_form_site", "site_detail", "site.site_id");
    },
    bl_detail_onDelete: function(){
        this.operDataType = "BUILDING";
        this.commonDelete("ds_ab-sp-def-loc-rm_form_bl", "bl_detail", "bl.bl_id");
    },
    fl_detail_onDelete: function(){
        this.operDataType = "FLOOR";
        this.commonDelete("ds_ab-sp-def-loc-rm_form_fl", "fl_detail", "fl.fl_id");
    },
    rm_detail_onDelete: function(){
        this.operDataType = "ROOM";
        this.commonDelete("ds_ab-sp-def-loc-rm_form_rm", "rm_detail", "rm.rm_id");
    },
    commonDelete: function(dataSourceID, formPanelID, primaryFieldFullName){
        this.operType = "DELETE";
        var dataSource = View.dataSources.get(dataSourceID);
        var formPanel = View.panels.get(formPanelID);
        var record = formPanel.getRecord();
        var primaryFieldValue = record.getValue(primaryFieldFullName);
        if (!primaryFieldValue) {
            return;
        }
        var controller = this;
        var confirmMessage = getMessage("messageConfirmDelete").replace('{0}', primaryFieldValue);
        View.confirm(confirmMessage, function(button){
            if (button == 'yes') {
                try {
                    dataSource.deleteRecord(record);
                } 
                catch (e) {
                    var errMessage = getMessage("errorDelete").replace('{0}', primaryFieldValue);
                    View.showMessage('error', errMessage, e.message, e.data);
                    return;
                }
                controller.refreshTreePanelAfterUpdate(formPanel);
                formPanel.show(false);
				
				try{
					document.getElementById('ownershipPanel_layoutWrapper').style.display = 'none';
				}catch (e)
				{
					//Do nothing...
				}
                
            }
        })
    },
    
    site_detail_onSave: function(){
        this.operDataType = "SITE";
        this.commonSave("site_detail");
    },
    bl_detail_onSave: function(){
		
		var ctrl = defineLocRMController;
		this.operDataType = "BUILDING";
		var locationChanged = this.hasChanged(this.bl_detail, "ctryStateRegnCity");
		
		if(validateBlData())
		{			
			// Pad if it's not exactly 5 chracters
			if (this.bl_detail.getFieldValue('bl.bl_id').length != 5  && this.bl_detail.getFieldValue('bl.bl_id') != "")
			{
				this.bl_detail.setFieldValue('bl.bl_id', padBlCode(this.bl_detail.getFieldValue('bl.bl_id')));
			}
			
			if(locationChanged == true){
				var controller = this;
				View.confirm(getMessage("confirmChange"), function(button){
					if (button == 'yes') {
						controller.commonSave("bl_detail");
						ctrl.blId = ctrl.bl_detail.getFieldValue('bl.bl_id');
					}
				})
			} else {
				this.commonSave("bl_detail");
				this.blId = this.bl_detail.getFieldValue('bl.bl_id');
			}
		}
    },
    
    /**
     * Save floor record.
     */
    fl_detail_onSave: function(){
		var flId = this.fl_detail.getFieldValue('fl.fl_id');
		
		this.fl_detail.clearValidationResult();
		
		if(flId.length === 2)
		{		
			this.operDataType = "FLOOR";
			this.commonSave("fl_detail");
		}
		else
		{
			this.fl_detail.addInvalidField('fl.fl_id', "Floor Code must be exactly two characters");
			this.fl_detail.displayValidationResult();	
		}
    },
    
    /**
     * Save room record method.
     */
    rm_detail_onSave: function(){
		
    	var form = this.rm_detail;
		populateFromOwnership();
		
		if(validateRmData(this, "rm_detail", "ds_ab-sp-def-loc-rm_form_rm", 'ownershipPanel'))
		{
			
			if (!form.newRecord) {
				var restriction = new Ab.view.Restriction();
				restriction.addClause("rmpct.bl_id", form.getOldFieldValues()[('rm.bl_id')], '=');
				restriction.addClause("rmpct.fl_id", form.getOldFieldValues()[('rm.fl_id')], '=');
				restriction.addClause("rmpct.rm_id", form.getOldFieldValues()[('rm.rm_id')], '=');
				
				//b3037584,In Define Rooms view and Assign Room Attributes and Occupancy view when select Attritubtes Type is "Categories and Types" or "Divisions and Departments"
			   // IF EXISTS (SELECT 1 FROM rmpct where bl_id=<bl_id> and fl_id=<fl_id> and rm_id = <rm_id> and date_start><current date> and primary_rm=1)
			  //  THEN alert message : �There is a pending request that involves this room. If you continue, please edit that pending request. Do you wish to continue?� <Yes/No>

				if(this.isPrimaryAttributeChange()){
					var futureRmpctRecords = this.checkFutureRmpctDS.getRecords(restriction);
					
					if(futureRmpctRecords.length>0){
						
					 var message = getMessage('existFutureRmpct');
						View.confirm(message, function(button){
							
							if (button == 'yes') {
								
								defineLocRMController.saveRoomForm();
								
							}
						});
					}else{
						this.saveRoomForm();
					}
				}else{
					this.saveRoomForm();
				}
			}else{
				this.saveRoomForm();
			}
			
		}
     
         
    },
    
    /**
     * Save room form .
     */
    saveRoomForm:function(){
    	

		if(this.rm_detail.getFieldValue("rm.rm_type") == "REM")
			this.rm_detail.setFieldValue("rm.reservable", '0');
		
     	defineLocRMController.operDataType = "ROOM";
         var isSave = defineLocRMController.commonSave("rm_detail");
         
         //KB3035078 , close form after save when opened as pop up
         if(isSave && defineLocRMController.isPopUpView){
         	var openerView = View.getOpenerView();
         	View.closeThisDialog();
         	//for view ab-sp-asgn-rm-attributes.axvw, reset the drawing panel highlight and labels
         	if(openerView){
         		var drawingPanel = openerView.panels.get('abSpAsgnRmcatRmTypeToRm_drawingPanel');
         		if(drawingPanel){
         			drawingPanel.applyDS('labels');
             		drawingPanel.applyDS('highlight');
         		}
         	}
         }
         
    },
    
    /**
     * Decide if primary attribute changes.
     */
    isPrimaryAttributeChange: function(){
    	var form = this.rm_detail;
    	var record = form.record;
    	if(record.getValue('rm.rm_cat')!=form.getFieldValue('rm.rm_cat')
    		||record.getValue('rm.rm_type')!=form.getFieldValue('rm.rm_type')
    		||record.getValue('rm.dv_id')!=form.getFieldValue('rm.dv_id')
    		||record.getValue('rm.dp_id')!=form.getFieldValue('rm.dp_id')
    		||record.getValue('rm.prorate')!=form.getFieldValue('rm.prorate')){
    		return true;
    	}
    	
    	return false;
    },
    
    commonSave: function(formPanelID){
        var formPanel = View.panels.get(formPanelID);
        this.siteCodeChanged = this.hasChanged(formPanel, "site");
        if (!formPanel.newRecord) {
            this.operType = "UPDATE";
        }
        else {
            this.operType = "INSERT";
        }
        if (formPanel.save()) {
            //refresh tree panel and edit panel
            this.onRefreshPanelsAfterSave(formPanel);
            //get message from view file			 
            var message = getMessage('formSaved');
            //show text message in the form				
            formPanel.displayTemporaryMessage(message);
            
            return true;
        }
        
        return false;
        
    },
    
    
    /**
     * refresh tree panel after save
     * @param {Object} curEditPanel
     */
    onRefreshPanelsAfterSave: function(curEditPanel){
        if (this.siteCodeChanged) {
            this.refreshTreeview();
        }
        else {
            //refresh the tree panel
            this.refreshTreePanelAfterUpdate(curEditPanel);
        }
    },
    
    /**
     * refersh tree panel after save or delete
     * @param {Object} curEditPanel
     */
    refreshTreePanelAfterUpdate: function(curEditPanel){
        var parentNode = this.getParentNode(curEditPanel);
        if (parentNode.isRoot()) {
            this.refreshTreeview();
        }
        else {
			
            this.treeview.refreshNode(parentNode);
            if (parentNode.parent) {
                parentNode.parent.expand();
            }
			
            parentNode.expand();
        }
        //reset the global variable :curTreeNode
        this.setCurTreeNodeAfterUpdate(curEditPanel, parentNode);
    },
    
    /**
     * prepare the parentNode parameter for calling refreshNode function
     */
    getParentNode: function(curEditFormPanel){
        var rootNode = this.treeview.treeView.getRoot();
        var levelIndex = -1;
        if (this.curTreeNode) {
            levelIndex = this.curTreeNode.level.levelIndex;
        }
        if ("SITE" == this.operDataType) {
            return rootNode;
        }
        else //BUILDING
             if ("BUILDING" == this.operDataType) {
                switch (levelIndex) {
                    case 0:
                        return this.curTreeNode;
                        break;
                    case 1:
                        return this.curTreeNode.parent;
                        break;
                    case 2:
                        return this.curTreeNode.parent.parent;
                        break;
                    case 3:
                        return this.curTreeNode.parent.parent.parent;
                        break;
                    default:
                        return rootNode;
                        break;
                }
            }
            else 
                if ("FLOOR" == this.operDataType) {
                    //FLOOR
                    switch (levelIndex) {
                        case 1:
                            return this.curTreeNode;
                            break;
                        case 2:
                            return this.curTreeNode.parent;
                            break;
                        case 3:
                            return this.curTreeNode.parent.parent;
                            break;
                        default:
                            View.showMessage(getMessage("errorSelectBuilding"));
                            break;
                    }
                }
                else {
                    //ROOM
                    switch (levelIndex) {
                        case 2:
                            return this.curTreeNode;
                            break;
                        case 3:
                            return this.curTreeNode.parent;
                            break;
                        default:
                            View.showMessage(getMessage("errorSelectFloor"));
                            break;
                    }
                }
    },
    
    refreshTreeview: function(){
        var consolePanel = this.sbfFilterPanel;
        
        var siteId = consolePanel.getFieldValue('bl.site_id');
        if (siteId) {
            this.site_tree.addParameter('siteId', " site.site_id ='" + convert2SafeSqlString(siteId) + "'");
            this.site_tree.addParameter('siteOfNullBl', " site.site_id ='" + convert2SafeSqlString(siteId) + "'");
            this.site_tree.addParameter('siteOfNullFl', " site.site_id ='" + convert2SafeSqlString(siteId) + "'");
            this.site_tree.addParameter('siteOfNullRm', " site.site_id ='" + convert2SafeSqlString(siteId) + "'");
        }
        else {
            this.site_tree.addParameter('siteId', " 1=1 ");
            this.site_tree.addParameter('siteOfNullBl', " 1=1 ");
            this.site_tree.addParameter('siteOfNullFl', " 1=1 ");
            this.site_tree.addParameter('siteOfNullRm', " 1=1 ");
        }
        
        
        var buildingId = consolePanel.getFieldValue('rm.bl_id');
        if (buildingId) {
            this.site_tree.addParameter('blId', " = '" + convert2SafeSqlString(buildingId) + "'");
            this.site_tree.addParameter('blOfNullFl', " bl.bl_id ='" + convert2SafeSqlString(buildingId) + "'");
            this.site_tree.addParameter('siteOfNullBl', " 1=0 ");
            this.site_tree.addParameter('blOfNullRm', " bl.bl_id ='" + convert2SafeSqlString(buildingId) + "'");
        }
        else {
            this.site_tree.addParameter('blId', "IS NOT NULL");
            this.site_tree.addParameter('blOfNullFl', " 1=1 ");
            this.site_tree.addParameter('blOfNullRm', " 1=1 ");
        }
        
        var floorId = consolePanel.getFieldValue('rm.fl_id');
        if (floorId) {
            this.site_tree.addParameter('flId', " = '" + convert2SafeSqlString(floorId) + "'");
            this.site_tree.addParameter('siteOfNullBl', " 1=0 ");
            this.site_tree.addParameter('blOfNullFl', " 1=0 ");
            this.site_tree.addParameter('flOfNullRm', " fl.fl_id ='" + convert2SafeSqlString(floorId) + "'");
        }
        else {
            this.site_tree.addParameter('flId', "IS NOT NULL");
			this.site_tree.addParameter('flOfNullRm', " 1=1 ");
        }

        var roomId = consolePanel.getFieldValue('rm.rm_id');
        if (roomId) {
            this.site_tree.addParameter('rmId', " = '" + convert2SafeSqlString(roomId) + "'");
            this.site_tree.addParameter('siteOfNullBl', " 1=0 ");
            this.site_tree.addParameter('blOfNullFl', " 1=0 ");
            this.site_tree.addParameter('blOfNullRm', " 1=0 ");
			this.site_tree.addParameter('flOfNullRm', " 1=0 ");
        }
        else {
            this.site_tree.addParameter('rmId', "IS NOT NULL");
        }

		var dpId = consolePanel.getFieldValue('rm.dp_id');
        if (dpId) {
			this.site_tree.addParameter('dpIdSite', " rm.dp_id = '" + dpId + "'");
			this.site_tree.addParameter('dpIdSiteTwo', "site.site_id in (SELECT site_id FROM bl WHERE bl_id IN (SELECT bl_id FROM rm WHERE rm.dp_id = '" + dpId +"'))");
			this.site_tree.addParameter('dpIdBlOne', "bl.bl_id in (SELECT bl_id from rm where rm.dp_id = '" + dpId + "')"); 
			//this.site_tree.addParameter('dpIdFlOne', "(fl.bl_id in (select distinct bl_id from rm where dp_id = '" + dpId + "') AND fl.fl_id in (select fl_id from rm where dp_id ='" + dpId + "'))"); 
			this.site_tree.addParameter('dpIdFlOne', "fl.bl_id + ' ' + fl.fl_id in (select  bl_id + ' ' + fl_id from rm where dp_id = '" + dpId + "')"); 
			this.site_tree.addParameter('dpIdRm', "rm.dp_id ='" + dpId + "'"); 
        }
        else {
			this.site_tree.addParameter('dpId', " 1=1 ");
			this.site_tree.addParameter('dpIdSite', "  1=1 ");
			this.site_tree.addParameter('dpIdSiteTwo', " 1=1 ");
			this.site_tree.addParameter('dpIdBlOne', " 1=1 "); 
			this.site_tree.addParameter('dpIdFlOne', " 1=1 "); 
			this.site_tree.addParameter('dpIdRm', " 1=1 "); 
        }
		
        this.site_tree.refresh();
        this.curTreeNode = null;
    },
    
    /**
     * reset the curTreeNode variable after operation
     * @param {Object} curEditPanel : current edit form
     * @param {Object} parentNode
     */
    setCurTreeNodeAfterUpdate: function(curEditPanel, parentNode){
        if (this.operType == "DELETE") {
            this.curTreeNode = null;
        }
        else {
            switch (this.operDataType) {
                case "SITE":
                    var pkFieldName = "site.site_id";
                    break;
                case "BUILDING":
                    var pkFieldName = "bl.bl_id";
                    break;
                case "FLOOR":
                    var pkFieldName = "fl.fl_id";
                    break;
                case "ROOM":
                    var pkFieldName = "rm.rm_id";
                    break;
            }
            this.curTreeNode = this.getTreeNodeByCurEditData(curEditPanel, pkFieldName, parentNode);
        }
    },
    
    /**
     * check the curEditFormPanel.getRecord
     *
     * @param {Object} curEditFormPanel
	 * @param {Object} checkWhat What fields to check? Values in "site", "ctryStateRegnCity"
     * return -- true means the user has changed the site code field
	 * 			or one of ctry/state/regn/city code fields
     */
    hasChanged: function(curEditFormPanel, checkWhat){
        if (curEditFormPanel.id == "bl_detail") {
            var oleSiteCode = curEditFormPanel.record.oldValues["bl.site_id"];
            var currentSiteCode = curEditFormPanel.getFieldValue("bl.site_id");
			if (checkWhat == "site") {
            if (curEditFormPanel.getFieldValue("bl.site_id") == oleSiteCode) {
                return false;
            }
            else {
                return true;
            }
        }
			if (checkWhat == "ctryStateRegnCity" && currentSiteCode) {
				var ds = View.dataSources.get('ds_ab-sp-def-loc-rm_form_site');
				var rec = ds.getRecord(new Ab.view.Restriction({'site.site_id':currentSiteCode}));
				this.regnId = rec.getValue('site.regn_id');
				this.ctryId = rec.getValue('site.ctry_id');
				this.stateId = rec.getValue('site.state_id');
				this.cityId = rec.getValue('site.city_id');
				
				ctryId = curEditFormPanel.getFieldValue("bl.ctry_id");
				stateId = curEditFormPanel.getFieldValue("bl.state_id");
				regnId = curEditFormPanel.getFieldValue("bl.regn_id");
				cityId = curEditFormPanel.getFieldValue("bl.city_id");
				
				if ((ctryId && ctryId != this.ctryId)
						|| (stateId && stateId != this.stateId)
						|| (regnId && regnId != this.regnId)
						|| (cityId && cityId != this.cityId)
					) {
					return true;
				}
				else {
					return false;
				}
			}
        }
    },
    /**
     * get the treeNode according to the current edit from,
     * for example :
     * if current edit form is floor(operation is insert), but the current selected treeNode is building,
     * so need to make the two consistent ,by current edit form
     * @param {Object} curEditForm
     * @param {Object} parentNode
     */
    getTreeNodeByCurEditData: function(curEditForm, pkFieldName, parentNode){
        var pkFieldValue = curEditForm.getFieldValue(pkFieldName);
        for (var i = 0; i < parentNode.children.length; i++) {
            var node = parentNode.children[i];
            if (node.data[pkFieldName] == pkFieldValue) {
                return node;
            }
        }
        return null;
    },

    bl_detail_afterRefresh: function(){
    	var record = this.bl_detail.getRecord();
    	var hasGeocode = record.getValue('bl.lat') !== '' && record.getValue('bl.lon') !== '';
    	//this.bl_detail.fields.get('bl.geocodeField').hidden = hasGeocode;
    	var geocodeButton = document.getElementById('geocode');
    	geocodeButton.disabled = hasGeocode;
    },
    
	doGeocode: function() {
    	if (this.geocodeControl === null) {
            this.initGeocodeControl();
        }

        var restriction = this.getCurrentBlRestriction();
    	
		this.geocodeControl.geocode('ds_ab-sp-def-loc-rm_form_bl', 
			restriction, 'bl', 
			'bl.bl_id', 
			['bl.lat', 'bl.lon'], 
			['bl.address1', 'bl.city_id', 'bl.state_id', 'bl.zip', 'bl.ctry_id'], 
			true);
	},
	
    initGeocodeControl: function() {
        this.geocodeControl = new Ab.arcgis.Geocoder();
        this.geocodeControl.callbackMethod = refreshBlDetailPanel;        
    },

	getCurrentBlRestriction:function(){
		var record = this.bl_detail.record;
    	var restriction = new Ab.view.Restriction();
    	
    	if(record) {
 			restriction.addClause('bl.bl_id', record.getValue('bl.bl_id'), '=', 'OR');  
 		} else {
    		restriction.addClause('bl.bl_id', 'null', "=", "OR");
    	}
    	return restriction;
	},
	
	doLocate: function(context){
		var me = this;
		var restriction = this.getCurrentBlRestriction();
		var record = this.bl_detail.getRecord();
		
		View.openDialog('ab-locate-asset.axvw', restriction, false, {
		    width: 800,
		    height: 600,
		    record: record,
		    callback: function(){
		    	refreshBlDetailPanel();
		    }
		});
	},
	
	dialog_onClose:function(dialogController){
		refreshBlDetailPanel();
	},
	
	rm_detail_onCopy: function(){
		//960
		// Passes in the validateRmData function. On callback will refresh the tree
		View.openDialog('jll-ab-sp-def-loc-rm-dialog.axvw', null, false, {
			height: 500,
			width: 960,
			blId:  this.rm_detail.getFieldValue('rm.bl_id'),
			flId: this.rm_detail.getFieldValue('rm.fl_id'),
			rmId: 	this.rm_detail.getFieldValue('rm.rm_id'),
			validateRmData: validateRmData,
			ctrl: this,
			callback: function() {
		    	 defineLocRMController.onRefreshPanelsAfterSave(defineLocRMController.rm_detail);	
			}
			});
	}
})

function refreshBlDetailPanel(){
	defineLocRMController.bl_detail.refresh(defineLocRMController.bl_detail.restriction);
}

/*
 * set the global variable 'curTreeNode' in controller 'defineLocationRM'
 */
function onClickTreeNode(){
	var ctrl = defineLocRMController;
	var blNameLabelConfig = {lengthLimit : 50, textTemplate : "<span style='color:#777777;padding-left:4px;'>{0}</span>", nameFieldTemplate : "{0}", textColor : "#777777", defaultValue : "", raw : false };
	
    View.controllers.get('defineLocationRM').curTreeNode = View.panels.get("site_tree").lastNodeClicked;
    //kb#3047415: the Ab.arcgis.Geocoder control
	if ( View.controllers.get('defineLocationRM').curTreeNode.level.levelIndex==1 && !this.isLabelAlreadySet) {
		setButtonLabels(new Array('geocode','locate'), new Array('geocode','locate'));
	}
	
	// If a room was selected
	if(View.controllers.get('defineLocationRM').curTreeNode.level.levelIndex == '3')
	{
		document.getElementById('ownershipPanel_layoutWrapper').style.display = "";
		populateInitialOwnership();		

		BRG.UI.addNameField("bl_id", 
										ctrl.rm_detail, 
										"rm.bl_id", 
										"bl", 
										["name"], 
										{'rm.bl_id' : 'rm.bl_id'},
										blNameLabelConfig);
	}
	else if (View.controllers.get('defineLocationRM').curTreeNode.level.levelIndex == '1') // building 
	{
		
		var ctrl = defineLocRMController;
		var blRecords = ctrl.jll_bl_netsqft_rm_ds.getRecords("bl.bl_id = '" + ctrl.bl_detail.getFieldValue('bl.bl_id') + "'");
		ctrl.blId = ctrl.bl_detail.getFieldValue('bl.bl_id');
		
		/*
		// If a record was found then this building has at least one room thats linked to a drawing....make net_sq_ft read only
		if(blRecords.length > 0)
		{
			ctrl.bl_detail.enableField('bl.net_sq_ft', false);
			var e = document.getElementById('bl_detail_bl.net_sq_ft');
			e.style.border = "none";
			e.style.color = "#777777";		
		}
		else
		{
			ctrl.bl_detail.enableField('bl.net_sq_ft', true);
			var e = document.getElementById('bl_detail_bl.net_sq_ft');
			e.style.border = "";
			e.style.color = "black";
		}
		*/
	}
}

function onClickSiteNode(){
    var curTreeNode = View.panels.get("site_tree").lastNodeClicked;
    var siteId = curTreeNode.data['site.site_id'];
    View.controllers.get('defineLocationRM').curTreeNode = curTreeNode;
    if (!siteId) {
        View.panels.get("site_detail").show(false);
        View.panels.get("bl_detail").show(false);
        View.panels.get("fl_detail").show(false);
        View.panels.get("rm_detail").show(false);
    }
    else {
        var restriction = new Ab.view.Restriction();
        restriction.addClause("site.site_id", siteId, '=');
        View.panels.get('sbfDetailTabs').selectTab("siteTab", restriction, false, false, false);
    }
}

function afterGeneratingTreeNode(treeNode){
    if (treeNode.tree.id != 'site_tree') {
        return;
    }
    var labelText1 = "";
    if (treeNode.level.levelIndex == 0) {
        var siteCode = treeNode.data['site.site_id'];
        if (!siteCode) {
            labelText1 = "<span class='" + treeNode.level.cssPkClassName + "'>" + getMessage("noSite") + "</span> ";
            treeNode.setUpLabel(labelText1);
        }
    }
    if (treeNode.level.levelIndex == 1) {
        var buildingName = treeNode.data['bl.name'];
        var buildingId = treeNode.data['bl.bl_id'];
        
        labelText1 = "<span class='" + treeNode.level.cssPkClassName + "'>" + buildingId + "</span> ";
        labelText1 = labelText1 + "<span class='" + treeNode.level.cssClassName + "'>" + buildingName + "</span> ";
        treeNode.setUpLabel(labelText1);
    }
    if (treeNode.level.levelIndex == 2) {
        var floorId = treeNode.data['fl.fl_id'];
        var floorName = treeNode.data['fl.name'];
        
        labelText1 = "<span class='" + treeNode.level.cssPkClassName + "'>" + floorId + "</span> ";
        labelText1 = labelText1 + "<span class='" + treeNode.level.cssClassName + "'>" + floorName + "</span> ";
        treeNode.setUpLabel(labelText1);
    }
    if (treeNode.level.levelIndex == 3) {
        var roomId = treeNode.data['rm.rm_id'];
        var roomName = treeNode.data['rm.name'];
        
        labelText1 = "<span class='" + treeNode.level.cssPkClassName + "'>" + roomId + "</span> ";
        labelText1 = labelText1 + "<span class='" + treeNode.level.cssClassName + "'>" + roomName + "</span> ";
        treeNode.setUpLabel(labelText1);
    }
}

function createRestrictionForLevel(parentNode, level){
    var restriction = null;
    if (parentNode.data) {
        var siteId = parentNode.data['site.site_id'];
        if (!siteId && level == 1) {
            restriction = new Ab.view.Restriction();
            restriction.addClause('bl.site_id', '', 'IS NULL', 'AND', true);
        }
    }
    return restriction;
}

function setButtonLabels(arrButtons, arrLabels){
	var maxLabelIndex = -1;
	var maxLabelLength = -1;
	var maxWidth = 0;
	for(var i=0; i < arrLabels.length; i++){
		var crtText = getMessage(arrLabels[i]);
		if(crtText.length > maxLabelLength){
			maxLabelLength = crtText.length;
			maxLabelIndex = i;
		}
	}
	// set label for maxLabelIndex
	var objButton = document.getElementById(arrButtons[maxLabelIndex]);
	objButton.value = getMessage(arrLabels[maxLabelIndex]);
	maxWidth = objButton.clientWidth;
	for(var i =0;i < arrButtons.length; i++){
		var crtObj = document.getElementById(arrButtons[i]);
		crtObj.value = getMessage(arrLabels[i]);
		crtObj.style.width = (maxWidth+10) + "px";
	}
	
	this.isLabelAlreadySet = true;
}


/**
	Custom WASHU building data verification. Should be called before save.
	
	@return true if the data if valid, false if something not valid
*/
function validateBlData()
{
	var ctrl = defineLocRMController;
	var isValid = true;
	var ownership = defineLocRMController.bl_detail.getFieldValue('bl.ownership');
	var ownershipOther = defineLocRMController.bl_detail.getFieldValue('bl.owner_other'); 
	var acqYear = defineLocRMController.bl_detail.getFieldValue('bl.acq_year');
	var extGross = parseFloat(defineLocRMController.bl_detail.getFieldValue('bl.area_gross_ext'));
	var intGross = parseFloat(defineLocRMController.bl_detail.getFieldValue('bl.area_gross_int'));
	var blId = defineLocRMController.bl_detail.getFieldValue('bl.bl_id');
	var blStatus = defineLocRMController.bl_detail.getFieldValue('bl.status');
	var blDateRemoved = defineLocRMController.bl_detail.getFieldValue('bl.date_removed');
	var siteId = ctrl.bl_detail.getFieldValue('bl.site_id');
	var ownVals = ctrl.bl_detail.fields.get("bl.ownership").config.enumValues;
	var zip = ctrl.bl_detail.getFieldValue('bl.zip');
	var validOwnField = false;
	var zipError = false;
	var blIdError = false;
	var e;
	var dateFormatted = ctrl["ds_ab-sp-def-loc-rm_form_bl"].formatValue("bl.date_last_updated", new Date());
	
	
	ctrl.bl_detail.clearValidationResult();
	
	// Format acqYear to be int if it's populated
	if(acqYear != "")
		acqYear = parseInt(defineLocRMController.bl_detail.getFieldValue('bl.acq_year'))
	
	if(blStatus == 'REMOVED' && blDateRemoved == "")
		ctrl.bl_detail.setFieldValue('bl.date_removed', dateFormatted);
	else if(blStatus == 'ACTIVE')
		ctrl.bl_detail.setFieldValue('bl.date_removed', '');
	else if(blStatus == "")
	{
		isValid = false;
		ctrl.bl_detail.addInvalidField('bl.status', "");
	}
	
	if( acqYear !== "" && (isNaN(acqYear) || acqYear < 1900 || acqYear > new Date().getFullYear()))
	{
		isValid = false;
		View.showMessage("Year is not Valid");	
		ctrl.bl_detail.addInvalidField('bl.acq_year', "Year is not valid");
	}
	
	if(ownership == "Other Owner")
	{
		if(ownershipOther == "")
		{
			isValid = false;
			ctrl.bl_detail.addInvalidField('bl.owner_other', "Required if Ownership is 'Other Owner'");
		}		
	}
	
	if(extGross < intGross)
	{
		isValid = false;
		ctrl.bl_detail.addInvalidField('bl.area_gross_ext', "Exterior must be greater than interior");
		ctrl.bl_detail.addInvalidField('bl.area_gross_int', "Exterior must be greater than interior");	
	}
	
	if(blId.length > 5)
	{
		isValid = false;
		ctrl.bl_detail.addInvalidField('bl.bl_id', "Building ID cannot be more than 5 characters");
	}
	
	// Set the space office field based on site code
	if(siteId.indexOf("MED") == 0)
		ctrl.bl_detail.setFieldValue("bl.space_office", "MEDICAL");
	else
		ctrl.bl_detail.setFieldValue("bl.space_office", "DANFORTH");
	
	// Checks that the ownership field is one of the valid enumValues
	for (var key in ownVals) {

			if(ownership == key)
				validOwnField = true;

	}
	
	if(validOwnField == false)
	{
		ctrl.bl_detail.addInvalidField('bl.ownership', "Please select a valid value");	
		isValid = false;
	}
	
	if(ctrl.blId != blId && ctrl.bl_detail.record.isNew == false)
	{
		ctrl.bl_detail.addInvalidField('bl.bl_id', 'You cannot change the building code');	
		blIdError = true;
		isValid = false;
	}
	
	if(zip.length < 5)
	{
		ctrl.bl_detail.addInvalidField("bl.zip", "Postal code must be at least 5 characters");	
		isValid = false;
	}
	else if(zip.length > 5 && zip.indexOf('-') != 5  || (zip.length != 10 && zip.length != 5))
	{
		ctrl.bl_detail.addInvalidField("bl.zip", "Postal code must be in the format of 12345 or 12345-1234");	
		zipError = true;
		isValid = false;
	}
	
	if(isValid == false)
		ctrl.bl_detail.displayValidationResult();
	
	// Need to format the message
	if(zipError)
	{
		e = document.getElementById('bl_detail_bl.zip');
		e = e.nextSibling;
		e = e.nextSibling;
		e.innerHTML = "Postal code must be in the format of" + "</br>" + "12345 or 12345-1234";
		e.style.color = "red";
	}
	
	// Need to format the message
	if(blIdError)
	{
		e = document.getElementById('bl_detail_bl.bl_id');
		e = e.nextSibling;
		e = e.nextSibling;
		e.innerHTML = "You cannot change the building code";
		e.style.color = "red";
		e.style.fontWeight = "900";
	}
		
	
	return isValid;
	
	
}


/**
	beforeSave function for bl_detail panel. It will populated date_last_updated
	with current date and last_updated_by with the full name of the user logged in.
	
*/
function blDetailBeforeSave()
{
	var ctrl = defineLocRMController;
	var emRec =  ctrl.jll_em_def_rm_ds.getRecord("em.em_id = '" + View.user.employee.id + "'");
	var fullName = emRec.values['em.name_first'] + " " + emRec.values['em.name_last'];
	var dateFormatted = ctrl["ds_ab-sp-def-loc-rm_form_bl"].formatValue("bl.date_last_updated", new Date());
	
	//ctrl.bl_detail.setFieldValue('bl.date_last_updated', new Date());
	//ctrl.bl_detail.setFieldValue('bl.date_last_updated', '02/06/1998');
	ctrl.bl_detail.setFieldValue('bl.date_last_updated', dateFormatted);
	ctrl.bl_detail.setFieldValue("bl.last_updated_by", fullName);
}

/**
	beforeSave function for rm_detail .
	Breaks drawing links and nulls square footage field and populates the last saved date and by whom.
	
*/
function rmDetailBeforeSave()
{
	var ctrl = defineLocRMController;
	var rmCat = ctrl.rm_detail.getFieldValue("rm.rm_cat");
	var rmType = ctrl.rm_detail.getFieldValue("rm.rm_type");
	var emRec =  ctrl.jll_em_def_rm_ds.getRecord("em.em_id = '" + View.user.employee.id + "'");
	var fullName = emRec.values['em.name_first'] + " " + emRec.values['em.name_last'];
	var dateFormatted = ctrl["ds_ab-sp-def-loc-rm_form_bl"].formatValue("bl.date_last_updated", new Date());
	
	if(rmCat == "REM" && rmType == "REM")
	{
		// Breaking drawing link
		ctrl.rm_detail.setFieldValue('rm.dwgname', '');
		ctrl.rm_detail.setFieldValue('rm.ehandle', '');
		
		// Blank out all area fields
		ctrl.rm_detail.setFieldValue("rm.area", '');
		ctrl.rm_detail.setFieldValue("rm.area_manual", '');
		ctrl.rm_detail.setFieldValue("rm.area_alloc", '');
		ctrl.rm_detail.setFieldValue("rm.area_chargable", '');
		ctrl.rm_detail.setFieldValue("rm.area_comn", '');
		ctrl.rm_detail.setFieldValue("rm.area_comn_nocup", '');
		ctrl.rm_detail.setFieldValue("rm.area_comn_ocup", '');
		ctrl.rm_detail.setFieldValue("rm.area_comn_rm", '');
		ctrl.rm_detail.setFieldValue("rm.area_comn_serv", '');
		ctrl.rm_detail.setFieldValue("rm.area_unalloc", '');
		
		document.getElementById('ownershipPanel_layoutWrapper').style.display = "none";
		ctrl.rm_detail.show(false);

	}
	
	ctrl.rm_detail.setFieldValue('rm.date_last_updated', dateFormatted);
	ctrl.rm_detail.setFieldValue("rm.last_updated_by", fullName);
}

/**
	When saving a new building, pad the bl_id if it's not 5 chracters with 0's
	
	@param blId - building id that is less than 5 characters long
	@return padded bl_id
*/
function padBlCode(blId)
{

	while(blId.length < 5)
		blId = '0' + blId;
	
	return blId;
	
}

/**
	When saving a new room, pad the rm_id if it's not 5 chracters with 0's
	
	@param rmId - room id that is less than 5 characters long
	@return padded rm_id
*/
function padRmCode(rmId)
{

	while(rmId.length < 5)
		rmId = '0' + rmId;
	
	return rmId;
	
}
/**
	Custom WASHU function to validates and auto corrects any data that it can.
	(billable, rm_id..etc)
	
	@param ctrl - Controller of the view
	@param panel - panel id where the rm data is located
	@param rmDs - Room Datasource with at least bl_id, fl_id, rm_id
	
	@return true if the data if valid, false if something not valid
*/
function validateRmData(ctrl, panel, rmDs, ownerPanel)
{
	var isValid = true;	
	var loanFrom = new Date(ctrl[panel].getFieldValue('rm.loan_from_date'));
	var loanTo = new Date(ctrl[panel].getFieldValue('rm.loan_to_date'));
	var blId = ctrl[panel].getFieldValue('rm.bl_id');
	var flId = ctrl[panel].getFieldValue('rm.fl_id');
	var rmId = ctrl[panel].getFieldValue('rm.rm_id');
	var rmIdSub = ctrl[panel].getFieldValue('rm.rm_id').substr(0,2);
	var rmCat = ctrl[panel].getFieldValue('rm.rm_cat');
	var rmType = ctrl[panel].getFieldValue('rm.rm_type');
	var dpId = ctrl[panel].getFieldValue('rm.dp_id');
	var rmOwnership = ctrl[ownerPanel].getFieldValue('rm.rm_ownership');
	var blOwnership = ctrl[ownerPanel].getFieldValue('bl.ownership');

	ctrl[panel].clearValidationResult();
	ctrl[ownerPanel].clearValidationResult();
	
	setBillable();

	// Loan from cannot be greater than loan to
	if(loanFrom !=  ""  && loanTo != "")
	{
		if(loanFrom.getTime() > loanTo.getTime())
		{
			isValid = false;
			ctrl[panel].addInvalidField('rm.loan_to_date', 'To Date cannot be prior to From Date');
		}
	}

	if(blOwnership == 'Joint' && rmOwnership == '')
	{
		isValid = false;
		ctrl[ownerPanel].addInvalidField('rm.rm_ownership', "Required if Building Ownership is 'Joint'" );	
	}
	
	if(rmId.length > 6)
	{
		isValid = false;
		ctrl[panel].addInvalidField("rm.rm_id", "Room Code must be 6 characters or less.");	
	}
	
	// Special checks for rooms based on rmCat/rmType != REM/REM
	if(rmCat != "REM" && rmType != "REM")
	{
		// Not a validation - Pad rm_code if need be
		if(ctrl[panel].getFieldValue('rm.rm_id') != "")
			ctrl[panel].setFieldValue('rm.rm_id', padRmCode(ctrl[panel].getFieldValue('rm.rm_id')));
		
		rmId = ctrl[panel].getFieldValue('rm.rm_id'); // Reset the rmId...it might have been padded
		
		if(dpId == '000000' && !(rmType.charAt(0) == 'W' || rmType.charAt(0) == 'X' || rmType.charAt(0) == 'Y' || rmType.charAt(0) == 'Z' ) ) 
		{
			isValid = false;
			ctrl[panel].addInvalidField('rm.rm_type', "Must start with 'W', 'X', 'Y', OR 'Z' if Assignee Deparment is '000000' " );			
		}
		
		if(dpId != '000000' && (rmType.charAt(0) == 'W' || rmType.charAt(0) == 'X' || rmType.charAt(0) == 'Y' || rmType.charAt(0) == 'Z' ) ) 
		{
			isValid = false;
			ctrl[panel].addInvalidField('rm.dp_id', "Must be '000000' if Room Type starts with 'W', 'X', 'Y', OR 'Z'" );			
		}
		
		// Not a validation - Set not_billable_sw to 1 if rm_type starts with 0
		if(rmType.charAt(0) == "0")
			ctrl[panel].setFieldValue('rm.not_billable_sw', '1');
		
		if( (rmId.indexOf("CONS") > -1) && rmType != "ZZZ")		
		{
			isValid = false;
			ctrl[panel].addInvalidField('rm.rm_type', "Must be 'ZZZ' if Room Code Contains 'CONS'" );	
		}
		
		if( rmId.indexOf("CONS") > -1  && rmIdSub != flId)
		{
			isValid = false;
			ctrl[panel].addInvalidField('rm.rm_id', "Room Code must match floor code." );	
		}
		
		if(rmType == "ZZZ")
		{
			var rmIdSub1 = rmId.substring(0, rmId.indexOf('CONS'));// Characters before CONS -- JLL Update 11/4/2019 WS
			var rmIdSub2 = rmId.substring(2, 6); // Next 4 characters
			//rmIdSub1 = parseInt(rmIdSub1);
			
			if(!(rmIdSub2.indexOf("CONS") > -1) || rmIdSub1 != flId)
			{
				isValid = false;
				ctrl[panel].addInvalidField('rm.rm_id', "If room type is 'ZZZ' then Room Code must be Floor ID+'CONS'" );	
			}
		}
		
	}
	
	// Checks that this is unique room code within the building
	// This needs to happen after the rmId is possibly padded
	if(!validateUniqueRmId(blId, rmId, ctrl, panel, rmDs))
	{
		isValid = false;
		ctrl[panel].addInvalidField('rm.rm_id', 'Room codes must be unique within a building');	
	}

	
	if(isValid == false)
	{
		ctrl[panel].displayValidationResult();
		if(ownerPanel != undefined)
			ctrl[ownerPanel].displayValidationResult();
	}
	
	return isValid;
}

/**
	Checks if an rm_id is unqiue within a building.
	Assumes that any currently stored rm is unique within it's building
	
	@param blId - Building ID
	@param rmId - Room ID
	@param ctrl - Controller of the view
	@param panel - panel id where the rm data is located
	@param rmDs - Room Datasource with at least bl_id, fl_id, rm_id
	
	@return false if it's NOT unqiue, true if it IS unique
*/
function validateUniqueRmId(blId, rmId, ctrl, panel, rmDs)
{
	var countRm = ctrl[rmDs].getRecords("rm.bl_id = '" + blId +"' AND rm.rm_id = '" + rmId + "'").length;
	
	if(ctrl[panel].newRecord)
	{
		// If it's a new record we would not expect to find a similar rm_id
		if(countRm != 0)
			return false;
	}
	else
	{
		// The user changed the rm_id of a currently existing room...the countRm better be 0 because 
		if(ctrl[panel].fields.get('rm.rm_id').getStoredValue() != ctrl[panel].getFieldValue('rm.rm_id'))
		{
			if(countRm != 0)
				return false;		
		}
		else
		{
			// User did not change the rmId...assume it's already valid. TODO: REMOVE THIS CODE LATER
		}
	}

	return true;
	
}

/**
	Updates the rm_cat and rm_type description fields.
	Gets called when a new rm_type is selected.
	
*/
function updateDescriptionFields(value1, value2)
{
	var ctrl = defineLocRMController;
	var rmRecord;
	
	if(value1 == "rm.rm_cat")
		ctrl.selectedRmCat = value2;
	else if(value1 == "rm.rm_type")
	{
		rmRecord = ctrl.jll_rm_lookup_def_rm_ds.getRecord("rmtype.rm_cat = '" + ctrl.selectedRmCat + "' AND rmtype.rm_type = '" + value2 + "'"  )
		
		ctrl.rm_detail.setFieldValue('rmcat.description', rmRecord.values['rmcat.description']);
		ctrl.rm_detail.setFieldValue('rmtype.description', rmRecord.values['rmtype.description']);
	}
}


/**
	Formats the ownershp panel so that it has the fieldset outline and centers it
	
*/
function formatOwnershipPanel()
{
	
	var ctrl = defineLocRMController;
	var table = document.getElementById('ownershipPanel_body');
	var divOwnership = document.getElementById('ownershipPanel');
	
	table.outerHTML = "<fieldset> <legend>Ownership</legend>" + table.outerHTML + "</fieldset>";
	//divOwnership.style.width = "60%"; 
	//divOwnership.style.margin = "auto";
	
		
}

/**
	When a room is first selected, the data in the owernship panel needs to be properly populated
*/
function populateInitialOwnership()
{
	var ctrl = 	defineLocRMController;
	var blId = 	ctrl.rm_detail.getFieldValue('rm.bl_id');
	var flId = 	ctrl.rm_detail.getFieldValue('rm.fl_id');
	var rmId = 	ctrl.rm_detail.getFieldValue('rm.rm_id');
	var rmRecord =	ctrl['ds_ab-sp-def-loc-rm_form_rm'].getRecord("rm.bl_id = '" + blId +"' AND rm.fl_id = '" + flId + "' AND rm.rm_id = '" + rmId + "'");
	
	ctrl.ownershipPanel.setFieldValue('rm.rm_ownership', rmRecord.values['rm.rm_ownership']);
	//ctrl.ownershipPanel.setFieldValue('rm.rm_ownership_other', rmRecord.values['rm.rm_ownership_other']);
	ctrl.ownershipPanel.setFieldValue('bl.ownership', rmRecord.values['bl.ownership']);
	ctrl.ownershipPanel.setFieldValue('bl.owner_other', rmRecord.values['bl.owner_other']);
	
}
/**
	Takes the data from the owernship panel and puts it into the hidden fields of the rm_detail panel.
	Should be called before any save checking takes place.
	
*/
function populateFromOwnership()
{
	var ctrl = defineLocRMController;
	
	ctrl.rm_detail.setFieldValue('rm.rm_ownership', ctrl.ownershipPanel.getFieldValue('rm.rm_ownership'));
	//ctrl.rm_detail.setFieldValue('rm.rm_ownership_other', ctrl.ownershipPanel.getFieldValue('rm.rm_ownership_other'));
}

/**
		Hide the copy button if the rm_id doesn't exist.
		Shows the copy button if the rm_id exsits.
*/
function showCopyButton()
{	

}

/**
	Custom select value for room type
*/
function rmTypeSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Room Type',
			fieldNames: ['rm.rm_cat', 'rm.rm_type'],
			selectTableName: 'rmtype',
			selectFieldNames: ['rmtype.rm_cat', 'rmtype.rm_type'],
			visibleFields: [
				{fieldName: 'rmtype.rm_cat', title: "Room Category"},
				{fieldName: 'rmtype.rm_type', title: 'Room Type'}
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}

/**
	Custom select value for room department
*/
function rmDpSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Assignee Deparment',
			fieldNames: ['rm.dv_id', 'rm.dp_id'],
			selectTableName: 'dp',
			selectFieldNames: ['dp.dv_id', 'dp.dp_id'],
			visibleFields: [
				{fieldName: 'dp.dv_id', title: "Division Code"},
				{fieldName: 'dp.dp_id', title: 'Assignee Department'},
				{fieldName: 'dp.name', title: 'Deparment Name'}
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}
/**
	Custom select value for room department
*/
function rmAcademicUnitSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Academic Unit',
			fieldNames: ['rm.academic_unit_id'],
			selectTableName: 'afm.wu_academic_unit',
			selectFieldNames: ['afm.wu_academic_unit.academic_unit_id', 'afm.wu_academic_unit.academic_unit_description'],
			visibleFields: [
				{fieldName: 'afm.wu_academic_unit.academic_unit_id', title: "Academic Unit Id"},
				{fieldName: 'afm.wu_academic_unit.academic_unit_description', title: 'Academic Unit Description'},
				
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}

function rmUsageSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Room Usage',
			fieldNames: ['rm.usage'],
			selectTableName: 'afm.wu_usuage',
			selectFieldNames: ['afm.wu_usage.Description', 'afm.wu_usage.bl_rm_usage],
			visibleFields: [
				{fieldName: 'afm.wu_usage.Description', title: "Building and Room Usuage Description"},
				{fieldName: 'afm.wu_usage.bl_rm_usage', title: 'Building and Room Usage'},
				
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}

function primaryblUsageSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Primary Building Usage',
			fieldNames: ['primary_bl_usage'],
			selectTableName: 'afm.wu_usuage',
			selectFieldNames: ['afm.wu_usage.Description', 'afm.wu_usage.bl_rm_usage],
			visibleFields: [
				{fieldName: 'afm.wu_usage.Description', title: "Building and Room Usuage Description"},
				{fieldName: 'afm.wu_usage.bl_rm_usage', title: 'Building and Room Usage'},
				
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}
function secondaryblUsageSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'SecondaryBuilding Usage',
			fieldNames: ['secondary_bl_usage'],
			selectTableName: 'afm.wu_usuage',
			selectFieldNames: ['afm.wu_usage.Description', 'afm.wu_usage.bl_rm_usage],
			visibleFields: [
				{fieldName: 'afm.wu_usage.Description', title: "Building and Room Usuage Description"},
				{fieldName: 'afm.wu_usage.bl_rm_usage', title: 'Building and Room Usage'},
				
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}


function blAcademicUnitSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Building Academic Unit',
			fieldNames: ['bl.academic_unit'],
			selectTableName: 'afm.wu_usuage',
			selectFieldNames: ['afm.wu_usage.Description', 'afm.wu_usage.bl_rm_usage],
			visibleFields: [
				{fieldName: 'afm.wu_usage.Description', title: "Building and Room Usuage Description"},
				{fieldName: 'afm.wu_usage.bl_rm_usage', title: 'Building and Room Usage'},
				
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}


function rmUsageSelectVal()
{			
		View.selectValue({
			formId: 'rm_detail',
			title: 'Room Usage',
			fieldNames: ['rm.usage'],
			selectTableName: 'afm.wu_usage',
			selectFieldNames: ['afm.wu_usage.description', 'afm.wu_usage.Type'],
			visibleFields: [
				{fieldName: 'afm.wu_usage.description', title: "Room Usage Description"},
				{fieldName: 'afm.wu_usage_type', title: "Room Usage Type"},
				
			],
			applyFilter: true,
			showIndex: true,
			actionListener: updateDescriptionFields
	});
}
/**
	Checks the user groups to see if they are part of the read only group.
	Hides actions buttons if they are readOnly
*/
function checkAndHandleUserGrps()
{
	var ctrl = defineLocRMController;
	var elements = document.getElementsByClassName("x-btn-wrap x-btn");
	
	// Part of read only and not admin -- hide save and delete buttons
	if(View.user.isMemberOfGroup('WUSR') && !View.user.isMemberOfGroup('%'))
	{
		for(var i = 0; i< elements.length; i++)
		{
			if(elements[i].id == "save" || elements[i].id == "delete" || elements[i].id == "copy")
				elements[i].parentElement.style.display = "none";	
		}
			
	}
}

/**
	Sets the not_billable_sw field based on if the user checked the box or not since we are only showing 1 of the boxes.
	Because of the CSS customization on check boxes, we need to manually set this field based 
	on if they  checked the box 
	
*/
function setBillable()
{
	var ctrl = defineLocRMController;
	var billableVal = ctrl.rm_detail.getFieldValue("rm.not_billable_sw");
	var e = document.getElementsByName("rm_detail_rm.not_billable_sw");
	
	if(billableVal == "")
	{
		ctrl.rm_detail.setFieldValue("rm.not_billable_sw", "0");
		
		if(e != null && e[0].value == "0")
			// If it's the no box
			e[0].checked = true;
		else
			// If it's the no box
			e[1].checked = true;
	}
	
}









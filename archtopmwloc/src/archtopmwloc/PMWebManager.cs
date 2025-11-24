using archtopmwloc.Models;
using archtopmwloc.Options;
using EA.Email.Validation;
using EA.PMWeb.Core;
using EA.PMWeb.Core.ViewModels.Location.svc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace archtopmwloc
{
    public interface IPMWebManager
    {
        BuildingInfoViewModel GetBuilding(MuleBuildingToDRABulding wordaytopmwebBuilding);
        Task ProcessBuildingAsync(MuleBuildingToDRABulding wordaytopmwebBuilding, List<ValidationError> validationError);
        bool CheckBuildingServiceAlive();
        FloorInfoViewModel GetFloor(MuleFloorToDRAFloor workdaytopmwebFloor);
        Task ProcessFloorAsync(MuleFloorToDRAFloor workdaytopmwebFloor, List<ValidationError> validationError);
        bool CheckFloorServiceAlive();
        string CorrelationId { get; set; }
    }
    public class PMWebManager : IPMWebManager
    {
        private readonly IPMWebProvider _pmwebProvider;
        private readonly ILogger<PMWebManager> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private string correlationId;

        public PMWebManager(IPMWebProvider pmwebProvider, ILogger<PMWebManager> logger, DRATaskOptions dRATaskOptions)
        {
            _pmwebProvider = pmwebProvider;
            _logger = logger;
            _draTaskOptions = dRATaskOptions;
        }

        public string CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
            }
        }

        public const string Sucessmessage = "S";

        #region [====================== Get Building data from PMWeb ==================]
        public BuildingInfoViewModel GetBuilding(MuleBuildingToDRABulding wordaytopmwebBuilding)
        {
            return _pmwebProvider.GetBuildingById(wordaytopmwebBuilding.Building_id).GetAwaiter().GetResult();
        }
        #endregion

        #region [============ Mapping PMWeb data with local model object =============]

        public BuildingInfoViewModel PmwebdataMap(MuleBuildingToDRABulding buildingdata, BuildingInfoViewModel buildingViewModel)
        {
            var draId = _draTaskOptions.TaskID;

            try
            {
                buildingViewModel.Code = buildingdata.Building_id;
                if (buildingdata.BuildingStatus == "ACTIVE")
                {
                    buildingViewModel.IsActive = true;
                }
                else
                {
                    buildingViewModel.IsActive = false;
                }
                buildingViewModel.Name = buildingdata.BuildingName;
                buildingViewModel.LocationId = buildingdata.Site;
                buildingViewModel._LocationName = LocationNameMapping(buildingdata.Site);
                buildingViewModel.Address1 = buildingdata.AddressLine1;
                buildingViewModel.Address2 = buildingdata.AddressLine2;
                buildingViewModel.City = buildingdata.City;
                buildingViewModel.State = buildingdata.StateProvinceCode;
                buildingViewModel.Zip = buildingdata.PostalCode;
                buildingViewModel.ActualGrossArea = Convert.ToDecimal(buildingdata.AreaInteriorGross);
                buildingViewModel.ActualUsable = Convert.ToDecimal(buildingdata.AreaOccupiable);

                return buildingViewModel;
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                _logger.LogError($"{draId},{CorrelationId}, Error while mapping records to PMWeb Building." + message);
                BuildingInfoViewModel model = new BuildingInfoViewModel();
                return model;
            }
        }

        #endregion

        #region [====================== Add, Update records to PMWeb ==================]

        public async Task ProcessBuildingAsync(MuleBuildingToDRABulding wordaytopmwebBuilding, List<ValidationError> validationError)
        {
            var draId = _draTaskOptions.TaskID;
            try
            {
                if (!wordaytopmwebBuilding.IsValid(ValidationSeverity.Information))
                {
                    wordaytopmwebBuilding.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                    wordaytopmwebBuilding.Message = "Building Error: ObjectIdentifier=" + wordaytopmwebBuilding.ObjectIdentifier + "Error Messages: " + string.Join(",", wordaytopmwebBuilding.Errors.Select(t => t.Message));
                    validationError.AddRange(wordaytopmwebBuilding.Errors);
                    return;
                }

                var Buildingrecord = GetBuilding(wordaytopmwebBuilding);

                if (Buildingrecord == null)
                {
                    var buildingViewModel = new BuildingInfoViewModel();

                    buildingViewModel.ConditionDate = DateTime.Now;
                    buildingViewModel._CreateDate = DateTime.Now;
                    buildingViewModel._LastUpdateDate = DateTime.Now;
                    buildingViewModel.Status = "Approved";

                    BuildingInfoViewModel viewmodel = PmwebdataMap(wordaytopmwebBuilding, buildingViewModel);
                    var JosnConvert = JsonConvert.SerializeObject(viewmodel);
                    var result = await _pmwebProvider.AddBuildingEntriesAsync(viewmodel);

                    if (result?.First().StatusCode == Sucessmessage)
                    {
                        wordaytopmwebBuilding.Message = $"Successfully Added Building, Building_id : { wordaytopmwebBuilding.Building_id}";
                        wordaytopmwebBuilding.Status = MulsoftLocationToPMWebStatusEnum.Successful.ToString();
                    }
                    else
                    {
                        wordaytopmwebBuilding.Message = "Building Error: ObjectIdentifier=" + wordaytopmwebBuilding.ObjectIdentifier + "Error Messages: On adding " + result?.First().StatusMessage;
                        wordaytopmwebBuilding.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{draId}, {CorrelationId}, Error while Adding records to PMWeb Building. Error Messages: On adding , { result?.First().StatusMessage}");
                        erro.Message = "Building Error: ObjectIdentifier=" + wordaytopmwebBuilding.ObjectIdentifier + "Error Messages: On adding " + result?.First().StatusMessage;
                        erro.ClassName = nameof(MuleBuildingToDRABulding);
                        erro.ObjectIdentifier = $"Building_id : {wordaytopmwebBuilding.Building_id}, BuildingName : {wordaytopmwebBuilding.BuildingName}";
                        validationError.Add(erro);
                        return;
                    }
                }
                else
                {
                    Buildingrecord.ConditionDate = DateTime.Now;
                    Buildingrecord._LastUpdateDate = DateTime.Now;
                    BuildingInfoViewModel viewmodel = PmwebdataMap(wordaytopmwebBuilding, Buildingrecord);
                    var JosnConvert = JsonConvert.SerializeObject(viewmodel);
                    var result = await _pmwebProvider.UpdateBuildingEntriesAsync(viewmodel);

                    if (result?.First().StatusCode == Sucessmessage)
                    {
                        wordaytopmwebBuilding.Message = $"Successfully Updated Building, Building_id : {wordaytopmwebBuilding.Building_id}";
                        wordaytopmwebBuilding.Status = MulsoftLocationToPMWebStatusEnum.Successful.ToString();
                    }
                    else
                    {
                        wordaytopmwebBuilding.Message = "Building Error: ObjectIdentifier=" + wordaytopmwebBuilding.ObjectIdentifier + "Error Messages: On Updating " + result?.First().StatusMessage;
                        wordaytopmwebBuilding.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{draId}, {CorrelationId}, Error while Updating records PMWeb Building. Error Messages: On Updating,  { result?.First().StatusMessage}");
                        erro.Message = "Journal Error: ObjectIdentifier=" + wordaytopmwebBuilding.ObjectIdentifier + "Error Messages: On Updating " + result?.First().StatusMessage;
                        erro.ClassName = nameof(MuleBuildingToDRABulding);
                        erro.ObjectIdentifier = $"Building_id : {wordaytopmwebBuilding.Building_id}, BuildingName : {wordaytopmwebBuilding.BuildingName}";
                        validationError.Add(erro);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                ValidationError erro = new ValidationError();
                _logger.LogError($"{draId}, {CorrelationId}, Error while Adding records to PMWeb Building." + message);
                erro.Message = "Building Error: ObjectIdentifier=" + wordaytopmwebBuilding.ObjectIdentifier + "Error Messages: " + message;
                erro.ClassName = nameof(MuleBuildingToDRABulding);
                erro.ObjectIdentifier = $"Building_id : {wordaytopmwebBuilding.Building_id}, BuildingName : {wordaytopmwebBuilding.BuildingName}";
                validationError.Add(erro);
                return;
            }
        }
        #endregion

        #region [=============== Check Service Alive from PMWeb Service ===============]
        public bool CheckBuildingServiceAlive()
        {
            return _pmwebProvider.CheckBuildingServiceAlive().GetAwaiter().GetResult();
        }

        #endregion

        public string LocationNameMapping(string type)
        {
            var typeVal = string.Empty;

            switch (type)
            {
                case "E":
                    typeVal = "** Campus (E) Medical Exterior **";
                    break;
                case "F":
                    typeVal = "** Campus (F) WUSM Off-Campus **";
                    break;
                case "H":
                    typeVal = "** Campus (H) Danforth Campus **";
                    break;
                case "M":
                    typeVal = "** Campus (M) Medical Campus **";
                    break;
                case "N":
                    typeVal = "** Campus (N) North Campus **";
                    break;
                case "O":
                    typeVal = "** Campus (O) Off-Campus **";
                    break;
                case "S":
                    typeVal = "** Campus (S) South 40 **";
                    break;
                case "T":
                    typeVal = "** Campus (T) Tyson **";
                    break;
                case "U":
                    typeVal = "** Campus (U) South Campus **";
                    break;
                case "W":
                    typeVal = "** Campus (W) West Campus **";
                    break;
                default:
                    typeVal = string.Empty;
                    break;
            }
            return typeVal;
        }

        #region [====================== Get Floor data from PMWeb ==================]
        public FloorInfoViewModel GetFloor(MuleFloorToDRAFloor workdaytopmwebFloor)
        {
            return _pmwebProvider.GetFloorById(workdaytopmwebFloor.Floor_Id).GetAwaiter().GetResult();
        }
        #endregion

        #region [============ Mapping PMWeb Floor data with local model object =============]
        public FloorInfoViewModel PmwebdataMap(MuleFloorToDRAFloor floordata, FloorInfoViewModel floorViewModel)
        {
            var draId = _draTaskOptions.TaskID;

            try
            {
                floorViewModel.BuildingID = floordata.Building_Id;
                floorViewModel.FloorID = floordata.Floor_Id;
                floorViewModel.FloorName = string.IsNullOrEmpty(floordata.FloorName) ? "unspecified" : floordata.FloorName;
                floorViewModel.LocationID = floordata.LocationID;

                return floorViewModel;
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                _logger.LogError($"{draId},{CorrelationId}, Error while Adding records to PMWeb Floor." + message);
                FloorInfoViewModel model = new FloorInfoViewModel();
                return model;
            }
        }

        #endregion

        #region [====================== Add, Update Floor records to PMWeb ==================]
        public async Task ProcessFloorAsync(MuleFloorToDRAFloor wordaytopmwebFloor, List<ValidationError> validationError)
        {
            var draId = _draTaskOptions.TaskID;
            try
            {
                if (!wordaytopmwebFloor.IsValid(ValidationSeverity.Information))
                {
                    wordaytopmwebFloor.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                    wordaytopmwebFloor.Message = "Floor Error: ObjectIdentifier=" + wordaytopmwebFloor.ObjectIdentifier + "Error Messages: " + string.Join(",", wordaytopmwebFloor.Errors.Select(t => t.Message));
                    validationError.AddRange(wordaytopmwebFloor.Errors);
                    return;
                }
                var pmWebFloorObj = GetFloor(wordaytopmwebFloor);

                if (pmWebFloorObj == null)
                {
                    var floorViewModel = new FloorInfoViewModel();
                    floorViewModel.Address1 = "";
                    floorViewModel.Address2 = "";
                    floorViewModel.Barcode = "";
                    floorViewModel.City = "";
                    floorViewModel.Country = "";
                    floorViewModel.Fax = "";
                    floorViewModel.GoogleAddress = "";
                    floorViewModel.LinearBegin = "";
                    floorViewModel.LinearEnd = "";
                    floorViewModel.Phone = "";
                    floorViewModel.Zip = "";
                    floorViewModel.ConditionDate = DateTime.Now;
                    floorViewModel._CreateDate = DateTime.Now;
                    floorViewModel._LastUpdateDate = DateTime.Now;
                    floorViewModel.Status = "Approved";

                    FloorInfoViewModel viewmodel = PmwebdataMap(wordaytopmwebFloor, floorViewModel);
                    var JosnConvert = JsonConvert.SerializeObject(viewmodel);
                    var result = await _pmwebProvider.AddFloorEntriesAsync(viewmodel);

                    if (result?.First().StatusCode == Sucessmessage)
                    {
                        wordaytopmwebFloor.Message = $"Successfully Added Floor, Floor_Id : {wordaytopmwebFloor.Floor_Id}";
                        wordaytopmwebFloor.Status = MulsoftLocationToPMWebStatusEnum.Successful.ToString();
                    }
                    else
                    {
                        wordaytopmwebFloor.Message = "Floor Error: ObjectIdentifier=" + wordaytopmwebFloor.ObjectIdentifier + "Error Messages: On adding " + result?.First().StatusMessage;
                        wordaytopmwebFloor.Status = MulsoftLocationToPMWebStatusEnum.Failed.ToString();
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{draId}, {CorrelationId}, Error while Adding records to PMWeb Floor. Error Messages: On adding, { result?.First().StatusMessage}");
                        erro.Message = "Floor Error: ObjectIdentifier=" + wordaytopmwebFloor.ObjectIdentifier + "Error Messages: On adding, " + result?.First().StatusMessage;
                        erro.ClassName = nameof(MuleFloorToDRAFloor);
                        erro.ObjectIdentifier = $"Floor_Id : {wordaytopmwebFloor.Floor_Id}, FloorName : {wordaytopmwebFloor.FloorName}";
                        validationError.Add(erro);
                        return;
                    }
                }
                else
                {
                    FloorInfoViewModel viewmodel = PmwebdataMap(wordaytopmwebFloor, pmWebFloorObj);
                    var JosnConvert = JsonConvert.SerializeObject(viewmodel);
                    var result = await _pmwebProvider.UpdateFloorEntriesAsync(viewmodel);

                    if (result?.First().StatusCode == Sucessmessage)
                    {
                        wordaytopmwebFloor.Message = $"Successfully Updated Floor, Floor_Id: {wordaytopmwebFloor.Floor_Id}";
                        wordaytopmwebFloor.Status = MulsoftLocationToPMWebStatusEnum.Successful.ToString();
                    }
                    else
                    {
                        wordaytopmwebFloor.Message = "Floor Error: ObjectIdentifier=" + wordaytopmwebFloor.ObjectIdentifier + "Error Messages: On Updating " + result?.First().StatusMessage;
                        wordaytopmwebFloor.Status = MulsoftLocationToPMWebStatusEnum.ValidationFailed.ToString();
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{draId}, {CorrelationId}, Error while Updating records PMWeb Floor. Error Messages: On Updating, { result?.First().StatusMessage}");
                        erro.Message = "Floor Error: ObjectIdentifier=" + wordaytopmwebFloor.ObjectIdentifier + "Error Messages: On Updating " + result?.First().StatusMessage;
                        erro.ClassName = nameof(MuleFloorToDRAFloor);
                        erro.ObjectIdentifier = $"Floor_Id : {wordaytopmwebFloor.Floor_Id}, FloorName : {wordaytopmwebFloor.FloorName}";
                        validationError.Add(erro);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                ValidationError erro = new ValidationError();
                _logger.LogError($"{draId}, {CorrelationId}, Error while Adding/Updating records to PMWeb Floor." + message);
                erro.Message = "Floor Error: ObjectIdentifier=" + wordaytopmwebFloor.ObjectIdentifier + "Error Messages: " + message;
                erro.ClassName = nameof(MuleFloorToDRAFloor);
                erro.ObjectIdentifier = $"Floor_Id : {wordaytopmwebFloor.Floor_Id}, FloorName : {wordaytopmwebFloor.FloorName}";
                validationError.Add(erro);
                return;
            }
        }

        #endregion

        #region [=============== Check Floor Service Alive from PMWeb Service ===============]

        public bool CheckFloorServiceAlive()
        {
            return _pmwebProvider.CheckFloorServiceAlive().GetAwaiter().GetResult();
        }

        #endregion

    }
}









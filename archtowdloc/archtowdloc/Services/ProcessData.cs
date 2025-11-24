using archtowdloc.Models;
using archtowdloc.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using System.Linq;

namespace archtowdloc.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly ILocationManager _locationManager;

        private List<MuleBuildingToDRABulding> buildingResponseVal = new List<MuleBuildingToDRABulding>();
        private List<MuleFloorToDRAFloor> floorResponseVal = new List<MuleFloorToDRAFloor>();
        private List<MuleRoomToDRARoom> roomResponseVal = new List<MuleRoomToDRARoom>();
        private List<MuleRoomToDRARoom> lastRunRoomResponseVal = new List<MuleRoomToDRARoom>();
        private List<MuleRoomToDRARoom> roomResponseDeltaVal = new List<MuleRoomToDRARoom>();


        private readonly IFileOutput<MuleBuildingToDRABulding> _buildingFileOutput;
        private readonly IFileOutput<MuleFloorToDRAFloor> _floorFileOutput;
        private readonly IFileOutput<MuleRoomToDRARoom> _roomFileOutput;

        public ProcessData(ILogger<ProcessData> logger,
                    IOptions<DRATaskOptions> dRATaskOptions,
                    IOptions<DRAFileIOOptions> draFileIOOptions,
                    ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
                    ILocationManager locationManager,
                    IFileOutput<MuleBuildingToDRABulding> buildingFileOutput,
                    IFileOutput<MuleFloorToDRAFloor> floorFileOutput,
                    IFileOutput<MuleRoomToDRARoom> roomFileOutput
                    )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _locationManager = locationManager;
            _buildingFileOutput = buildingFileOutput;
            _floorFileOutput = floorFileOutput;
            _roomFileOutput = roomFileOutput;
        }

        public async Task<int> ExtractAsync(string CorrelationID)
        {
            try
            {
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Begin work");

                _locationManager.CorrelationId = CorrelationID;

                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Get All Buildings Async");
                    // ---- Call to get all Building data ----
                    buildingResponseVal = await _locationManager.GetAllBuildingsAsync();

                    if (buildingResponseVal.Count > 0)
                    {
                    #region [ ===== Floor logic =========]
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Get All Floors Async");
                    floorResponseVal = await _locationManager.GetAllFloorsAsync();
                    #endregion [ ===== Floor logic =========]

                    #region [ ===== Room logic =========]
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Get All Rooms Async");
                    roomResponseVal = await _locationManager.GetAllRoomsAsync();
                    #endregion [ ===== Room logic =========]

                    #region [ ===== Last Run Room logic =========]
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Get All Last Run Rooms");
                    lastRunRoomResponseVal = _locationManager.GetAllLastRunRooms();
                    #endregion [ ===== Room logic =========]

                    #region [ ===== Room Delta logic =========]
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: last run rooms");
                    roomResponseDeltaVal = GetDeltaRooms(lastRunRoomResponseVal, roomResponseVal);
                        #endregion [ ===== Room Delta logic =========]
                    }
                
                

                return 0;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }



        public async Task<bool> SendWarningEmailAsync(string CorrelationID)
        {
            try
            {
                var messages = new List<CustomEmailWarningMessageModel>();

                var warningEmailList = new CustomEmailWarningMessageModel()
                {
                    ID = "1",
                    Level = "Warning",
                    Message = "This is a warning message",
                    WhatToDo = "Please fix the issue"
                };

                messages.Add(warningEmailList);

                await _emailService.SendCustomListAsync(messages);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int TransformData(string CorrelationID)
        {
            try
            {
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int WriteData(string CorrelationID)
        {
            try
            {
                #region [==== Generate valid data flat file for Building =======]
                BuildingFilesave(buildingResponseVal);
                #endregion

                #region [==== Generate valid data flat file for Floor =======]
                if (floorResponseVal.Count() > 0)
                {
                    FloorFilesave(floorResponseVal);
                }
                #endregion

                #region [==== Generate valid data flat file for Delta Rooms =======]
                if (roomResponseDeltaVal.Count() > 0)
                {
                    RoomFilesave(roomResponseDeltaVal);
                    _locationManager.TruncateLastRunRoomData();
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task:Truncated LastRunRoom data");
                    _locationManager.OverwriteLastRunRoomData(roomResponseVal);
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task:Replaced LastRunRoom data");
                }
                #endregion
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        #region privates

        private void BuildingFilesave(List<MuleBuildingToDRABulding> validBuildingData)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                Separator = "|",
                IncludeHeader = true,
                AppendToExistingFile = false,
                OverwriteExistingFile = true

            };
            string outPutPath = _dRAFileIOOptions.OutPutPath;
            string fileOut1 = _dRAFileIOOptions.OutputFile1;
            _buildingFileOutput.SerializeCollectionToTextFile(validBuildingData, outPutPath, fileOut1, fileOptions);

        }

        private void FloorFilesave(List<MuleFloorToDRAFloor> validFloorData)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                Separator = "|",
                IncludeHeader = true,
                AppendToExistingFile = false,
                OverwriteExistingFile = true
            };
            string outPutPath = _dRAFileIOOptions.OutPutPath;
            string fileOut2 = _dRAFileIOOptions.OutputFile2;
            _floorFileOutput.SerializeCollectionToTextFile(validFloorData, outPutPath, fileOut2, fileOptions);

        }
        private void RoomFilesave(List<MuleRoomToDRARoom> validRoomData)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                Separator = "|",
                IncludeHeader = true,
                AppendToExistingFile = false,
                OverwriteExistingFile = true

            };
            string outPutPath = _dRAFileIOOptions.OutPutPath;
            string fileOut3 = _dRAFileIOOptions.OutputFile3;

            _roomFileOutput.SerializeCollectionToTextFile(validRoomData, outPutPath, fileOut3, fileOptions);

        }

        private List<MuleRoomToDRARoom> GetDeltaRooms(List<MuleRoomToDRARoom> lastRunRoomData, List<MuleRoomToDRARoom> currentRunRoomData)
        {
            List<MuleRoomToDRARoom> deltaRooms = currentRunRoomData.Except(lastRunRoomData, new RoomComparer()).ToList();
            return deltaRooms;
        }
        #endregion
    }
}

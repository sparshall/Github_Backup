using wdhrsistoarchpersl.Options;
using EA.Email;
using Microsoft.Extensions.Options;
using EA.Email.Validation;
using System.Text;
using wdhrsistoarchpersl.Data;
using EA.TaskRunner.Exceptions;
using wdhrsistoarchpersl.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace wdhrsistoarchpersl.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        // private readonly IEmailService _emailService;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IMulesoftManager _mulesoftManager;
        private readonly IntDbContext _intDbContext;
        private readonly DestDBContext _destDBContext;
        private int workers = -1;
        private int studenthousing= -1;
        private int athleticteams = -1;
        private int athleticteamsmemberships = -1;
        private int academicsections = -1;
        private int students = -1;

        private List<CustomEmailWarningMessageModel> _errorobjects = new();
        //List<ValidationError> validationError = new List<ValidationError>();

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
                ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
                IMulesoftManager mulesoftManager,
                IntDbContext intDbContext,
                DestDBContext destDBContext

            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _mulesoftManager = mulesoftManager;
            _intDbContext = intDbContext;
            _destDBContext = destDBContext;

        }

        public int Extract(string CorrelationID)
        {
          //  int ObjectCount = 0;
            _errorobjects = new List<CustomEmailWarningMessageModel>();
            _mulesoftManager.CorrelationId = CorrelationID;
            
            try
            {
                var currentDateTimeForLastUpdate = DateTime.UtcNow;
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Worker");
                #region [===== Worker Logic ==========]
                StringBuilder errorMsg = new StringBuilder();
                workers = _mulesoftManager.GetAllWorkersAsync().GetAwaiter().GetResult();

                if (workers < 0)
                {
                    _errorobjects.Add(new CustomEmailWarningMessageModel()
                    {
                        ID = nameof(_mulesoftManager.GetAllWorkersAsync),
                        Message = "Error While getting Workers.",
                        WhatToDo = nameof(_mulesoftManager.GetAllWorkersAsync)
                    });

                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAllWorkersAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished Worker");
                #endregion

                #region [===== Academic Affiliates Logic ==========]

                // remove affliate Scott P 02/20/2024

                //affiliates = _mulesoftManager.GetAcademicAffiliatesAsync().GetAwaiter().GetResult();
                //if (affiliates < 0)
                //{
                //    _errorobjects.Add(new CustomEmailWarningMessageModel()
                //    {
                //        ID = nameof(_mulesoftManager.GetAcademicAffiliatesAsync),
                //        Message = "Error While getting Affiliates.",
                //        WhatToDo = nameof(_mulesoftManager.GetAcademicAffiliatesAsync)
                //    });
                //}

                #endregion

                #region [===== Student Logic ==========]

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Student");

                currentDateTimeForLastUpdate = DateTime.UtcNow;
                students = _mulesoftManager.GetAllStudentsAsync().GetAwaiter().GetResult();
                if (students < 0)
                {
                    _errorobjects.Add(new CustomEmailWarningMessageModel()
                    {
                        ID = nameof(_mulesoftManager.GetAllStudentsAsync),
                        Message = "Error While getting Students.",
                        WhatToDo = nameof(_mulesoftManager.GetAllStudentsAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAllStudentsAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished student");
                #endregion
                #region [===== Student Housing Logic ==========]
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Student Housing");

                currentDateTimeForLastUpdate = DateTime.UtcNow;
                studenthousing = _mulesoftManager.GetStudentHousingAsync().GetAwaiter().GetResult();
                if (studenthousing < 0)
                {
                    _errorobjects.Add(new CustomEmailWarningMessageModel()
                    {
                        ID = nameof(_mulesoftManager.GetStudentHousingAsync),
                        Message = "Error While getting Student Housing.",
                        WhatToDo = nameof(_mulesoftManager.GetStudentHousingAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetStudentHousingAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished Student Housing");
                #endregion
                #region [===== Athletic Teams ==========]
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Athletic Teams");

                currentDateTimeForLastUpdate = DateTime.UtcNow;
                athleticteams= _mulesoftManager.GetAthleticTeamsAsync().GetAwaiter().GetResult();
                if (athleticteams < 0)
                {
                    _errorobjects.Add(new CustomEmailWarningMessageModel()
                    {
                        ID = nameof(_mulesoftManager.GetAthleticTeamsAsync),
                        Message = "Error While getting Athletic Teams.",
                        WhatToDo = nameof(_mulesoftManager.GetAthleticTeamsAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAthleticTeamsAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished Athletic Teams");
                #endregion
                #region [===== Athletic Team Membership ==========]
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Athletic Team Membership");

                currentDateTimeForLastUpdate = DateTime.UtcNow;
                athleticteamsmemberships = _mulesoftManager.GetAthleticTeamMembershipsAsync().GetAwaiter().GetResult();
                if (athleticteamsmemberships < 0)
                {
                    _errorobjects.Add(new CustomEmailWarningMessageModel()
                    {
                        ID = nameof(_mulesoftManager.GetAthleticTeamMembershipsAsync),
                        Message = "Error While getting Athletic Team Memberships.",
                        WhatToDo = nameof(_mulesoftManager.GetAthleticTeamMembershipsAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAthleticTeamMembershipsAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished Athletic Team Membership");
                #endregion
                #region [===== Academic Sections Logic ==========]
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Starting Academic Sections");

                currentDateTimeForLastUpdate = DateTime.UtcNow;
                academicsections = _mulesoftManager.GetAcademicSectionsAsync().GetAwaiter().GetResult();
                if (academicsections < 0)
                {
                    _errorobjects.Add(new CustomEmailWarningMessageModel()
                    {
                        ID = nameof(_mulesoftManager.GetAcademicSectionsAsync),
                        Message = "Error While getting Academic Sections.",
                        WhatToDo = nameof(_mulesoftManager.GetAcademicSectionsAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAcademicSectionsAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Finished Academic Sections");
                #endregion
                return _errorobjects.Count;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public async Task<bool> SendWarningEmail(string CorrelationID)
        {

            #region [======== Check whether all 3 endpoint fail. If yes the fail the Entire DRA or send a warning message =============]
            if (workers < 0 &&  students < 0 && athleticteams <0 && athleticteamsmemberships < 0 && academicsections < 0 && studenthousing < 0)// if all
            {
                 await _emailService.SendCustomListAsync(_errorobjects, "Error Notification for wdhrsistoarchpersl");
                throw new Exception("Error While getting Workers, Students Housing Assignments, Athletic teams and Academic Sections. So DRA work failed");
            }
            else
            {
                #region [==== Sent Invalid data to email =======]
                if (_errorobjects?.Count > 0)
                {
                    _emailService.SendCustomListAsync(_errorobjects).GetAwaiter().GetResult();
                }
                #endregion
            }

            return true;
            #endregion

            //SAVE for any necessary change of email send messages
            //not using this for this dra
            //  try
            //  {
                //var messages = new List<CustomEmailWarningMessageModel>();

                //var warningEmailList = new CustomEmailWarningMessageModel() 
                //    {   ID = "1", 
                //        Level="Warning" , 
                //        Message="This is a warning message",
                //        WhatToDo="Please fix the issue"
                //    };

                //messages.Add(warningEmailList);

                //_emailService.SendCustomListAsync(messages);
            //    return true;
          //  }
          //  catch (System.Exception ex)
          //  {
          //      _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
           //     throw;
          //  }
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
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }


    }
}
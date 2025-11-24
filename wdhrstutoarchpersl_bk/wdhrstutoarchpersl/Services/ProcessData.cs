using wdhrstutoarchpersl.Options;
using EA.Email;
using Microsoft.Extensions.Options;
using EA.Email.Validation;
using System.Text;
using wdhrstutoarchpersl.Data;
using EA.TaskRunner.Exceptions;

namespace wdhrstutoarchpersl.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IEmailService _emailService;
        private readonly IMulesoftManager _mulesoftManager;
        private readonly IntDbContext _intDbContext;
        private int workers = -1;
        private int affiliates = -1;
        private int studenthousing = -1;
        private int students = -1;
        List<ValidationError> validationError = new List<ValidationError>();

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
                IEmailService emailService,
                IMulesoftManager mulesoftManager,
                IntDbContext intDbContext

            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _mulesoftManager = mulesoftManager;
            _intDbContext = intDbContext;

        }

        public int ExtractWorker(string CorrelationID)
        {
            _mulesoftManager.CorrelationId = CorrelationID;
            try
            {
                var currentDateTimeForLastUpdate = DateTime.UtcNow;
                #region [===== Worker Logic ==========]
                StringBuilder errorMsg = new StringBuilder();
                workers = _mulesoftManager.GetAllWorkersAsync().GetAwaiter().GetResult();

                if (workers < 0)
                {
                    validationError.Add(new ValidationError
                    {
                        ClassName = nameof(_mulesoftManager.GetAllWorkersAsync),
                        Message = "Error While getting Workers.",
                        ObjectIdentifier = nameof(_mulesoftManager.GetAllWorkersAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAllWorkersAsync), currentDateTimeForLastUpdate);
                    #endregion
                }
                #endregion

                #region [===== Academic Affiliates Logic ==========]

                affiliates = _mulesoftManager.GetAcademicAffiliatesAsync().GetAwaiter().GetResult();
                if (affiliates < 0)
                {
                    validationError.Add(new ValidationError
                    {
                        ClassName = nameof(_mulesoftManager.GetAcademicAffiliatesAsync),
                        Message = "Error While getting Affiliates.",
                        ObjectIdentifier = nameof(_mulesoftManager.GetAcademicAffiliatesAsync)
                    });
                }

                #endregion

                return validationError.Count;

            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
       public int ExtractStudent(string CorrelationID)
        {
           _mulesoftManager.CorrelationId = CorrelationID;

            try
            {
                var currentDateTimeForLastUpdate = DateTime.UtcNow; 

                #region [===== Student Logic ==========]                
                currentDateTimeForLastUpdate = DateTime.UtcNow;
                students = _mulesoftManager.GetAllStudentsAsync().GetAwaiter().GetResult();
                if (students < 0)
                {
                    validationError.Add(new ValidationError
                    {
                        ClassName = nameof(_mulesoftManager.GetAllStudentsAsync),
                        Message = "Error While getting Students.",
                        ObjectIdentifier = nameof(_mulesoftManager.GetAllStudentsAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetAllStudentsAsync), currentDateTimeForLastUpdate);
                    #endregion
                }

                #endregion

                #region [===== housing assignment Logic ==========]


                currentDateTimeForLastUpdate = DateTime.UtcNow;
                studenthousing = _mulesoftManager.GetStudentHousingAsync().GetAwaiter().GetResult();
                if (students < 0)
                {
                    validationError.Add(new ValidationError
                    {
                        ClassName = nameof(_mulesoftManager.GetStudentHousingAsync),
                        Message = "Error While getting Students.",
                        ObjectIdentifier = nameof(_mulesoftManager.GetStudentHousingAsync)
                    });
                }
                else
                {
                    #region [====== Add Record to EndpointRunDate table ======]
                    _intDbContext.AddLastRunDate(CorrelationID, nameof(_mulesoftManager.GetStudentHousingAsync), currentDateTimeForLastUpdate);
                    #endregion
                }

                #endregion

                return validationError.Count;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public bool SendWarningEmail(string CorrelationID)
        {

            #region [======== Check whether all 3 endpoint fail. If yes the fail the Entire DRA or send a warning message =============]
            if (workers < 0 && affiliates < 0 && students < 0)// if all
            {
                _emailService.SendMessageAsync(validationError, "Error Notification for wdhrstutoarchpersl");
                throw new Exception("Error While getting Workers, Affiliates and Students. So DRA work failed");
            }
            else
            {
                #region [==== Sent Invalid data to email =======]
                if (validationError.Count > 0)
                {
                    _emailService.SendMessageAsync(validationError).GetAwaiter().GetResult();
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
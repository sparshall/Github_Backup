using wdstufinholdtobmhub.Models;
using wdstufinholdtobmhub.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using wdstufinholdtobmhub.Data;

namespace wdstufinholdtobmhub.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;       
        private readonly IntDbContext _intDbContext;       
        private readonly DestDbContext _destDbContext;      
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;        
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IFileInput<FileInputModel> _fileInput;     
        private readonly IFileImportService _fileImportService;
        private readonly List<CustomEmailWarningMessageModel> _errorobjects = new();

        int _processedCount = 0;

        public ProcessData(ILogger<ProcessData> logger,            
            IntDbContext intDbContext,
            DestDbContext destDbContext,       
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            IFileImportService fileImportService,
            IFileInput<FileInputModel> fileInput         
            )
        {
            _logger = logger;
            _intDbContext = intDbContext;
            _destDbContext = destDbContext;  
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value; 
            _fileImportService = fileImportService;
            _emailService = emailService;
            _fileInput = fileInput;  
        }

        public int Extract(string CorrelationID)
        {
            int saved = -1;

            try
            {
                var fileInput = _fileInput.TryDeserializeTextFileToCollection(
                                 _dRAFileIOOptions.InputPath,
                                 _dRAFileIOOptions.InputFile,
                                 out IList<string> errors,
                                 "|", false, true);

   

                if (fileInput is null)
                { throw new ArgumentNullException($"{nameof(fileInput)}"); }

                else if (fileInput.Any())
                {
                    if (errors.Any())
                    {
                        _logger.LogWarning($"{_draTaskOptions.TaskID}, {CorrelationID}: Financial records from psv, contains corrupt data.", errors);
                        SendWarningEmail(CorrelationID);
                    }

                }

               

                _intDbContext.Truncate<FileInputModel>();
                if (fileInput.Count() > 1)
                {
                    _intDbContext.FileInputModels.AddRange(fileInput);
                    _processedCount = _intDbContext.SaveChanges();
                }
                else  if(fileInput.Count()  == 1)
                {
                    _logger.LogWarning($"{_draTaskOptions.TaskID}, {CorrelationID}: Input file is empty except header row");
                    SendWarningEmail(CorrelationID);
                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
            return saved;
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
        public async Task<List<CustomEmailWarningMessageModel>> WriteDataAsync(string CorrelationID)
        {
            try
            {

                var messages = new List<CustomEmailWarningMessageModel>();
                var fileimportServiceModels = await _fileImportService.TransferDataDestinationDbAsync();
               //   Task.Wait(fileimportServiceTask);
                messages.AddRange(fileimportServiceModels);

                return messages;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
        public bool SendWarningEmail(string CorrelationID)
        {
            try
            {
                if (_errorobjects?.Count > 0)
                    _emailService.SendCustomListAsync(_errorobjects);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public bool SendWarningEmail(string CorrelationID, List<CustomEmailWarningMessageModel> messages)
        {
            // no messages, no send...
            if (messages?.Count == 0) return false;
            try
            {
                _emailService.SendCustomListAsync(messages);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
    }
}
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using wdstutobmhubccureathdoor.Data;
using wdstutobmhubccureathdoor.Models;
using wdstutobmhubccureathdoor.Options;

namespace wdstutobmhubccureathdoor.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly IntDbContext _intDbContext;
        private readonly PeopleDbContext _peopleDbContext;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IFileInput<FileInputModel> _fileInput;
        private readonly List<CustomEmailWarningMessageModel> _errorobjects = new();

        int _processedCount = 0;

        public ProcessData(ILogger<ProcessData> logger,
            IntDbContext intDbContext,
            PeopleDbContext peopleDbContext,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            IFileInput<FileInputModel> fileInput
            )
        {
            _logger = logger;
            _intDbContext = intDbContext;
            _peopleDbContext = peopleDbContext;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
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



                _intDbContext.Truncate<AthleticTeamMembershipModel>();
                _intDbContext.AthleticTeamMembershipModels.AddRange(fileInput.Select(x => new AthleticTeamMembershipModel(x)));
                _processedCount = _intDbContext.SaveChanges();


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

                //  truncate target table
                await _peopleDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.pdht_athletic_team_membership");

                await _peopleDbContext.AddRangeAsync(_intDbContext.AthleticTeamMembershipModels);

                await _peopleDbContext.SaveChangesAsync();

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

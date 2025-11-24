using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using EA.Email;
using EA.FileIO;
using wdstuinforpttopfinthub.Data;
using wdstuinforpttopfinthub.Models;
using wdstuinforpttopfinthub.Options;

namespace wdstuinforpttopfinthub.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ISimpleMapper _simpleMapper;
        private readonly IntDbContext _intDbContext;
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IFileInput<FileInputItem> _fileInSvc;
        private readonly SunrisePowerFaidsDbContext _sunrisePowerFaidsDbContext;
        private readonly ICommonTypedMapper<FileInputItem, IntDbOutputItem> _intMapper;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly ICommonTypedMapper<FileOutputItem, SunrisePowerFaidsOutputItem> _sunriseMapper;

        public ProcessData(
            ISimpleMapper simpleMapper,
            IntDbContext intDbContext,
            ILogger<ProcessData> logger,
            IFileInput<FileInputItem> fileInSvc,
            IOptions<DRATaskOptions> dRATaskOptions,
            IOptions<DRAFileIOOptions> draFileIOOptions,
            SunrisePowerFaidsDbContext sunrisePowerFaidsDbContext,
            ICommonTypedMapper<FileInputItem, IntDbOutputItem> intMapper,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            ICommonTypedMapper<FileOutputItem, SunrisePowerFaidsOutputItem> sunriseMapper
            ) {
            _logger = logger;
            _intMapper = intMapper;
            _fileInSvc = fileInSvc;
            _intDbContext = intDbContext;
            _emailService = emailService;
            _simpleMapper = simpleMapper;
            _sunriseMapper = sunriseMapper;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _sunrisePowerFaidsDbContext = sunrisePowerFaidsDbContext;
        }
        public DbSet<IntDbInputItem> DbImportData { get; set; }

        public int Extract(string CorrelationID)
        {
            int saved = -1;

            try
            {
                var fileInputs = _fileInSvc.TryDeserializeTextFileToCollection(
                                 _dRAFileIOOptions.InputPath,
                                 _dRAFileIOOptions.InputFile,
                                 out IList<string> errors,
                                 "|", false, true);


                if (fileInputs is null)
                    throw new ArgumentNullException($"{nameof(fileInputs)}");

                _intDbContext.TruncateTable<SourceError>();
                _intDbContext.TruncateTable<IntDbInputItem>();

                saved = 0
                    + _intDbContext.SaveRange(errors.Select(err => new SourceError { Value = err }))
                    + _intDbContext.SaveRange(fileInputs.Select(fileInput => _simpleMapper.Map<FileInputItem, IntDbInputItem>(fileInput)));

            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
            return saved;
        }

        public bool SendWarningEmail(string CorrelationID)
        {
            bool success = true;
            try
            {
                var messages = _intDbContext.SourceErrors.Select(err
                    => new CustomEmailWarningMessageModel
                    {
                        ID = $"{err.ID}",
                        Message = err.Value
                    }).ToList();

                _emailService.SendCustomListAsync(messages);
                success = true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                success = false;
                throw;
            }
            return success;
        }

        public int TransformData(string CorrelationID)
        {
            int saved = 0;
            try
            {
                _intDbContext.TruncateTable<IntDbOutputItem>();

                var batcher = Batch.For(_intDbContext.DbInputItems.AsEnumerable());

                while (batcher.TryGetNextBatch(out var batch))
                {
                    var responses = batch
                        .Select(i => MapItem(i))
                        .ToList();
                    var items = responses
                        .Where(i => i.Succeeded)
                        .Select(i => i.Value!)
                        .ToList();
                    var errors = responses
                        .Where(i => i.Failed)
                        .Select(i => i.Error!)
                        .Select(i => new SourceError() { Value = i.Message })
                        .ToList();

                    _intDbContext.AddRange(errors);
                    _intDbContext.AddRange(items);

                    saved += _intDbContext.SaveChanges();
                };

                IResponse<IntDbOutputItem> MapItem (IntDbInputItem item) 
                {
                    try
                    {
                        if (string.IsNullOrEmpty(item.UniversalID))
                        {
                            throw new ArgumentNullException($"StudentID: '{item.StudentID}', UniversalID is null or empty.");
                        }

                        if (string.IsNullOrEmpty(item.StudentID))
                        {
                            item.StudentID = String.Empty; 
                        }

                        var mappedItem = _intMapper.Map(item);
                        mappedItem.MaintenanceDate = DateTime.Now;

                        return Response<IntDbOutputItem>.Ok(mappedItem);

                    }
                    catch (Exception ex)
                    {
                        return Response<IntDbOutputItem>.Bad(ex);
                    }

                }

            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
            return saved;
        }
        public int WriteData(string CorrelationID)
        {
            int saved = 0;
            try
            {
                _sunrisePowerFaidsDbContext.TruncateTable<SunrisePowerFaidsOutputItem>();

                var batcher = Batch.For(_intDbContext.DbOutputItems.AsEnumerable());

                while (batcher.TryGetNextBatch(out var batch))
                {
                    var items = batch.Select(fileOutItem => _sunriseMapper.Map(fileOutItem)).ToList();
                    _sunrisePowerFaidsDbContext.AddRange(items);
                    saved += _sunrisePowerFaidsDbContext.SaveChanges();
                };

            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                  throw;
            }

            return saved;

        }
    }

}
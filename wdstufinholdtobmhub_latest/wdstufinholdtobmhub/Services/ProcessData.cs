using wdstufinholdtobmhub.Models;
using wdstufinholdtobmhub.Options;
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
        private readonly IFileInput<FileInputModel> _fileInput;     

        public ProcessData(ILogger<ProcessData> logger,            
            IntDbContext intDbContext,
            DestDbContext destDbContext,       
            IOptions<DRATaskOptions> dRATaskOptions,
            IOptions<DRAFileIOOptions> draFileIOOptions,
            IFileInput<FileInputModel> fileInput         
            )
        {
            _logger = logger;
            _intDbContext = intDbContext;
            _destDbContext = destDbContext;  
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value; 
            _fileInput = fileInput;  
        }

        public async Task<int> ExtractAsync(string CorrelationID)
        {
            try
            {
                var fileInput = _fileInput.TryDeserializeTextFileToCollection(
                                 _dRAFileIOOptions.InputPath,
                                 _dRAFileIOOptions.InputFile,
                                 out IList<string> errors,
                                 "|", false, true);

                if (fileInput is null)
                    throw new Exception($"Unable to read input file ({_dRAFileIOOptions.InputPath}; {_dRAFileIOOptions.InputFile})");

                if (errors.Any())
                {
                    foreach( var error in errors )
                        _logger.LogWarning($"{_draTaskOptions.TaskID}, {CorrelationID}: Financial records from psv, contains corrupt data; error was '{error}'; ");
                    throw new Exception($"input file format in error; ({_dRAFileIOOptions.InputPath}; {_dRAFileIOOptions.InputFile})");
                }

                _intDbContext.Truncate<FileInputModel>();
                var processedCount = 0;

                if (fileInput.Skip(1).Any())
                {
                    await _intDbContext.FileInputModels.AddRangeAsync(fileInput);
                    processedCount = await _intDbContext.SaveChangesAsync();
                    
                }
                else
                {
                    _logger.LogWarning($"{_draTaskOptions.TaskID}, {CorrelationID}: Input file is empty except header row");
                    processedCount = 1;
                }
             
                return processedCount;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public async Task<int> WriteDataAsync(string CorrelationID)
        {
            try
            {
                //  truncate target table
                await _destDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.atrmt_student_financial_holds");

                //   retrieve each row from source and insert into target
                foreach (var fileImportData in _intDbContext.FileInputModels)
                    await _destDbContext.DestDBModels.AddAsync(new DestDBModel(fileImportData));

                // save results
                await _destDbContext.SaveChangesAsync();
                return _intDbContext.FileInputModels.Count();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
    }
}
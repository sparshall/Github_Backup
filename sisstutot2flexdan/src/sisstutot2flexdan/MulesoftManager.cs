using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using sisstutot2flexdan.Data;
using sisstutot2flexdan.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan
{
    public interface IMulesoftManager
    {
        Task<int> GetAllStudentsAsync(StudentRequestOptions options);
        int GetAllStudents(StudentRequestOptions options);
        StudentRequestOptions BuildStudentRequestOptions(string CorrelationId);
        string CorrelationId { get; set; }
    }

    public class MulesoftManager : IMulesoftManager
    {
        private readonly IntDBContext _dbcontext;
        private readonly ILogger<MulesoftManager> _logger;
        private readonly IStudentProvider _studentProvider;
        private readonly DRATaskOptions _draTaskOptions;
        public string CorrelationId { get; set; }

        public MulesoftManager(IntDBContext dbcontext, ILogger<MulesoftManager> logger, DRATaskOptions draTaskOptions, IStudentProvider studentProvider)
        {
            _dbcontext = dbcontext;
            _logger = logger;
            _draTaskOptions = draTaskOptions;
            _studentProvider = studentProvider;
        }

        public StudentRequestOptions BuildStudentRequestOptions(string CorrelationId)
        {
            var batchSize = 3000;
            return new StudentRequestOptions
            {
                Count = batchSize,
                IncludeSimpleStudentData = false
            };
        }

        public async Task<int> GetAllStudentsAsync(StudentRequestOptions options)
        {
            try
            {
                _studentProvider.SetCorrelationId(CorrelationId);
                var response = await _studentProvider.GetStudentsAsync(options, _dbcontext);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error was encountered retrieving Students {ex.Message}");
                throw;
            }
        }

        public int GetAllStudents(StudentRequestOptions options)
        {
            try
            {
                _studentProvider.SetCorrelationId(CorrelationId);
                var response = _studentProvider.GetStudentsAsync(options, _dbcontext).GetAwaiter().GetResult();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error was encountered retrieving Students {ex.Message}");
                return -1;
            }
        }
    }
}

using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using Microsoft.Extensions.Logging;
using sisstutot2flexdan.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan
{
    public interface IStudentManager
    {
        StudentRequestOptions BuildStudentRequestOptions(DateTimeOffset? deltaFrom, DateTimeOffset? deltaTo, int batchSize);
        Task<int> GetStudentsAsync(StudentRequestOptions options, string correlationId);
    }

    public class StudentManager : IStudentManager
    {
        private readonly IStudentProvider _studentProvider;
        private readonly ILogger<StudentManager> _logger;
        private readonly IntDBContext _dbContext;
        public StudentManager(IStudentProvider studentProvider, ILogger<StudentManager> logger, IntDBContext dbContext)
        {
            _studentProvider = studentProvider;
            _logger = logger;
            _dbContext = dbContext;
        }
        public StudentRequestOptions BuildStudentRequestOptions(DateTimeOffset? deltaFrom, DateTimeOffset? deltaTo, int batchSize)
        {
            return new StudentRequestOptions
            {
                DeltaFrom = deltaFrom.HasValue ? deltaFrom: null,
                DeltaTo = deltaFrom.HasValue ? deltaTo : null,
                Count = batchSize>0?batchSize:1000,
            };
        }
        public async Task<int> GetStudentsAsync(StudentRequestOptions options, string correlationId)
        {
            try
            {
                _studentProvider.SetCorrelationId(correlationId);
                return await _studentProvider.GetStudentsAsync(options, _dbContext);
            }
            catch (Exception ex)
            {
                _logger.LogError($"There was a problem retrieving students {ex.Message} ");
                return -1;
            }
        }
    }
}

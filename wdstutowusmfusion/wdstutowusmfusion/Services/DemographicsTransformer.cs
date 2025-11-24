using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;
using wdstutowusmfusion.Queries;
using wdstutowusmfusion.Services.Interfaces;
using EA.Mulesoft.Models.Domain;
using Microsoft.Extensions.Options;

namespace wdstutowusmfusion.Services
{
    public class DemographicsTransformer : IDemographicsTransformer
    {
        public List<WarningMessage> Warnings = new List<WarningMessage>();

        private readonly ILogger<DemographicsTransformer> _logger;
        private readonly DRAFileIOOptions _fileOptions;

        private readonly IntDbContext _intDbContext;

        private readonly IStudentQuery _studentQuery;

        private readonly IDemographicsRowBuilder _rowBuilder;

        private readonly string _taskId;

        public DemographicsTransformer(
            ILogger<DemographicsTransformer> logger,
            IOptions<DRAFileIOOptions> fileOptions,
            IOptions<DRATaskOptions> taskOptions,

            IntDbContext intDbContext,

            IStudentQuery studentQuery,
            IDemographicsRowBuilder rowBuilder)
        {
            _logger = logger;
            _fileOptions = fileOptions.Value;

            _intDbContext = intDbContext;

            _studentQuery = studentQuery;

            _rowBuilder = rowBuilder;

            _taskId = taskOptions?.Value?.TaskID;
        }

        public async Task<IEnumerable<WarningMessage>> Transform(string correlationId)
        {
            int skip = 0;

            while (await _studentQuery.HasAny(skip))
            {
                var personBatch = await _studentQuery.Get(skip, take: _fileOptions.PageSize);

                await ProcessBatch(personBatch);

                skip += _fileOptions.PageSize;
            }

            return Warnings;
        }

        async Task ProcessBatch(IEnumerable<StudentV2> studentBatch)
        {
            foreach (var student in studentBatch)
            {
                try
                {
                    var row = _rowBuilder.Build(student);

                    _intDbContext.DemographicRows.Add(row);
                }
                catch (Exception ex)
                {
                    Warnings.Add(RowBuildWarning(student, ex));
                }
            }

            await _intDbContext.SaveChangesAsync();
        }

        private static WarningMessage RowBuildWarning(StudentV2 student, Exception ex)
        {
            return new WarningMessage()
            {
                Level = "Row Build Failure",
                UniversalID = student?.UniversalId ?? "Unknown",
                Message = $"Failed to generate demographics row for Student: {ex.Message}",
                WhatToDo = "Validate the StudentV2 record and re-run the DRA if changes are made"
            };
        }
    }
}

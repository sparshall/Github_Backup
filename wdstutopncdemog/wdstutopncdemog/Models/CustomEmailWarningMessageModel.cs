using EA.FileIO.Attributes;
using System.ComponentModel;

namespace wdstutopncdemog.Models;

public class CustomEmailWarningMessageModel
{
    [ColumnOrder(0)]
    [DisplayName("StudentId")]
    public string StudentId { get; set; } = string.Empty;

    [ColumnOrder(1)]
    [DisplayName("Error")]
    public string Error { get; set; } = string.Empty;

    [ColumnOrder(2)]
    [DisplayName("Level")]
    public string Level { get; set; } = "Warning";

    [ColumnOrder(3)]
    [DisplayName("Fix")]
    public string WhatToDo { get; set; } = "Please address the issue and re-run the DRA so that this student will be included in the output demographics file";

    public CustomEmailWarningMessageModel() { }
    CustomEmailWarningMessageModel(TranslationExceptionLog log)
    {
        StudentId = log.StudentId;
        Error = $"{log.CorrelationId}, Error generating StudentDemographicsRow for student: {log?.Error}";
    }

    public static CustomEmailWarningMessageModel FromLog(TranslationExceptionLog log)
        => new CustomEmailWarningMessageModel(log);

}
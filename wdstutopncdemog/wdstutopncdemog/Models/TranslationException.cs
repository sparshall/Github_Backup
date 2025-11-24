using System.ComponentModel.DataAnnotations.Schema;

namespace wdstutopncdemog.Models;

public class TranslationException : Exception
{
    public TranslationExceptionLog Log { get; set; }

    public TranslationException(string studentId, string correlationId, Exception? innerException = null, string? message = null) : base(message, innerException)
    {
        Log = new TranslationExceptionLog()
        {
            StudentId = studentId ?? "Student Id not available",
            CorrelationId = correlationId ?? "Correlation Id not available",
            Error = innerException?.ToString() ?? "No inner exception available"
        };
    }
}

public class TranslationExceptionLog : FilteredStudentDataBase
{
    public string? Error { get; set; } = string.Empty;
    public string? CorrelationId { get; set; } = string.Empty;
}

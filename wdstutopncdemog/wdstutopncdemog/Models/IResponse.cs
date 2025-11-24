namespace wdstutopncdemog.Models;


public abstract class FileOutResponse 
{
    public TranslationException? Error { get; set; }
    public StudentDemographicsRow? Row { get; set; }

    public bool Succeeded => Error is null;
}

public class ErrorResponse: FileOutResponse
{
    public ErrorResponse(TranslationException error)
    {
        Error = error;
    }
    
}

public class SuccessResponse: FileOutResponse 
{
    public SuccessResponse(StudentDemographicsRow value)
    {
        Row = value;
    }
}
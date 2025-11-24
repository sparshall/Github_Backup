using wdstutowusmfusion.Models;

namespace wdstutowusmfusion.Services.Interfaces
{
    public interface IDemographicsTransformer
    {
        Task<IEnumerable<WarningMessage>> Transform(string correlationId);
    }
}
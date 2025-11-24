using wdstutopncdemog.Models;

namespace wdstutopncdemog.Services.Translators
{
    public interface IStudentDemographicsTranslationFactory
    {
        public Task<IEnumerable<ErrorResponse>> Translate(string correlationId);
    }
}

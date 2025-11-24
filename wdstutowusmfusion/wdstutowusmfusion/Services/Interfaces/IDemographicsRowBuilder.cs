using wdstutowusmfusion.Models;
using EA.Mulesoft.Models.Domain;

namespace wdstutowusmfusion.Services.Interfaces
{
    public interface IDemographicsRowBuilder
    {
        DemographicRow Build(StudentV2? student);
    }
}

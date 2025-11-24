using EA.Email.Validation;
using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using wdwrktowusmprk.Data;
using wdwrktowusmprk.Models;
using wdwrktowusmprk.Options;
using EA.FileIO;

namespace wdwrktowusmprk.Services
{
    public interface IMulesoftManager
    {
        Task<int> GetAllWorkersAsync(List<ValidationError> validationError, DateTimeOffset? LastRunDatetime);
        string? CorrelationId { set; get; } 
    }
}

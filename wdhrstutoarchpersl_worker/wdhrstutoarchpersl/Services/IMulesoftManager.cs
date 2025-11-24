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
using wdhrstutoarchpersl.Data;
using wdhrstutoarchpersl.Models;
using wdhrstutoarchpersl.Options;
using EA.FileIO;

namespace wdhrstutoarchpersl.Services
{
    public interface IMulesoftManager
    {


        Task<int> GetAllWorkersAsync();

        Task<int> GetAllStudentsAsync();

        Task<int> GetAcademicAffiliatesAsync();

        string? CorrelationId { set; get; } 
    }
}

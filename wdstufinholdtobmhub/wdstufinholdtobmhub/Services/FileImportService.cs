
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.Extensions.Options;
using System.Data;
using wdstufinholdtobmhub.Data;
using wdstufinholdtobmhub.Models;
using wdstufinholdtobmhub.Options;

namespace wdstufinholdtobmhub.Services
{
    public class FileImportService : IFileImportService
    {
        private readonly IntDbContext _intDbContext;
        private readonly DestDbContext _destDbContext;
        private readonly DRATaskOptions _dRATaskOptions;
        


        public FileImportService(
            IntDbContext intDbContext,
           DestDbContext destDbContext,
            IOptions<DRATaskOptions> dRATaskOptions
            
            )
        {
            _intDbContext = intDbContext;
            _destDbContext = destDbContext;
            _dRATaskOptions = dRATaskOptions.Value;
           
        }

        public async Task<List<CustomEmailWarningMessageModel>> TransferDataDestinationDbAsync()
        {
            //  truncate target table
            await _destDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.atrmt_student_financial_holds");

            //   retrieve each row from source and insert into target
            foreach (var fileImportData in _intDbContext.FileInputModels)
            {   
                // add to context and save               
                await _destDbContext.DestDBModels.AddAsync(new DestDBModel(fileImportData));
            }
            await _destDbContext.SaveChangesAsync();
                        // validate
            return new List<CustomEmailWarningMessageModel>();
        }

    }
}


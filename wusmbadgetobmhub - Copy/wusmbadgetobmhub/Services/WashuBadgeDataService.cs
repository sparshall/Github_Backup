
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.Extensions.Options;
using System.Data;
using wusmbadgetobmhub.Data;
using wusmbadgetobmhub.Models;
using wusmbadgetobmhub.Options;

namespace wusmbadgetobmhub.Services
{
    public class WashuBadgeDataService : IWashuBadgeDataService
    {
        private readonly SrcDbContext _srcDbContext;
        private readonly DestDbContext _destDbContext;
        private readonly IntDbContext _intDbContext;
        private readonly DRATaskOptions _dRATaskOptions;
        


        public WashuBadgeDataService(
            SrcDbContext srcDbContext,
           DestDbContext destDbContext, 
           IntDbContext intDbContext,
            IOptions<DRATaskOptions> dRATaskOptions
            
            )
        {
            _srcDbContext = srcDbContext;
            _destDbContext = destDbContext; 
            _intDbContext = intDbContext;
            _dRATaskOptions = dRATaskOptions.Value;
           
        }

        public async Task<List<CustomEmailWarningMessageModel>> TransferDataDestinationDbAsync()
        {
            int count = 0;

            var destDbContext = _destDbContext.NewContext();
            await destDbContext.Database.OpenConnectionAsync();

            try
            {
                //  truncate target table
                await destDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_medicalbadgeimportstaging");

                //   retrieve each row from source and insert into target
                foreach (var intImportData in _intDbContext.IntDBModels)
                {
                    // add to context and save               
                    await destDbContext.AddAsync(intImportData);
                    count++;
                    if (count % _dRATaskOptions.OutputBatchSize == 0)
                    {
                        await destDbContext.SaveChangesAsync();
                        await destDbContext.Database.CloseConnectionAsync();
                        await destDbContext.DisposeAsync();
                        destDbContext = _destDbContext.NewContext();
                        await destDbContext.Database.OpenConnectionAsync();
                    }
                }
                await destDbContext.SaveChangesAsync();
            }
            finally
            {
                //await destDbContext.Database.CloseConnectionAsync();
                //await destDbContext.DisposeAsync();
            }
                // validate
            return new List<CustomEmailWarningMessageModel>();
        }

        public async Task<List<CustomEmailWarningMessageModel>> TransferDataIntDbAsync()
        {
            int count = 0;
            //  truncate target table

            var intDbContext = _intDbContext.NewContext();
            await intDbContext.Database.OpenConnectionAsync();
            _srcDbContext.NewContext();
            await _srcDbContext.Database.OpenConnectionAsync();
            try
            {

                await intDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.v_Washu_Badge_Data");

                //   retrieve each row from source and insert into target
                foreach (var srcImportData in _srcDbContext.Washu_Badge_Data)
                {
                    // add to context and save               
                    await intDbContext.AddAsync(srcImportData);
                    count++;
                    if (count % _dRATaskOptions.InputBatchSize == 0)
                    {
                        await intDbContext.SaveChangesAsync();
                        await intDbContext.Database.CloseConnectionAsync();
                        await intDbContext.DisposeAsync();
                        intDbContext = _intDbContext.NewContext();
                        await intDbContext.Database.OpenConnectionAsync();
                    }
                }
                await intDbContext.SaveChangesAsync();
            }
            finally
            {
                //await intDbContext.Database.CloseConnectionAsync();
                //await intDbContext.DisposeAsync();
                //await _srcDbContext.Database.CloseConnectionAsync();
                //await _srcDbContext.DisposeAsync();

            }
                
                // validate
            return new List<CustomEmailWarningMessageModel>();
        }

    }
}


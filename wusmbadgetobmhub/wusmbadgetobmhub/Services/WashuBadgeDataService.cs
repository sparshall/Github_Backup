
using Microsoft.AspNetCore.Mvc.Formatters;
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
        private readonly LenelDbContext _lenelDbContext;
        private readonly BadgeMasterDbContext _badgemasterDbContext;
        private readonly IntDbContext _intDbContext;
        private readonly DRATaskOptions _dRATaskOptions;
        


        public WashuBadgeDataService(
            LenelDbContext LenelDbContext,
           BadgeMasterDbContext badgemasterDbContext, 
           IntDbContext intDbContext,
            IOptions<DRATaskOptions> dRATaskOptions
            
            )
        {
            _lenelDbContext = LenelDbContext;
            _badgemasterDbContext = badgemasterDbContext; 
            _intDbContext = intDbContext;
            _dRATaskOptions = dRATaskOptions.Value;
           
        }

        public async Task<int> TransferDataIntoIntDbAsync()
        {
            int count = 0;
            int tcount = 0;
            var intDbContext = _intDbContext.NewContext();
            await intDbContext.Database.OpenConnectionAsync();
            var LenelDbContext = _lenelDbContext.NewContext();
            await LenelDbContext.Database.OpenConnectionAsync();

            try
            {

                await intDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.Washu_Badge_Data");

                
                await foreach (var LenelImportData in RetrieveWashuBadgeDataAsync())
                {
                           
                    await intDbContext.AddAsync(new IntDBModel(LenelImportData));
                    count++;
                    tcount++;
                    if (count >  _dRATaskOptions.InputBatchSize )
                    {
                        await intDbContext.SaveChangesAsync();
                        await intDbContext.Database.CloseConnectionAsync();
                        await intDbContext.DisposeAsync();
                        intDbContext = _intDbContext.NewContext();
                        await intDbContext.Database.OpenConnectionAsync();
                        count = 0;
                    }
                }
                await intDbContext.SaveChangesAsync();
            }
            finally
            {
                await intDbContext.Database.CloseConnectionAsync();
                await intDbContext.DisposeAsync();
                await LenelDbContext.Database.CloseConnectionAsync();
                await LenelDbContext.DisposeAsync();

            }
                
               
            return tcount;
        }
      // added retrieve data by query
      // Scott Parshall
      // 01/23/2025
        private async IAsyncEnumerable<WusmBadgeDataModel> RetrieveWashuBadgeDataAsync()
        {
            var lenelDbContext = _lenelDbContext.NewContext();
            await lenelDbContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                long lastBadgeNumber  = -1;
                while (continuePaging)
                {
                    var query = lenelDbContext.WusmBadgeData
                        .FromSqlRaw<WusmBadgeDataModel>(
                            string.Format(
                                @"SELECT Top {0}
                                [BADGE_NUMBER]
                                , [EMPLOYEE_ID]
                                , [STUDENT_ID]
                                 , [last_name]
                                , [first_name]
                                , [ISSUE_CODE]
                                 , [enabled]
                                 , [LAST_CHANGED]
                             FROM[LENEL].[Accesscontrol].[dbo].[v_WASHU_BADGE_DATA] with (NOLOCK)
                             where BADGE_NUMBER > {1}
                             order by Badge_Number",
                            _dRATaskOptions.InputBatchSize,
                            lastBadgeNumber))
                        .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        lastBadgeNumber = result.Badge_Number;
                        yield return result;
                    }
                    // continue if we *might* have more
                    continuePaging = (count >= _dRATaskOptions.InputBatchSize);
                }
            }
            finally
            {
                await lenelDbContext.Database.CloseConnectionAsync();
                await lenelDbContext.DisposeAsync();
            }
        }
        public async Task<int> TransferDataIntoBadgeMasterDbAsync()
        {
            int count = 0;
            int tcount = 0;
            var intDbContext = _intDbContext.NewContext();
            await intDbContext.Database.OpenConnectionAsync();
            var badgemasterDbContext = _badgemasterDbContext.NewContext();
            await badgemasterDbContext.Database.OpenConnectionAsync();

            try
            {

                await badgemasterDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_medicalbadgeimportstaging");


                foreach (var intImportData in _intDbContext.IntDBModels)
                {
                    await badgemasterDbContext.AddAsync(new MedicalBadgeImportStagingModel(intImportData));
                    count++;
                    tcount++;
                    if (count > _dRATaskOptions.OutputBatchSize)
                    {
                        await badgemasterDbContext.SaveChangesAsync();
                        await badgemasterDbContext.Database.CloseConnectionAsync();
                        await badgemasterDbContext.DisposeAsync();
                        badgemasterDbContext = _badgemasterDbContext.NewContext();
                        await badgemasterDbContext.Database.OpenConnectionAsync();
                        count = 0;
                    }
                }
                await badgemasterDbContext.SaveChangesAsync();
            }
            finally
            {
                await intDbContext.Database.CloseConnectionAsync();
                await intDbContext.DisposeAsync();
                await badgemasterDbContext.Database.CloseConnectionAsync();
                await badgemasterDbContext.DisposeAsync();
            }

            return tcount;
        }


    }
}


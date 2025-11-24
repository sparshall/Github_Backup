
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.Extensions.Options;
using System.Data;
using wusmbadgetobmhub.Data;
using wusmbadgetobmhub.Models;
using wusmbadgetobmhub.Options;
using static System.Net.Mime.MediaTypeNames;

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

        public async Task<List<CustomEmailWarningMessageModel>> TransferDataBadgeMasterDbAsync()
        {
            int count = 0;

            var badgemasterDbContext = _badgemasterDbContext.NewContext();
            await badgemasterDbContext.Database.OpenConnectionAsync();

            try
            {
                
                await badgemasterDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_medicalbadgeimportstaging");

               
                foreach (var intImportData in _intDbContext.WusmBadgeData)
                {                               
                    await badgemasterDbContext.AddAsync(new BadgeMasterDBModel(intImportData));
                    count++;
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
                await badgemasterDbContext.Database.CloseConnectionAsync();
                await badgemasterDbContext.DisposeAsync();
            }
               
            return new List<CustomEmailWarningMessageModel>();
        }

        public async Task<List<CustomEmailWarningMessageModel>> TransferDataIntDbAsync()
        {
            int count = 0;
            var intDbContext = _intDbContext.NewContext();
            await intDbContext.Database.OpenConnectionAsync();
            var LenelDbContext = _lenelDbContext.NewContext();
            await LenelDbContext.Database.OpenConnectionAsync();

            try
            {

                await intDbContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.Wusm_Badge_Data");

                
                foreach (var LenelImportData in _lenelDbContext.WusmBadgeData)
                {
                           
                    await intDbContext.AddAsync(new BadgeMasterDBModel(LenelImportData));
                    count++;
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
                
               
            return new List<CustomEmailWarningMessageModel>();
        }



        private async IAsyncEnumerable<WashuBadgeDataService> RetrieveWusmBadgeDataAsync()
        {
         var lenelDbContext = _lenelDbContext.NewContext();
            await lenelDbContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                var lastBadgeNumber = -1;
                while (continuePaging)
                {
                    var query = lenelDbContext.WusmBadgeData
                        .FromSqlRaw<WusmBadgeDataModel>(
                            string.Format(
                                @"select Distinct BADGE_NUMBER
                                        ,EMPLOYEE_ID
                                         ,STUDENT_ID
                                        ,last_name
                                         ,first_name
                                        ,ISSUE_CODE
                                         ,enabled
                                        ,LAST_CHANGED
                                FROM [dbo].[v_WASHU_BADGE_DATA] WITH (NOLOCK)
                                order by BADGE_NUMBER
                                OFFSET {0} ROWS FETCH NEXT {1} ROWS ONLY",                                
                                _dRATaskOptions.InputBatchSize))
                        .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    //foreach (var result in query)
                    //{
                    //    count++;
                    //    lastBadgeNumber = Convert.ToInt32(result.Badge_Number);
                    //    yield return result;
                    //}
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
    }
}


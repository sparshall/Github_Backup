using persidstocardprod.Data;
using Microsoft.EntityFrameworkCore;
using persidstocardprod.Models;
using Microsoft.Extensions.Options;
using persidstocardprod.Options;

namespace persidstocardprod.Services
{
    /// <summary>
    /// service to replicate IDA name from IDA registry to BadgeMaster
    /// </summary>
    public class WupeopleidXrefService : IWupeopleidXrefService
    {
        private readonly BadgeMasterContext _badgeMasterContext;
        private readonly WuPeopleContext _studentInfoContext;
        private readonly DRATaskOptions _dRATaskOptions;


        public WupeopleidXrefService(
            BadgeMasterContext badgeMasterContext,
            WuPeopleContext studentInfoContext,
            IOptions<DRATaskOptions> dRATaskOptions
            )
        {
            _badgeMasterContext = badgeMasterContext;
            _studentInfoContext = studentInfoContext;
            _dRATaskOptions = dRATaskOptions.Value;
        }


        /// <summary>
        /// replicate a badgemaster row
        /// </summary>
        /// <param name="cardId"></param>
        public async Task<List<CustomEmailWarningMessageModel>> ReplicateWupeopleidXrefAsync()
        {
            int count = 0;

            // target 
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                // truncate target table
                await badgeMasterContext.Database.ExecuteSqlRawAsync($"TRUNCATE TABLE dbo.bgt_wupeopleid_xref");

                // retrieve each row from source and insert into target
                await foreach (var wupeopleidXref in RetrieveWupeopleidXrefAsync())
                {   // add to context and save
                    await badgeMasterContext.AddAsync(wupeopleidXref);
                    count++;
                    if (count % _dRATaskOptions.OutputBatchSize == 0)
                    {
                        await badgeMasterContext.SaveChangesAsync();
                        await badgeMasterContext.Database.CloseConnectionAsync();
                        await badgeMasterContext.DisposeAsync();
                        badgeMasterContext = _badgeMasterContext.NewContext();
                        await badgeMasterContext.Database.OpenConnectionAsync();
                    }
                }
                await badgeMasterContext.SaveChangesAsync();

            }
            finally
            {
                await badgeMasterContext.Database.CloseConnectionAsync();
                await badgeMasterContext.DisposeAsync();
            }

            // validate
            var messages = new List<CustomEmailWarningMessageModel>();
            messages = await FindDuplicateEmployeeIdEntriesAsync(messages);
            messages = await FindDuplicateStudentIdEntriesAsync(messages);
            messages = await FindDuplicateAdisIdEntriesAsync(messages);
            return await FindDuplicateWupeopleIdEntriesAsync(messages);
        }


        /// <summary>
        /// retrieve WupeopleidXref
        /// </summary>
        /// <returns></returns>
        private async IAsyncEnumerable<WupeopleidXref> RetrieveWupeopleidXrefAsync()
        {
            var studentInfoContext = _studentInfoContext.NewContext();
            await studentInfoContext.Database.OpenConnectionAsync();
            try
            {
                var continuePaging = true;
                var lastWuPeopleId = -1;
                while (continuePaging)
                {
                    var query = studentInfoContext.WupeopleidXref
                        .FromSqlRaw<WupeopleidXref>(
                            string.Format(
                                @"select top {0} 
                                        (0) xrefId,
                                        wuPeopleId,
                                        primaryRole,
                                        hrId,
                                        sisId,
                                        adisId
                                from WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId  WITH (NOLOCK)
                                where wuPeopleId > {1}
                                order by wuPeopleId",
                            _dRATaskOptions.InputBatchSize,
                            lastWuPeopleId))
                        .AsNoTracking();

                    // yield return each result for processing
                    var count = 0;
                    foreach (var result in query)
                    {
                        count++;
                        lastWuPeopleId = result.wuPeopleID;
                        yield return result;
                    }
                    // continue if we *might* have more
                    continuePaging = (count >= _dRATaskOptions.InputBatchSize);
                }
            }
            finally
            {
                await studentInfoContext.Database.CloseConnectionAsync();
                await studentInfoContext.DisposeAsync();
            }
        }

        /// <summary>
        /// find duplicate entries by wupeopleid
        /// </summary>
        private async Task<List<CustomEmailWarningMessageModel>> FindDuplicateWupeopleIdEntriesAsync(List<CustomEmailWarningMessageModel> messages)
        {
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                var query = badgeMasterContext.WupeopleidXref
                    .FromSqlRaw<WupeopleidXref>(
                        @"select *
                            from bgt_wupeopleid_xref
                            where (select count(*) from bgt_wupeopleid_xref x where x.wuPeopleId = bgt_wupeopleid_xref.wuPeopleId ) > 1")
                    .AsNoTracking();

                // yield return each result for processing
                foreach (var result in query)
                {
                    messages.Add(new CustomEmailWarningMessageModel()
                    {
                        Validation = "Check For Duplicate WUPeopleIDs",
                        WuPeopleId = result.wuPeopleID.ToString(),
                        EmployeeId = result.hrId ?? "",
                        StudentId = result.sisId ?? "",
                        AdisId = result.adisId ?? "",
                        Source = @"WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId",
                        Message = "This WUPEOPLEID has multiple records in the source.",
                        WhatToDo = "Contact Card Office to identify and remove the duplicate record(s)."
                    });
                }

            }
            finally
            {
                await badgeMasterContext.Database.CloseConnectionAsync();
                await badgeMasterContext.DisposeAsync();
            }
            return messages;
        }

        /// <summary>
        /// find duplicate entries by employee id
        /// </summary>
        private async Task<List<CustomEmailWarningMessageModel>> FindDuplicateEmployeeIdEntriesAsync(List<CustomEmailWarningMessageModel> messages)
        {
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                var query = badgeMasterContext.WupeopleidXref
                    .FromSqlRaw<WupeopleidXref>(
                        @"select *
                            from bgt_wupeopleid_xref
                            where (select count(*) from bgt_wupeopleid_xref x where x.hrid = bgt_wupeopleid_xref.hrid ) > 1")
                    .AsNoTracking();

                // yield return each result for processing
                foreach (var result in query)
                {
                    messages.Add(new CustomEmailWarningMessageModel()
                    {
                        Validation = "Check For Duplicate HRIDs",
                        WuPeopleId = result.wuPeopleID.ToString(),
                        EmployeeId = result.hrId ?? "",
                        StudentId = result.sisId ?? "",
                        AdisId = result.adisId ?? "",
                        Source = @"WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId",
                        Message = "This HRID has multiple records in the source.",
                        WhatToDo = "Contact Card Office to identify and remove the duplicate record(s)."
                    });
                }

            }
            finally
            {
                await badgeMasterContext.Database.CloseConnectionAsync();
                await badgeMasterContext.DisposeAsync();
            }
            return messages;
        }
        /// <summary>
        /// find duplicate entries by employee id
        /// </summary>
        private async Task<List<CustomEmailWarningMessageModel>> FindDuplicateStudentIdEntriesAsync(List<CustomEmailWarningMessageModel> messages)
        {
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                var query = badgeMasterContext.WupeopleidXref
                    .FromSqlRaw<WupeopleidXref>(
                        @"select *
                            from bgt_wupeopleid_xref
                            where (select count(*) from bgt_wupeopleid_xref x where x.sisid = bgt_wupeopleid_xref.sisid ) > 1")
                    .AsNoTracking();

                // yield return each result for processing
                foreach (var result in query)
                {
                    messages.Add(new CustomEmailWarningMessageModel()
                    {
                        Validation = "Check For Duplicate SISIDs",
                        WuPeopleId = result.wuPeopleID.ToString(),
                        EmployeeId = result.hrId ?? "",
                        StudentId = result.sisId ?? "",
                        AdisId = result.adisId ?? "",
                        Source = @"WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId",
                        Message = "This STUDENT ID has multiple records in the source.",
                        WhatToDo = "Contact Card Office to identify and remove the duplicate record(s)."
                    });
                }

            }
            finally
            {
                await badgeMasterContext.Database.CloseConnectionAsync();
                await badgeMasterContext.DisposeAsync();
            }
            return messages;
        }

        /// <summary>
        /// find duplicate entries by employee id
        /// </summary>
        private async Task<List<CustomEmailWarningMessageModel>> FindDuplicateAdisIdEntriesAsync(List<CustomEmailWarningMessageModel> messages)
        {
            var badgeMasterContext = _badgeMasterContext.NewContext();
            await badgeMasterContext.Database.OpenConnectionAsync();
            try
            {
                var query = badgeMasterContext.WupeopleidXref
                    .FromSqlRaw<WupeopleidXref>(
                        @"select *
                            from bgt_wupeopleid_xref
                            where (select count(*) from bgt_wupeopleid_xref x where x.adisId = bgt_wupeopleid_xref.adisId ) > 1")
                    .AsNoTracking();

                // yield return each result for processing
                foreach (var result in query)
                {
                    messages.Add(new CustomEmailWarningMessageModel()
                    {
                        Validation = "Check For Duplicate ADISIDs",
                        WuPeopleId = result.wuPeopleID.ToString(),
                        EmployeeId = result.hrId ?? "",
                        StudentId = result.sisId ?? "",
                        AdisId = result.adisId ?? "",
                        Source = @"WUpeople.WUpeople.dbo.wpv_ent_wupeopleid_x_primaryRole_hrId_sisId_adisId",
                        Message = "This ADIS ID has multiple records in the source.",
                        WhatToDo = "Contact Card Office to identify and remove the duplicate record(s)."
                    });
                }

            }
            finally
            {
                await badgeMasterContext.Database.CloseConnectionAsync();
                await badgeMasterContext.DisposeAsync();
            }
            return messages;
        }
    }
}

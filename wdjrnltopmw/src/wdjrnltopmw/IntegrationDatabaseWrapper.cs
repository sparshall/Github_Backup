using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using wdjrnltopmw.Data;
using wdjrnltopmw.Models;

namespace wdjrnltopmw
{
    public interface IIntegrationDatabaseWrapper
    {
        void TruncateJournalPMWebRecords();
        void InsertJournalData(List<InputToPMWebJournal> JournalmodelData);
    }

    public class IntegrationDatabaseWrapper : IIntegrationDatabaseWrapper
    {
        private readonly IntDBContext _context;

        public IntegrationDatabaseWrapper(IntDBContext context)
        {
            _context = context;
        }

        public void TruncateJournalPMWebRecords()
        {
            ExecuteInEFCoreTransaction(() => _context.Database.ExecuteSqlCommand("TRUNCATE TABLE JournalInputData"));
        }
        public void InsertJournalData(List<InputToPMWebJournal> JournalmodelData)
        {
            ExecuteInEFCoreTransaction(() => _context.JournalInputData.AddRange(JournalmodelData));
        }

        private void ExecuteInEFCoreTransaction(Action action)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    action();
                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}

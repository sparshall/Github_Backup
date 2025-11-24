using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using maxispisdtowd.Models;
using maxispisdtowd.Data;

namespace maxispisdtowd
{
    public interface IIntegrationDatabaseWrapper
    {
        void TruncateMaxispToWdSourceRecords();
        void InsertMaximoData(List<MaxispToWdSource> MaximoData);


    }
    public class IntegrationDatabaseWrapper : IIntegrationDatabaseWrapper
    {
        private readonly IntDBContext _context;

        public IntegrationDatabaseWrapper(IntDBContext context)
        {
            _context = context;
        }
        public void TruncateMaxispToWdSourceRecords()
        {
            ExecuteInEFCoreTransaction(() => _context.Database.ExecuteSqlCommand("TRUNCATE TABLE MaxispToWdSource"));
        }
        public void InsertMaximoData(List<MaxispToWdSource> MaximoData)
        {
            ExecuteInEFCoreTransaction(() => _context.MaxispToWdSource.AddRange(MaximoData));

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

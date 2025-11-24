using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using wdwrktowusmprk.Data;
using wdwrktowusmprk.Models;

namespace wdwrktowusmprk
{
    public interface IIntegrationDatabaseWrapper
    {
        void TruncateWorkerToWUSMParkingRecords();
        void InsertWorkerParkingData(List<WorkerToWUSMParking> WorkerparkingData);
    }    

    public class IntegrationDatabaseWrapper : IIntegrationDatabaseWrapper
    {
        private readonly IntDBContext _context;

        public IntegrationDatabaseWrapper(IntDBContext context)
        {
            _context = context;
        }

        public void TruncateWorkerToWUSMParkingRecords()
        {
            ExecuteInEFCoreTransaction(() => _context.Database.ExecuteSqlCommand("TRUNCATE TABLE WorkerToWUSMParking"));
        }
        public void InsertWorkerParkingData(List<WorkerToWUSMParking> WorkerparkingData)
        {
            ExecuteInEFCoreTransaction(() => _context.WorkerToWUSMParking.AddRange(WorkerparkingData));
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

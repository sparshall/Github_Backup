using archtopmwloc.Data;
using archtopmwloc.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;



namespace archtopmwloc
{
    public interface IIntegrationDatabaseWrapper
    {
        void TruncateMuleBuildingRecords();
        void InsertBuildingData(List<MuleBuildingToDRABulding> mulesoftBuildingData);
        void TruncateMuleFloorRecords();
        void InsertFloorData(List<MuleFloorToDRAFloor> mulesoftFloorData);
    }

    public class IntegrationDatabaseWrapper : IIntegrationDatabaseWrapper
    {
        private readonly IntegrationContext _context;

        public IntegrationDatabaseWrapper(IntegrationContext context)
        {
            _context = context;
        }

        public void TruncateMuleBuildingRecords()
        {
            ExecuteInEFCoreTransaction(() => _context.Database.ExecuteSqlCommand("TRUNCATE TABLE MuletoPMWebBuilding"));

        }
        public void TruncateMuleFloorRecords()
        {
            ExecuteInEFCoreTransaction(() => _context.Database.ExecuteSqlCommand("TRUNCATE TABLE MuletoPMWebFloor"));
        }
        public void InsertBuildingData(List<MuleBuildingToDRABulding> mulesoftBuildingData)
        {
            ExecuteInEFCoreTransaction(() => _context.MuletoPMWebBuilding.AddRange(mulesoftBuildingData));
        }
        public void InsertFloorData(List<MuleFloorToDRAFloor> mulesoftFloorData)
        {
            ExecuteInEFCoreTransaction(() => _context.MuletoPMWebFloor.AddRange(mulesoftFloorData));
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

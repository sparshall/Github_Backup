using cardprodqueuetosisbmtable.Models;
namespace cardprodqueuetosisbmtable.Services
{
    public interface IManageQueue
    { 
        int AddObject(string CorrelationID, QueueObject queueObject);
        public bool RemoveObject(string CorrelationID, QueueObject queueObject);
        public int ProcessObject(string CorrelationID, QueueObject queueObject);
        public List<QueueObject> LoadObjects(string CorrelationID);
        public QueueObject LoadObject(string CorrelationID, int id);
        public int UpdateObjectsCount(string CorrelationID);

    }
}
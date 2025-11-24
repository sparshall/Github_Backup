using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using cardprodqueuetosisbmtable.Data;
using cardprodqueuetosisbmtable.Models;
using cardprodqueuetosisbmtable.Options;
using System.Net.WebSockets;

namespace cardprodqueuetosisbmtable.Services
{
    public class ManageQueue : IManageQueue
    {
        private readonly IntDbContext _intDbContext;
        private readonly ILogger<ManageQueue> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        public int QueueCount { get; private set; }

        public ManageQueue(
            IntDbContext intDbContext,
            ILogger<ManageQueue> logger,
            IOptions<DRATaskOptions> dRATaskOptions)
        {
            _intDbContext = intDbContext;
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
        }


        public int AddObject(string CorrelationID, QueueObject queueObject)
        {
            try
            {

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Queue Message Received: {queueObject.CardId}");
                _intDbContext.Add(queueObject);
                var saved = _intDbContext.SaveChanges();
                QueueCount = _intDbContext.QueueObjects.Count();
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Queue Message Saved");

                return saved;

            }
            catch (System.Exception ex)
            {

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID},  QueueObject Error: {ex.Message}");
                throw;
            }
        }

        public bool RemoveObject(string CorrelationID, QueueObject queueObject)
        {
            try
            {

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObject Removed: Id = {queueObject.Id}");
                var removed = _intDbContext.Remove(queueObject);
                var saved = _intDbContext.SaveChanges();
                QueueCount = _intDbContext.QueueObjects.Count();
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Queue Message Saved");

                return true;

            }
            catch (System.Exception ex)
            {

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID},  QueueObject Error: {ex.Message}");
                throw;
            }
        }

        public int ProcessObject(string CorrelationID, QueueObject queueObject)
        {
            try
            {

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObject Processes: {queueObject.CardId}");
                if (RemoveObject(CorrelationID, queueObject))
                {
                    ProcessedObject p = new ProcessedObject() { RequestTimestamp = queueObject.RequestTimestamp, CardId = queueObject.CardId};
                    _intDbContext.ProcessedObjects.Add(p);
                }
                else throw new Exception("Remove QueueObject Failed");

                var saved = _intDbContext.SaveChanges();
                QueueCount = _intDbContext.QueueObjects.Count();
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Queue ProcessObject Saved");

                return saved;

            }
            catch (System.Exception ex)
            {

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID},  QueueObject Error: {ex.Message}");
                throw;
            }
        }



        public List<QueueObject> LoadObjects(string CorrelationID)
        {
            try
            {

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObjects Load");
                var qobjects = _intDbContext.QueueObjects.ToList();
                QueueCount = _intDbContext.QueueObjects.Count();
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObjects Loaded: rows = {qobjects.Count()}");

                return qobjects; 

            }
            catch (System.Exception ex)
            {

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID},  QueueObject Error: {ex.Message}");
                throw;
            }
        }

        public QueueObject LoadObject(string CorrelationID, int id)
        {
            var qobject = new QueueObject();
             
            try
            {
                qobject.Id = -1;

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObjects Load");
                
                var x = _intDbContext.QueueObjects.Where(x => x.Id == id).ToList();

                if ( x.Count > 0 ) { qobject = x[0]; }  
               

                QueueCount = _intDbContext.QueueObjects.Count();
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObjects Loaded: id = {qobject.Id}");

                return qobject;

            }
            catch (System.Exception ex)
            {

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID},  QueueObject Error: {ex.Message}");
                throw;
            }
        }


        public int UpdateObjectsCount(string CorrelationID)
        {
            try
            {

                QueueCount = _intDbContext.QueueObjects.Count();
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, QueueObjects Count: queuecount = {QueueCount}");
                return QueueCount;

            }
            catch (System.Exception ex)
            {

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID},  QueueObject Error: {ex.Message}");
                throw;
            }
        }



    }
}
using Application_lib;
using Domain_lib.Mongo;
using Domain_lib.Mongo.MongoEntities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace Adapters_lib
{

    public class MongoDBRepository<TDocument> : IMongoDBRepository<TDocument> where TDocument : MongoDocument
    {
        private readonly ILogger<MongoDBRepository<TDocument>> _logger;
        private readonly IMongoCollection<TDocument> _collection;
        private readonly long _requestTimeout;
        private readonly IConfiguration _configuration;


        public MongoDBRepository(IConfiguration configuration, ILogger<MongoDBRepository<TDocument>> logger)
        {
            _logger = logger;
            _configuration = configuration;
            var hosts = _configuration.GetSection("MongoDB").GetSection("Hosts").Get<List<string>>();
            var port = _configuration.GetSection("MongoDB").GetValue<int>("Port");
            var username = _configuration.GetSection("MongoDB").GetValue<string>("Username");
            var password = _configuration.GetSection("MongoDB").GetValue<string>("Password");
            var masterDatabaseName = _configuration.GetSection("MongoDB").GetValue<string>("MasterDatabaseName");
            var clientDatabaseName = _configuration.GetSection("MongoDB").GetValue<string>("ClientDatabaseName");
            var replicaSetName = _configuration.GetSection("MongoDB").GetValue<string>("ReplicaSetName");
            _requestTimeout = _configuration.GetSection("MongoDB").GetValue<long>("RequestTimeout");
            var servers = hosts?.Select(host => new MongoServerAddress(host, port)).ToList() ?? [new MongoServerAddress("test", 0)];

            var mongoSettings = new MongoClientSettings
            {
                Credential = MongoCredential.CreateCredential(masterDatabaseName, username, password),
                Servers = servers,
                ReplicaSetName = replicaSetName
            };

            if (_configuration.GetValue<bool>("MongoDB:UseMongo"))
            {
                var client = new MongoClient(mongoSettings);
                _collection = client.GetDatabase(clientDatabaseName).GetCollection<TDocument>(MongoDBRepository<TDocument>.GetCollectionName(typeof(TDocument)));
            } 
        }

        private protected static string? GetCollectionName(Type documentType)
        {
            return (documentType?.GetCustomAttributes(typeof(BsonCollectionAttribute), true)?.FirstOrDefault() as BsonCollectionAttribute)?.CollectionName;
        }

        public async Task<TDocument?> GetAsync(string id)
        {
            var startTime = DateTime.UtcNow;

            if (id == null)
                throw new ArgumentNullException(nameof(id));

            try
            {
                using var timeoutCancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(_requestTimeout));
                return await _collection.Find(x => x.Id == long.Parse(id)).Limit(1).FirstOrDefaultAsync(timeoutCancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogDebug(" Загрузка кредитного отчета из Mongo длилась: {seconds} секунд.", (DateTime.UtcNow - startTime).TotalSeconds);
                return null;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Ошибка получения документа из Mongo");
                return null;
            }
        }

        public async Task CreateAsync(TDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            try
            {
                await _collection.InsertOneAsync(document);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Ошибка добавления документа в Mongo");
            }
        }

        public async Task UpdateAsync(TDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            document.ActualityDate = DateTime.Now;

            try
            {
                await _collection.ReplaceOneAsync(x => x.Id == document.Id, document);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Ошибка обновления документа в Mongo");
            }
        }
    }
}

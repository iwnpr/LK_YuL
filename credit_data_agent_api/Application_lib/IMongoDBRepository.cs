using Domain_lib.Mongo.MongoEntities;

namespace Application_lib
{
    public interface IMongoDBRepository<TDocument> where TDocument : MongoDocument
    {
        Task<TDocument?> GetAsync(string id);
        Task CreateAsync(TDocument document);
        Task UpdateAsync(TDocument document);
    }
}

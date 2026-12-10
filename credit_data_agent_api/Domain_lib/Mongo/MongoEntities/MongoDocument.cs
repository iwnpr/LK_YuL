using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain_lib.Mongo.MongoEntities
{
    public class MongoDocument(long id)
    {
        [BsonId]
        [BsonRepresentation(BsonType.Int64)]
        public long Id { get; set; } = id;

        [BsonElement("actuality-date")]
        public DateTime ActualityDate { get; set; } = DateTime.Now;
    }
}
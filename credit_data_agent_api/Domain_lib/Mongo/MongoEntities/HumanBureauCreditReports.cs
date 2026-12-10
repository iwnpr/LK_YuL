using MongoDB.Bson.Serialization.Attributes;
using System.Xml.Linq;
using CreditReport.XmlModels.Extensions;

namespace Domain_lib.Mongo.MongoEntities
{
    [BsonCollection("humans_bureau_creditreports")]
    public class HumansBureauCreditReport(long id, XDocument creditReport) : MongoDocument(id)
    {
        [BsonElement("credit_report")]
        public string CreditReport { get; set; } = creditReport.ToString().Compress();

        public void UpdateCreditReport(XDocument creditReport)
        {
            CreditReport = creditReport.ToString().Compress();
        }
    }
}

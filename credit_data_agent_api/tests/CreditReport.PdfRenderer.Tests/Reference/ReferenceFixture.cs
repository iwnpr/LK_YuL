using System.Xml.Serialization;
using CreditReport.XmlModels.XMLClasses;

namespace CreditReport.PdfRenderer.Tests.Reference;

public sealed class ReferenceFixture() : TestDataFixture("Reference")
{
    public tREQUEST DeserializeRequest()
    {
        using var xml = OpenRead("request.xml");
        var serializer = new XmlSerializer(typeof(tREQUEST));
        return (tREQUEST)serializer.Deserialize(xml)!;
    }
}

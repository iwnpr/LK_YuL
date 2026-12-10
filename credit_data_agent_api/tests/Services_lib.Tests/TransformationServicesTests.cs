using Application_lib;
using Domain_lib.APIModels;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using CreditReport.XmlModels.References;
using Xunit.Abstractions;

namespace Services_lib.Tests;

public class TransformationServicesTests : IClassFixture<TestDataFixture>
{
    private readonly TestDataFixture _testDataFixture;
    private readonly ITestOutputHelper _output;

    public TransformationServicesTests(TestDataFixture testDataFixture, ITestOutputHelper output)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _testDataFixture = testDataFixture;
        _output = output;
    }

    public static IEnumerable<object[]> Transformation_PreservesExistingDataCases()
    {
        yield return
        [
            "v11.00/request.xml",
            "v11.00/synthetic-response.xml",
            (TransformationServices service, RequestAggregate aggregate) => service.Transform_v11_to_v10(aggregate)
        ];

        yield return
        [
            "v10.00/request.xml",
            "v10.00/synthetic-response.xml",
            (TransformationServices service, RequestAggregate aggregate) => service.Transform_v10_to_v9(aggregate)
        ];
    }

    /// <summary>
    /// Проверяет наличие базовых полей после трансформации 
    /// </summary>
    [Theory]
    [MemberData(nameof(Transformation_PreservesExistingDataCases))]
    public async Task Transform_PreservesExistingData(
        string requestPath,
        string responsePath,
        Func<TransformationServices, RequestAggregate, Task> transform)
    {
        // Arrange
        var reportXml = await _testDataFixture.ReadXmlDocumentAsync(responsePath);

        var elementsToCheck = new[] { "TitlePart", "MainPart", "AdditionalPart", "InformationalPart", "SourcesInfo" };
        var beforeCountDic = new Dictionary<string, int>();
        foreach( var element in elementsToCheck)
            beforeCountDic[element] = reportXml.Descendants(element).Count();

        using var requestXmlMs = await _testDataFixture.ReadMemoryStreamAsync(requestPath);
        var requestAggregate = await RequestAggregate.CreateAsync(requestXmlMs);
        requestAggregate.SetCreditReportXml(reportXml);

        var logger = Mock.Of<ILogger<TransformationServices>>();
        var xmlSerializer = Mock.Of<IXmlSerializerService>();
        var references = new References();
        var service = new TransformationServices(logger, xmlSerializer, references);
        
        // Act
        await transform(service, requestAggregate);

        // Assert
        var result = requestAggregate.CreditReportXml;
        foreach (var element in elementsToCheck)
            Assert.Equal(beforeCountDic[element], result.Descendants(element).Count());
    }

    public static IEnumerable<object[]> Transformation_ResultIsValidByTargetSchemaCases()
    {
        yield return
        [
            "v11.00/request.xml",
            "v11.00/response.xml",
            "v10.00/credit-report.xsd",
            (TransformationServices service, RequestAggregate aggregate) => service.Transform_v11_to_v10(aggregate)
        ];
        yield return
        [
            "v11.00/request.xml",
            "v11.00/synthetic-response.xml",
            "v10.00/credit-report.xsd",
            (TransformationServices service, RequestAggregate aggregate) => service.Transform_v11_to_v10(aggregate)
        ];

        yield return
        [
            "v10.00/request.xml",
            "v10.00/response.xml",
            "v9.00/credit-report.xsd",
            (TransformationServices service, RequestAggregate aggregate) => service.Transform_v10_to_v9(aggregate)
        ];
        yield return
        [
            "v10.00/request.xml",
            "v10.00/synthetic-response.xml",
            "v9.00/credit-report.xsd",
            (TransformationServices service, RequestAggregate aggregate) => service.Transform_v10_to_v9(aggregate)
        ];
    }

    /// <summary>
    /// Проверяет валидность xml по xsd схеме после трансформации
    /// </summary>
    [Theory]
    [MemberData(nameof(Transformation_ResultIsValidByTargetSchemaCases))]
    public async Task Transform_ResultIsValidByTargetSchemaAsync(
        string requestPath,
        string responsePath,
        string targetXsdPath,
        Func<TransformationServices, RequestAggregate, Task> transform)
    {
        // Arrange
        using var requestXmlMs = await _testDataFixture.ReadMemoryStreamAsync(requestPath);

        var reportXml = await _testDataFixture.ReadXmlDocumentAsync(responsePath);
        RemoveScoringFields(reportXml);

        var requestAggregate = await RequestAggregate.CreateAsync(requestXmlMs);
        requestAggregate.SetCreditReportXml(reportXml);

        var logger = Mock.Of<ILogger<TransformationServices>>();
        var xmlSerializer = Mock.Of<IXmlSerializerService>();
        var references = new References();
        var service = new TransformationServices(logger, xmlSerializer, references);

        // Act
        await transform(service, requestAggregate);

        // Assert
        AssertValidByXsd(requestAggregate.CreditReportXml, targetXsdPath);
    }

    private void AssertValidByXsd(XDocument document, string xsdPath)
    {
        var report = document
            .Descendants()
            .SingleOrDefault(x => x.Name.LocalName == "Report");

        Assert.NotNull(report);

        var schemas = new XmlSchemaSet();
        schemas.Add(null, CreateReportWrapperSchema(_testDataFixture.GetFilePath(xsdPath)));
        schemas.Compile();

        var errors = new List<string>();
        var reportDocument = new XDocument(new XElement(report));

        reportDocument.Validate(schemas, (_, args) =>
        {
            errors.Add(args.Message);
        });

        if(errors.Any())
            _output.WriteLine(string.Join(",", errors));
        Assert.Empty(errors);
    }


    /// <summary>
    /// В xsd нет типа root tReport, поэтому добавляем его
    /// </summary>
    private static XmlReader CreateReportWrapperSchema(string originalSchemaPath)
    {
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var schema = XDocument.Load(originalSchemaPath);
        schema.Root!.AddFirst(
            new XElement(xs + "element",
                new XAttribute("name", "Report"),
                new XAttribute("type", "tReport")));

        return schema.CreateReader();
    }

    /// <summary>
    /// Xsd не включает в себя описание Scoring полей, поэтому не учитываем их в валидации.
    /// </summary>
    private static void RemoveScoringFields(XDocument document)
    {
        document.Descendants("ScoringData").FirstOrDefault()?.Remove();
        document.Descendants("Reasons").FirstOrDefault()?.Remove();
    }
}
using System.Xml.Linq;

namespace Services_lib.Tests;

public class TestDataFixture
{
    public string TestDataPath { get; }

    public TestDataFixture()
    {
        TestDataPath = Path.Combine(Directory.GetCurrentDirectory(), "Data");

        if (!Directory.Exists(TestDataPath))
            throw new DirectoryNotFoundException($"Директория с тестовыми данными не найдена: {TestDataPath}");
    }

    public string GetFilePath(string fileName)
        => Path.Combine(TestDataPath, fileName);

    public async Task<MemoryStream> ReadMemoryStreamAsync(string fileName, CancellationToken cancellationToken = default)
        => new(await File.ReadAllBytesAsync(GetFilePath(fileName), cancellationToken));

    public async Task<XDocument> ReadXmlDocumentAsync(string fileName, CancellationToken cancellationToken = default)
        => await XDocument.LoadAsync(await ReadMemoryStreamAsync(fileName, cancellationToken), LoadOptions.None, cancellationToken);
}

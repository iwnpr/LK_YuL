namespace CreditReport.PdfRenderer.Tests;

public abstract class TestDataFixture
{
    private readonly string _testDataPath;

    protected TestDataFixture(string directoryName)
    {
        _testDataPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", directoryName);

        if (!Directory.Exists(_testDataPath))
            throw new DirectoryNotFoundException($"Test data directory not found: {_testDataPath}");
    }

    public Stream OpenRead(string fileName) => File.OpenRead(Path.Combine(_testDataPath, fileName));

    public string GetFilePath(string fileName) => Path.Combine(_testDataPath, fileName);
}

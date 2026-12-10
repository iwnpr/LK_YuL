using IronPdf;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace CreditReport.PdfRenderer.Tests;

internal static class PdfRenderingTestAssertions
{
    public static void AssertMatchesBaselineStructure(
        byte[] generatedBytes,
        string baselinePath,
        params string[] expectedTextFragments)
    {
        Assert.True(generatedBytes.AsSpan().StartsWith("%PDF-"u8));
        Assert.NotEmpty(expectedTextFragments);

        var generatedPath = Path.GetTempFileName() + ".pdf";
        try
        {
            File.WriteAllBytes(generatedPath, generatedBytes);
            var baseline = PdfDocument.FromFile(baselinePath);
            var generated = PdfDocument.FromFile(generatedPath);
            var generatedText = NormalizePdfText(generated.ExtractAllText());

            Assert.Equal(baseline.PageCount, generated.PageCount);
            Assert.NotEmpty(generatedText);
            foreach (var expectedTextFragment in expectedTextFragments)
                Assert.Contains(NormalizePdfText(expectedTextFragment), generatedText);

            for (var pageIndex = 0; pageIndex < baseline.PageCount; pageIndex++)
            {
                Assert.InRange(Math.Abs(baseline.Pages[pageIndex].Width - generated.Pages[pageIndex].Width), 0, 0.1);
                Assert.InRange(Math.Abs(baseline.Pages[pageIndex].Height - generated.Pages[pageIndex].Height), 0, 0.1);
            }

            Assert.Equal(baseline.ExtractAllRawImages().Count(), generated.ExtractAllRawImages().Count());
            Assert.NotEmpty(generated.ExtractAllRawImages());
        }
        finally
        {
            File.Delete(generatedPath);
        }
    }

    private static string NormalizePdfText(string text)
        => Regex.Replace(
            text.Normalize(NormalizationForm.FormC).Replace("\r\n", "\n").Replace('\r', '\n'),
            @"[\s\u00A0]+",
            " ").Trim();

    public static async Task<byte[]> ReadAllBytesAsync(Stream stream)
    {
        if (stream.CanSeek)
            stream.Position = 0;

        using var output = new MemoryStream();
        await stream.CopyToAsync(output);
        return output.ToArray();
    }
}

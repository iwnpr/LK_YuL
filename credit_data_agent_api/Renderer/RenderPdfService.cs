using Application_lib;
using CreditReport.RazorComponents.Models;
using CreditReport.PdfRenderer;
using CreditReport.RazorComponents.Models.Render;
using Domain_lib;
using Domain_lib.APIModels;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Services_lib
{
    public class RenderPdfService(
        ILogger<RenderPdfService> logger,
        IMemoryCache memoryCache,
        ICreditReportPdfRenderer pdfRenderer,
        IOptions<List<AgentUser>> agentOptions,
        IOptions<LightOptions> lightOptions,
        IOptions<CreditworthinessOptions> creditworthinessOptions) : IRenderPdfService
    {
        public async Task<byte[]?> GetPdfReport(RequestAggregate request)
        {
            var report = request.CreditPackage?.bureau_credit_report?.ReportLast;
            if (report is null)
            {
                return null;
            }

            var profileName = GetProfileName(request.ApiRequest.UserId);
            var model = ReportViewModel.Create(
                report,
                lightOptions.Value,
                creditworthinessOptions.Value);
            var renderModel = new RenderModel<ReportViewModel>(model, RenderOptions.Pdf);
            
            logger.LogDebug("Начало pdf рендеринга кредитного отчета. UserId: {UserId}; Profile: {ProfileName}.", request.ApiRequest.UserId, profileName);
            await using var pdf = await pdfRenderer.RenderReportAsync(renderModel, profileName);
            var bytes = await ReadPdfAsync(pdf);
            logger.LogDebug("Конец pdf рендеринга кредитного отчета. UserId: {UserId}; PdfBytes: {PdfBytes}.", request.ApiRequest.UserId, bytes.Length);
            return bytes;
        }

        public async Task<byte[]?> GetPdfRefenceFromRequestXml(RequestAggregate request)
        {
            var reportModel = ReportModel.CreatetREQUESTModel(request.ApiRequest.RequestXml, memoryCache);
            var profileName = GetProfileName(request.ApiRequest.UserId);
            var model = new ReferenceViewModel { Request = reportModel.Request! };
            var renderModel = new RenderModel<ReferenceViewModel>(model, RenderOptions.Pdf);
            
            logger.LogDebug("Начало pdf рендеринга справки об отсутствии кредитного отчета. UserId: {UserId}; Profile: {ProfileName}.", request.ApiRequest.UserId, profileName);
            await using var pdf = await pdfRenderer.RenderReferenceAsync(renderModel, profileName);
            var bytes = await ReadPdfAsync(pdf);
            logger.LogDebug("Конец pdf рендеринга справки об отсутствии кредитного отчета. UserId: {UserId}; PdfBytes: {PdfBytes}.", request.ApiRequest.UserId, bytes.Length);
            return bytes;
        }

        public async Task<byte[]?> GetPdfScoringOnly(RequestAggregate request)
        {
            var reportModel = ReportModel.CreateScoringModel(request, memoryCache);
            var report = reportModel.Package?.bureau_credit_report?.ReportLast
                ?? reportModel.Scoring?.Result?.SubtaskResult?.package?.bureau_credit_report?.ReportLast;
            var scoring = reportModel.Scoring;
            var profileName = GetProfileName(request.ApiRequest.UserId);
            var model = ScoringViewModel.Create(
                report,
                scoring,
                lightOptions.Value,
                creditworthinessOptions.Value);
            var renderModel = new RenderModel<ScoringViewModel>(model, RenderOptions.Pdf);
            
            logger.LogDebug("Начало pdf рендеринга скоринга. UserId: {UserId}; Profile: {ProfileName}.", request.ApiRequest.UserId, profileName);
            await using var pdf = await pdfRenderer.RenderScoringAsync(renderModel, profileName);
            var bytes = await ReadPdfAsync(pdf);
            logger.LogDebug("Конец pdf рендеринга скоринга. UserId: {UserId}; PdfBytes: {PdfBytes}.", request.ApiRequest.UserId, bytes.Length);
            return bytes;
        }

        private string GetProfileName(string? userId)
            => agentOptions.Value.FirstOrDefault(agent => agent.UserId == userId)?.FolderName ?? "Default";

        private static async Task<byte[]> ReadPdfAsync(Stream pdf)
        {
            if (pdf.CanSeek)
                pdf.Position = 0;

            await using var output = new MemoryStream();
            await pdf.CopyToAsync(output);
            return output.ToArray();
        }
    }
}

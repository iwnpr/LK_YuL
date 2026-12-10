using Adapters_lib;
using Application_lib;
using credit_data.Health;
using CreditReport.XmlModels.References;
using CreditReport.PdfRenderer;
using IronPdf;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using Services_lib;
using credit_data.Infrastructure.Extensions;
using CreditReport.RazorComponents.Models;
using Domain_lib;

var builder = WebApplication.CreateBuilder(args);
License.LicenseKey = "IRONPDF-3267929E98-275563-1ED48E-ACB130DC8E-D507BC7E-UEx0E3EF313C4CB7D8-ORGANIZATION.LICENSE.5.DEVELOPER.SUPPORTED.UNTIL.28.FEB.2020";
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json");

Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger();
builder.Host.UseSerilog(Log.Logger);

// Добавление HealthCheck для приложения и строк подключения к БД
var hCkeck = builder.Services.AddHealthChecks().AddCheck<BasicHealthCheck>("basic_health_check");
var connections = builder.Configuration.GetSection("ConnectionStrings").GetChildren();
foreach (var connection in connections)
{
    //// MSSQL
    //if (connection.Value?.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase) ?? false)
    //    hCkeck.AddSqlServer(connection.Value, name: $"sql_{connection.Key}", tags: ["database", "sql"]);
    // NpgSQL
    if (connection.Value?.StartsWith("Server=", StringComparison.OrdinalIgnoreCase) ?? false)
        hCkeck.AddNpgSql(connection.Value, name: $"NpgSql_{connection.Key}", tags: ["database", "npgsql"]);
}

// Конкурентная загрузка сервисов
builder.Services.Configure<HostOptions>(options =>
{
    options.ServicesStartConcurrently = true;
    options.ServicesStopConcurrently = true;
});
builder.Services.AddControllers();

// Регистрация настроек
builder.Services.Configure<List<AgentUser>>(builder.Configuration.GetSection("CustomRender"));
builder.Services.Configure<LightOptions>(builder.Configuration.GetSection("LightSettings"));
builder.Services.Configure<CreditworthinessOptions>(builder.Configuration.GetSection("Creditworthiness"));

// Регистрация сервисов
builder.Services.AddRequestResponseLogging(builder.Configuration);
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IScoringReportService, ScoringService>();
builder.Services.AddTransient<ITransformationServices, TransformationServices>();
builder.Services.AddScoped<IRenderPdfService, RenderPdfService>();
builder.Services.AddCreditReportPdfRenderer();
builder.Services.AddScoped<IXmlSerializerService, XmlSerializerService>();
builder.Services.AddScoped<ICreditReportBuilder, CreditReportBuilder>();
builder.Services.AddMemoryCache();

// Регистрация репозиториев
builder.Services.AddScoped<IPostgreSQLRepository, PostgreSQLRepository>();
builder.Services.AddScoped(typeof(IMongoDBRepository<>), typeof(MongoDBRepository<>));

// Регистрация справочника
builder.Services.AddSingleton<References>();
builder.Services.AddSingleton<NpgSqlFunctionsService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMemoryCache();
builder.Services.AddMvc();

// Регистрация Serilog с использование конфигурации из файлов конфигураций, Swagger и Configuration
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapHealthChecks("/health/detailed", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var result = new
        {
            Status = report.Status.ToString(),
            Checks = report.Entries.Select(e => new
            {
                Name = e.Key,
                Status = e.Value.Status.ToString(),
                e.Value.Description,
                Exception = e.Value.Exception?.Message,
                e.Value.Duration
            }),
            report.TotalDuration
        };

        await context.Response.WriteAsJsonAsync(result);
    }
});
app.MapHealthChecks("/health/database", new HealthCheckOptions
{
    Predicate = reg => reg.Tags.Contains("database")
});
app.MapHealthChecks("/health/database/sql", new HealthCheckOptions
{
    Predicate = reg => reg.Tags.Contains("database") && reg.Tags.Contains("sql")
});
app.MapHealthChecks("/health/database/npgsql", new HealthCheckOptions
{
    Predicate = reg => reg.Tags.Contains("database") && reg.Tags.Contains("npgsql")
});

app.UseRequestResponseLogging();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();
app.Run();

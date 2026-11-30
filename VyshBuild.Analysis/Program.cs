using System.Collections.Concurrent;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var storingUrl = builder.Configuration["StoringUrl"] ?? "http://localhost:5256";
builder.Services.AddHttpClient("storing", client => client.BaseAddress = new Uri(storingUrl));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

var reports = new ConcurrentDictionary<Guid, BuildReport>();

app.MapPost("/reports", async (AnalyzeRequest request, IHttpClientFactory httpFactory) =>
{
    byte[] content;
    try
    {
        var client = httpFactory.CreateClient("storing");
        var response = await client.GetAsync($"/files/{request.FileId}");
        if (response.StatusCode == HttpStatusCode.NotFound)
            return Results.NotFound(new { error = "Файл не найден в хранилище." });

        response.EnsureSuccessStatusCode();
        content = await response.Content.ReadAsByteArrayAsync();
    }
    catch (HttpRequestException)
    {
        return Results.Json(new { error = "Сервис хранения файлов недоступен." }, statusCode: 503);
    }

    var (success, details) = Check(content);
    var report = new BuildReport(Guid.NewGuid(), request.Student, request.Assignment, request.FileId, DateTime.UtcNow, success, details);
    reports[report.ReportId] = report;
    return Results.Ok(report);
});

app.MapGet("/assignments/{assignment}/reports", (string assignment) =>
{
    var list = reports.Values
        .Where(r => r.Assignment == assignment)
        .OrderBy(r => r.SubmittedAt)
        .ToList();

    return Results.Ok(new
    {
        assignment,
        total = list.Count,
        successful = list.Count(r => r.Success),
        reports = list
    });
});

app.Run();

static (bool Success, string Details) Check(byte[] content)
{
    if (content.Length == 0)
        return (false, "Файл пустой.");

    if (content.Length < 4 || content[0] != (byte)'P' || content[1] != (byte)'K')
        return (false, "Файл не является zip-архивом.");

    return (true, "Архив не пустой и имеет формат zip.");
}

record AnalyzeRequest(string Student, string Assignment, Guid FileId);

record BuildReport(Guid ReportId, string Student, string Assignment, Guid FileId, DateTime SubmittedAt, bool Success, string Details);
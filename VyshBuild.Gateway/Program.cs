using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var storingUrl = builder.Configuration["StoringUrl"] ?? "http://localhost:5256";
var analysisUrl = builder.Configuration["AnalysisUrl"] ?? "http://localhost:5137";
builder.Services.AddHttpClient("storing", client => client.BaseAddress = new Uri(storingUrl));
builder.Services.AddHttpClient("analysis", client => client.BaseAddress = new Uri(analysisUrl));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/submissions", async ([FromForm] string student, [FromForm] string assignment, IFormFile file, IHttpClientFactory httpFactory) =>
{
    StoredFile? stored;
    try
    {
        var storing = httpFactory.CreateClient("storing");
        using var form = new MultipartFormDataContent();
        form.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);

        var response = await storing.PostAsync("/files", form);
        response.EnsureSuccessStatusCode();
        stored = await response.Content.ReadFromJsonAsync<StoredFile>();
    }
    catch (HttpRequestException)
    {
        return Results.Json(new { error = "Сервис хранения файлов недоступен, сдача не принята." }, statusCode: 503);
    }

    try
    {
        var analysis = httpFactory.CreateClient("analysis");
        var response = await analysis.PostAsJsonAsync("/reports", new { student, assignment, fileId = stored!.FileId });
        var body = await response.Content.ReadAsStringAsync();
        return Results.Content(body, "application/json", statusCode: (int)response.StatusCode);
    }
    catch (HttpRequestException)
    {
        return Results.Json(new { error = "Сервис анализа недоступен. Файл сохранён, но не проверен.", fileId = stored!.FileId }, statusCode: 503);
    }
}).DisableAntiforgery();

app.MapGet("/assignments/{assignment}/reports", async (string assignment, IHttpClientFactory httpFactory) =>
{
    try
    {
        var analysis = httpFactory.CreateClient("analysis");
        var response = await analysis.GetAsync($"/assignments/{Uri.EscapeDataString(assignment)}/reports");
        var body = await response.Content.ReadAsStringAsync();
        return Results.Content(body, "application/json", statusCode: (int)response.StatusCode);
    }
    catch (HttpRequestException)
    {
        return Results.Json(new { error = "Сервис анализа недоступен." }, statusCode: 503);
    }
});

app.Run();

record StoredFile(Guid FileId, string FileName, long Size);
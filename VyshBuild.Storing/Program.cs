var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

var storageDir = Path.Combine(AppContext.BaseDirectory, "files");
Directory.CreateDirectory(storageDir);

app.MapPost("/files", async (IFormFile file) =>
{
    var fileId = Guid.NewGuid();
    var path = Path.Combine(storageDir, fileId.ToString());

    await using (var stream = File.Create(path))
        await file.CopyToAsync(stream);

    return Results.Ok(new { fileId, fileName = file.FileName, size = file.Length });
}).DisableAntiforgery();

app.MapGet("/files/{fileId:guid}", (Guid fileId) =>
{
    var path = Path.Combine(storageDir, fileId.ToString());
    if (!File.Exists(path))
        return Results.NotFound(new { error = "Файл не найден." });

    return Results.File(path, "application/octet-stream");
});

app.Run();
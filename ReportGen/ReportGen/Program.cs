using Microsoft.Extensions.Options;
using ReportGen;

var builder = WebApplication.CreateBuilder(args);

// Bind OpenAI options (from appsettings, env, etc.)
builder.Services.Configure<OpenAiOptions>(
    builder.Configuration.GetSection("OpenAI"));

// HttpClient + our report generator
builder.Services.AddHttpClient<ReportGeneratorService>();

builder.Services.AddDirectoryBrowser();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseDefaultFiles();   // Serve index.html from wwwroot by default
app.UseStaticFiles();    // Serve static files (HTML, JS, CSS)

// Simple API endpoint to accept form-data and return HTML report
app.MapPost("/api/generate-report", async (
    HttpRequest request,
    ReportGeneratorService reportService) =>
{
    var form = await request.ReadFormAsync();

    var siteName = form["siteName"].ToString();
    var assetName = form["assetName"].ToString();
    var technicianName = form["technicianName"].ToString();
    var notes = form["notes"].ToString();

    var csvFile = form.Files["csvFile"];
    string csvContent = string.Empty;

    if (csvFile != null && csvFile.Length > 0)
    {
        using var reader = new StreamReader(csvFile.OpenReadStream());
        csvContent = await reader.ReadToEndAsync();
    }

    var html = await reportService.GenerateReportHtmlAsync(
        siteName,
        assetName,
        technicianName,
        notes,
        csvContent
    );

    // Return as text/html so the frontend can drop it right into the page
    return Results.Content(html, "text/html");
});

app.Run();

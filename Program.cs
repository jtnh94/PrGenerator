var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => {
    options.AddPolicy("AllowReact", policy => {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddHttpClient();

var app = builder.Build();
app.UseCors("AllowReact");

app.MapPost("/generate", async (
    HttpRequest request,
    IHttpClientFactory httpClientFactory,
    IConfiguration config
) =>
{
    var body = await request.ReadFromJsonAsync<GenerateRequest>();
    if (body?.PrUrl is null) return Results.BadRequest(new
    {
        error = "pr_url is required"
    });

    var match = System.Text.RegularExpressions.Regex.Match(
        body.PrUrl,
        @"github\.com/([^/]+)/([^/]+)/pull/(\d+)"
    );

    if (!match.Success) return Results.BadRequest(new { error = "Invalid PR URL" });

    var owner = match.Groups[1].Value;
    var repo = match.Groups[2].Value;
    var prNumber = match.Groups[3].Value;

    var http = httpClientFactory.CreateClient();

    var githubUrl = $"https://api.github.com/repos/{owner}/{repo}/pulls/{prNumber}";
    http.DefaultRequestHeaders.Clear();
    http.DefaultRequestHeaders.Add("User-Agent", "pr-generator");
    http.DefaultRequestHeaders.Add("Accept", "application/vnd.github.v3+json");

    var diffResponse = await http.GetAsync(githubUrl);
    if (!diffResponse.IsSuccessStatusCode) return Results.UnprocessableEntity(new { error = "Failed to fetch PR details from GitHub" });
    var diff = await diffResponse.Content.ReadAsStringAsync();
    if (diff.Length > 8000) diff = diff[..8000];

    // Build the Gemini API request
    var apiKey = config["Gemini:ApiKey"];
    Console.WriteLine($"API Key loaded: {!string.IsNullOrEmpty(apiKey)}");
    var geminiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite-preview:generateContent?key=" + apiKey;
    var prompt = $"""
    You are a senior software engineer reviewing a pull request.
    Given the following git diff, write a clear PR description with three sections:
    1. Summary - what does this PR do and why?
    2. Changes - bullet list of the key changes made
    3. Testing - what should a reviewer test or verify?
    Keep it concise and professional. Write it as if you are the author.
    Diff:
    {diff}
    """;

    var geminiBody = new
    {
        contents = new[] {
            new { parts = new[] { new { text = prompt } } }
        }
    };

    http.DefaultRequestHeaders.Clear();
    http.DefaultRequestHeaders.Add("User-Agent", "pr-generator");

    var geminiResponse = await http.PostAsJsonAsync(geminiUrl, geminiBody);
    if (!geminiResponse.IsSuccessStatusCode)
    {
        var errorBody = await geminiResponse.Content.ReadAsStringAsync();
        Console.WriteLine($"Gemini error {geminiResponse.StatusCode}: {errorBody}");
        return Results.StatusCode(502);
    }
    var geminiResult = await geminiResponse.Content.ReadFromJsonAsync<GeminiResponse>();
    var description = geminiResult?.Candidates?[0]?.Content?.Parts?[0]?.Text ?? "Failed to generate description";

    return Results.Ok(new { description });
});

app.Run();

// Request / Response models
record GenerateRequest(string PrUrl);
record GeminiResponse(Candidate[]? Candidates);
record Candidate(GeminiContent? Content);
record GeminiContent(Part[]? Parts);
record Part(string? Text);
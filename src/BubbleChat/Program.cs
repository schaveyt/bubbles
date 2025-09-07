using Microsoft.Extensions.AI;
using BubbleChat.Components;
using BubbleChat.Services;
using BubbleChat.Services.Ingestion;
using OpenAI;
using System.ClientModel;
using System.ClientModel.Primitives;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();


// You will need to set the endpoint and key to your own values
// You can do this using Visual Studio's "Manage User Secrets" UI, or on the command line:
//   cd this-project-directory
//   dotnet user-secrets set GitHubModels:Token YOUR-GITHUB-TOKEN
// var credential = new ApiKeyCredential(builder.Configuration["GitHubModels:Token"] ?? throw new InvalidOperationException("Missing configuration: GitHubModels:Token. See the README for details."));
// var openAIOptions = new OpenAIClientOptions()
// {
//     Endpoint = new Uri("https://models.inference.ai.azure.com")
// };

// var ghModelsClient = new OpenAIClient(credential, openAIOptions);
// var chatClient = ghModelsClient.GetChatClient("gpt-4o-mini").AsIChatClient();
// var embeddingGenerator = ghModelsClient.GetEmbeddingClient("openai/text-embedding-3-small").AsIEmbeddingGenerator();

var apiKey = "ADD-API-KEY-HERE";
var baseUrl = "https://router.requesty.ai/v1";
var modelId = "openai/gpt-5-mini-2025-08-07";

// var apiKey = "AIzaSyCnAtcxy_IZcBZbEk73HhxzX-LwCl60X0o"
// var baseUrl = "https://generativelanguage.googleapis.com/v1beta/openai/"
// var modelId = "gemini-2.0-flash"

// Create custom HttpClient with Mogzi's default headers
var customHttpClient = new HttpClient();
customHttpClient.DefaultRequestHeaders.Add("HTTP-Referer", "https://github.com/peakflames/bubbles");
customHttpClient.DefaultRequestHeaders.Add("X-Title", "bubbles");

var openAiCompatibleClient = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions
        {
            Endpoint = new(baseUrl),
            RetryPolicy = new ClientRetryPolicy(3),
            NetworkTimeout = TimeSpan.FromSeconds(600),
            UserAgentApplicationId = "bubbles",
            Transport = new HttpClientPipelineTransport(customHttpClient)
        }
    );

var chatClient = openAiCompatibleClient
    .GetChatClient(modelId)
    .AsIChatClient();

var embeddingGenerator = openAiCompatibleClient.GetEmbeddingClient("openai/text-embedding-3-small").AsIEmbeddingGenerator();

var vectorStorePath = Path.Combine(AppContext.BaseDirectory, "vector-store.db");
var vectorStoreConnectionString = $"Data Source={vectorStorePath}";
builder.Services.AddSqliteCollection<string, IngestedChunk>("data-BubbleChat-chunks", vectorStoreConnectionString);
builder.Services.AddSqliteCollection<string, IngestedDocument>("data-BubbleChat-documents", vectorStoreConnectionString);

builder.Services.AddScoped<DataIngestor>();
builder.Services.AddSingleton<SemanticSearch>();
builder.Services.AddChatClient(chatClient)
                .UseFunctionInvocation()
                .ConfigureOptions(options => options.Temperature = 0.0f)
                .UseLogging();
builder.Services.AddEmbeddingGenerator(embeddingGenerator);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// By default, we ingest PDF files from the /wwwroot/Data directory. You can ingest from
// other sources by implementing IIngestionSource.
// Important: ensure that any content you ingest is trusted, as it may be reflected back
// to users or could be a source of prompt injection risk.
await DataIngestor.IngestDataAsync(
    app.Services,
    new PDFDirectorySource(Path.Combine(builder.Environment.WebRootPath, "Data")));

app.Run();

using Anthropic;
using Anthropic.Models.Beta.Messages;
using BlazorIA.Components;
using BlazorIA.Datos;
using BlazorIA.Interfaz;
using BlazorIA.Interfaz.RAG;
using BlazorIA.Interfaz.SubirArchivos;
using BlazorIA.RAG.Chatbots;
using BlazorIA.RAG.Servicios;
using BlazorIA.RAG.Servicios.SubirArchivos;
using BlazorIA.Servicios;
using BlazorIA.Servicios.ChatBots;
using BlazorIA.Tools;
using BlazorIA.Utilidades;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OllamaSharp;
using OpenAI.Embeddings;

//Env.Load();


//var rutaEnv = Path.Combine(Directory.GetCurrentDirectory(), ".env");

//Console.WriteLine($"Directorio actual: {Directory.GetCurrentDirectory()}");
//Console.WriteLine($"Existe .env: {File.Exists(rutaEnv)}");

//Env.Load(rutaEnv);

//Console.WriteLine(
//    $"OPENAI_LLAVE cargada: " +
//    $"{!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("OPENAI_LLAVE"))}"
//);

//Console.WriteLine(
//    $"ANTHROPIC_LLAVE cargada: " +
//    $"{!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_LLAVE"))}"
//);


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<IServicioClima, ServicioClimaOpenWeather>(client =>
{
    client.BaseAddress = new Uri("https://api.weatherapi.com/");
});

//builder.Services.AddScoped(sp => new HttpClient
//{
//    //Solo para resolver direcciones relativas.
//    BaseAddress = new Uri("https://localhost:7194/")
//});

//builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>{
//    options.UseSqlite("Data Source=midb.db");
//});

var cadena = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(cadena);

});


builder.Services.AddTransient<ServicioEvaluaCondiciones>();

builder.Services.AddTransient<ServicioObtenerCorreoFalso>();

builder.Services.AddTransient<ServicioEnviarCorreoFalso>();

builder.Services.AddTransient<IServicioPersonas, ServicioPersonasMemoria>();

builder.Services.AddKeyedScoped<IChatBot,ChatBotReal>("chat-1");

builder.Services.AddKeyedScoped<IChatBot, ChatBotRag>("chat-2");

builder.Services.AddSingleton<ServicioDocumentosEnMemoria>();

builder.Services.AddSingleton<IServicioRag, ServicioRAGAzureSearch>();

builder.Services.AddSingleton<InMemoryVectorStore>();


builder.Services.AddSingleton<ServicioIndiceRagAzureSearch>();

builder.Services.AddScoped<IVectorStore,VectorStoreClientAzureSearch>();

builder.Services.AddScoped<IRepositorioMarkdown, RepositorioMarkDownLocal>();


//Para generar los documentos o preguntas en Embeddings(vectores).

//builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
//{

//    var apiKey = builder.Configuration["OPENAI_LLAVE"]!;
//    var modeloEmbeddings = builder.Configuration["MODELO_GENERA_EMBEDDINGS"]!;

//    var cliente = new EmbeddingClient(modeloEmbeddings,apiKey);
//    return cliente.AsIEmbeddingGenerator();

//});

//Crear un Factory para que dependiedo el proveedor, me seleccione el Embedding.

builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
{

    var urlOllama = builder.Configuration["OLLAMA_API"]!;
    var modeloEmbeddings = builder.Configuration["MODELO_GENERA_EMBEDDINGS"]!;

    var cliente = new OllamaApiClient(urlOllama, modeloEmbeddings);

    return cliente;

});


builder.Services.AddTransient<IChatClientFactory , ChatClientFactory>();

builder.Services.AddControllers();
// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents(options =>
{
        options.DetailedErrors = true;
});

//IConfiguration configuration = builder.Configuration;

//var llaveOpenAI = configuration.GetValue<string>("OPENAI_LLAVE") ?? "";
//var llaveAnthropic = configuration.GetValue<string>("ANTHROPIC_LLAVE");

////Se selecciona el modelo

//var proveedorOpenAI = "openai";
//var proveedorAnthropic = "anthropic";

//////Se selecciona el proveedor
//var proveedor = args.Length > 0 ? args[0].ToLowerInvariant() : proveedorAnthropic;
//var modeloPorDefecto = proveedor == "openai" ? "gpt-5-nano" : "claude-haiku-5-5";
//var modelo = args.Length > 1 ? args[1] : modeloPorDefecto;

//builder.Services.AddSingleton<IChatClient>(sp =>
//{

//    //var cliente = proveedor switch
//    //{
//    //    "openai" => new OpenAI.Chat.ChatClient(modelo, llaveOpenAI).AsIChatClient(),

//    //    "anthropic" =>
//    //    new AnthropicClient() { ApiKey = llaveAnthropic }.AsIChatClient().AsBuilder().ConfigureOptions
//    //    (
//    //        c => c.ModelId = modelo

//    //    ).Build(),
//    //    _ => throw new InvalidOperationException($"Proveedor no encontrado")
//    //};

//    var chatClientFactory = sp.GetRequiredService<IChatClientFactory>();

//    var cliente = chatClientFactory.Modelo("claude-haiku-5-5");

//    return cliente;

//});


builder.Services.AddTransient<Tools>();

builder.Services.AddTransient<ChatOptions>(sp =>
{
    var tools = sp.GetRequiredService<Tools>();

    return new ChatOptions
    {
        Tools = tools.ObtenerTools().ToList(),
        MaxOutputTokens = 2000

    };
});

builder.Logging.AddConsole();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapControllers();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();

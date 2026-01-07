using WEB_253551_URBANOVICH.Blazor.Components;
using WEB_253551_URBANOVICH.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor Components + Interactive Server
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// твои сервисы
builder.Services.AddScoped<IDataService, DataService>();

// HttpClient к API (пример — поправь порт под свой API)
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("https://localhost:7002/");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map Razor Components + render mode
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();

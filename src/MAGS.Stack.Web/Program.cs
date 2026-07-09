using MAGS.Stack.Web;
using MAGS.Stack.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOutputCache();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var apiBaseUrl = builder.Configuration["Api:BaseUrl"];
if (!string.IsNullOrWhiteSpace(apiBaseUrl))
{
    builder.Services.AddHttpClient<WeatherApiClient>(client => client.BaseAddress = new Uri(apiBaseUrl));
}
else
{
    builder.Services.AddHttpClient<WeatherApiClient>(client =>
        client.BaseAddress = new Uri("https+http://api"));
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseOutputCache();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MAGS.Stack.Web.Client._Imports).Assembly);

app.MapDefaultEndpoints();

app.Run();

public partial class Program;

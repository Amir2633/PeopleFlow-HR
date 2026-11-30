using Microsoft.AspNetCore.Components.Web;
using MudBlazor.Services;
using PeopleFlow.ServiceDefaults;
using PeopleFlow.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

// API client with per-circuit cookie container (BFF-style).
builder.Services.AddScoped<CookieContainerHolder>();
builder.Services.AddScoped(sp =>
{
    var holder = sp.GetRequiredService<CookieContainerHolder>();
    var handler = new HttpClientHandler { CookieContainer = holder.Container, UseCookies = true };
    var client = new HttpClient(handler)
    {
        BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5099")
    };
    return client;
});
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<MeService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<PeopleFlow.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
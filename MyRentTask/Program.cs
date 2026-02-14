using MyRentTask.Components;
using MyRentTask.Services;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register HttpClient so components can `@inject HttpClient Http`.
// For server-side Blazor create a scoped HttpClient (or use AddHttpClient / named clients).
builder.Services.AddScoped(_ => new HttpClient());
builder.Services.AddHttpClient<DataService>();
builder.Services.AddHttpClient<ImagesService>();
builder.Services.AddHttpClient<PlaceEachService>();
builder.Services.AddBlazorBootstrap();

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
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

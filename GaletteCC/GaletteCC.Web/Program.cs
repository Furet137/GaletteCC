using GaletteCC.Web;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;







var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");




builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiUrl"]!) });

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<FoodService>();
builder.Services.AddScoped<JournalService>();
builder.Services.AddScoped<CatService>();


var host = builder.Build();
await host.Services.GetRequiredService<AuthService>().LoadToken();         //Loads header token every refresh
await host.RunAsync();
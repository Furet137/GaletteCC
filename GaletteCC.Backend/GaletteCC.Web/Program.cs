using GaletteCC.Web;
using GaletteCC.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;







var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");




builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiUrl"]!) });

builder.Services.AddScoped<LoginService>();


var host = builder.Build();
await host.Services.GetRequiredService<LoginService>().LoadToken();         //Loads header token every refresh
await host.RunAsync();
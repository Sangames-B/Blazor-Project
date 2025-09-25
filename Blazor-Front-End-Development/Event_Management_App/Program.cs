using Event_Easy_App.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Components.WebAssembly.ProtectedBrowserStorage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

// Register services
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<UserSessionService>();

await builder.Build().RunAsync();

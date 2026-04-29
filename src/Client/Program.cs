using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorExternalIdMultitenant.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7100";

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);
    var scopes = builder.Configuration.GetSection("AzureAd:DefaultScopes").Get<string[]>();
    if (scopes is not null)
        foreach (var s in scopes)
            options.ProviderOptions.DefaultAccessTokenScopes.Add(s);
    options.UserOptions.RoleClaim = "roles";
});

await builder.Build().RunAsync();

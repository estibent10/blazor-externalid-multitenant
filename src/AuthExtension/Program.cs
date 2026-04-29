using Azure.Identity;
using BlazorExternalIdMultitenant.AuthExtension.Services;
using Microsoft.Graph;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        var tenantId = builder.Configuration["Graph:TenantId"]
            ?? throw new InvalidOperationException("Graph:TenantId is required");
        var audience = builder.Configuration["AuthExtension:Audience"]
            ?? throw new InvalidOperationException("AuthExtension:Audience is required");

        options.Authority = $"https://login.microsoftonline.com/{tenantId}/v2.0";
        options.Audience = audience;
        options.TokenValidationParameters.ValidateIssuerSigningKey = true;
        options.TokenValidationParameters.ValidateLifetime = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddSingleton<GraphServiceClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var tenantId = config["Graph:TenantId"]!;
    var clientId = config["Graph:ClientId"]!;
    var clientSecret = config["Graph:ClientSecret"]!;

    var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
    return new GraphServiceClient(credential, ["https://graph.microsoft.com/.default"]);
});

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IRoleResolver, GraphRoleResolver>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var corsOrigins = builder.Configuration["App:CorsOrigins"];
        if (string.IsNullOrWhiteSpace(corsOrigins) || corsOrigins == "*")
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
        else
        {
            var origins = corsOrigins
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        }
    });
});

var app = builder.Build();

app.UseCors();
app.MapGet("/", (IConfiguration config) =>
{
    var clusters = config.GetSection("ReverseProxy:Clusters")
        .GetChildren()
        .ToDictionary(
            c => c.Key,
            c => c.GetSection("Destinations:destination1:Address").Value ?? string.Empty
        );

    return Results.Ok(new
    {
        Service = "RestaurantManagement.ApiGateway",
        Status = "Running",
        Environment = app.Environment.EnvironmentName,
        Clusters = clusters
    });
});

app.MapReverseProxy();
app.Run();

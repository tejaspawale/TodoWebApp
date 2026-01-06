var builder = WebApplication.CreateBuilder(args);

// Register YARP and load routes from configuration
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Map proxy endpoints
app.MapReverseProxy();

app.Run();

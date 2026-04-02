using Serilog;
using vendasLanches.API.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(30);
    options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(30);
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
builder.Services.AddAPI(builder.Configuration);
            Log.Information("Starting application 🤘");

var app = builder.Build();

// Configure the HTTP request pipeline.
//app.MapControllers();
app.UseAPI(builder.Configuration);

// Configure the HTTP request pipeline

app.Run();

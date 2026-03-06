using Microsoft.OpenApi.Models;
using SampleCoreAPI.Weather;

var builder = WebApplication.CreateBuilder(args);

// MVC Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SampleCoreAPI", Version = "v1" });
});

// HttpClient factory for outbound calls
builder.Services.AddHttpClient();

// Register the weather service (Scoped lifetime is fine)
builder.Services.AddScoped<IWeatherService, WeatherService>();

// (Optional) CORS while testing from a front-end
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();             // optional (remove if not needed)
app.MapControllers();

app.Run();
using Adapters.OmdbApiClient.Configuration;
using Adapters.OmdbApiClient.Extensions;
using MoviesApi.Middlewares;
using MoviesApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ExceptionMiddleware>();

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", false, true)
    .Build();

var settings = configuration.GetSection("OmdbApiClientAdapterSettings").Get<OmdbApiClientAdapterSettings>()!;

builder.Services.AddLogging(b => b.AddConsole());

builder.Services.AddOmdbApiClientAdapter(settings);

builder.Services.AddScoped<IMovieSearchService, MovieSearchService>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();

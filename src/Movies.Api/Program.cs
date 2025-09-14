using Adapters.MongoDb.Configuration;
using Adapters.MongoDb.Extensions;
using Adapters.OmdbApiClient.Configuration;
using Adapters.OmdbApiClient.Extensions;
using Movies.Application.Extensions;
using Movies.Application.Ports;
using MoviesApi.Auth;
using MoviesApi.Extensions;
using MoviesApi.Middlewares;
using MoviesApi.Ports;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwagger();

builder.Services.AddSingleton<ExceptionMiddleware>();

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", false, true)
    .Build();

builder.Services.AddLogging(b => b.AddConsole());

var omdbApiClientAdapterSettings = configuration.GetSection("OmdbApiClientAdapterSettings").Get<OmdbApiClientAdapterSettings>()!;
builder.Services.AddOmdbApiClientAdapter(omdbApiClientAdapterSettings);

var mongoDbAdapterSettings = configuration.GetSection("MongoDbAdapterSettings").Get<MongoDbAdapterSettings>()!;
builder.Services.AddMongoDbAdapter(mongoDbAdapterSettings);

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<IClientInfoProvider, HttpContextClientInfoProvider>();
builder.Services.AddApplication();

builder.Services.AddSingleton<IApiKeyStore, AppSettingsApiKeyStore>();
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = ApiKeyAuthenticationOptions.DefaultScheme;
        options.DefaultChallengeScheme = ApiKeyAuthenticationOptions.DefaultScheme;
    })
    .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationOptions.DefaultScheme, options => { });

builder.Services.AddAuthorization();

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

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

using Api;
using Application.Interfaces;
using Application.Interfaces.Nrx;
using Infrastructure.Services.Nrx;
using Infrustructure.Configurations;
using Infrustructure.Services;
using Infrustructure.Services.Nrx;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using psdAdapter.Extensions;
using psdAdapter.SpecialRepository;
using Asp.Versioning;

var builder = WebApplication.CreateBuilder(args);
string projectName = "Print";
builder.Services.AddScoped<IApiLogService, ApiLogService>();
bool IsHsp = false;
bool IsDevelopment = true;
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.InitialConfig(builder.Configuration, projectName, true, IsHsp);
string iniPath = Path.Combine(builder.Environment.ContentRootPath, "App_data", "psd.ini");
builder.Services.AddSingleton<IIniReader>(sp => new IniReader(iniPath));

builder.Services.Configure<NrxOptions>(
    builder.Configuration.GetSection("Nrx"));

builder.Services.AddHttpClient<INrxApiClient, NrxApiClient>(
    (sp, client) =>
    {
        var options = sp.GetRequiredService
            <IOptions<NrxOptions>>().Value;

        client.BaseAddress = new Uri(options.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(60);
    });

builder.Services.AddScoped<NrxHeaderProvider>();
builder.Services.AddScoped<INrxService, NrxService>();
builder.Services.AddSingleton<INrxDailyKeyProvider, NrxDailyKeyProvider>();


builder.Services.AddApiVersioning();
builder.Services
    .AddApiVersioning(options =>
    {
        options.ReportApiVersions = true;
    })
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });
var app = builder.Build();
app.IntializeConfig(projectName, IsDevelopment);
nRxEndpoint.Implement(app);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRequestResponseLogging();
app.UseAuthentication();
app.UseAuthorization();
app.IntializeMildware();
app.Run();


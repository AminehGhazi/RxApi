using Application.Interfaces;
using Infrustructure.Configurations;
using Infrustructure.Services;
using psdAdapter.Extensions;
using psdAdapter.SpecialRepository;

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
var app = builder.Build();
app.IntializeConfig(projectName, IsDevelopment);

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


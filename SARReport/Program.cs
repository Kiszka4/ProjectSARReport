using Microsoft.EntityFrameworkCore;
using ProjectSARReport.Data;
using ProjectSARReport.Options;
using ProjectSARReport.Services;
using ProjectSARReport.Services.Rules;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<RiskOptions>(builder.Configuration.GetSection("Risk"));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRiskRule, HighValueRule>();
builder.Services.AddScoped<IRiskRule, WatchlistRule>();
builder.Services.AddScoped<IRiskRule, HighFrequencyRule>();
builder.Services.AddScoped<IRiskRule, StructuringRule>();
builder.Services.AddScoped<IRiskRule, MultipleRecipientsRule>();

builder.Services.AddScoped<IRiskAnalysisService, RiskAnalysisService>();

builder.Services.AddScoped<ISARService, SARService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

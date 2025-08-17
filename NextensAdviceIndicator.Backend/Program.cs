using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NextensAdviceIndicator.Backend.Maps;
using NextensAdviceIndicator.Core.Services;
using NextensAdviceIndicator.Infrastructure;


WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<DataFolderOptions>(builder.Configuration.GetSection("Data"));
builder.Services.AddSingleton<IBlobRepository, FileBlobRepository>();
builder.Services.AddSingleton<IWealthTaxReportService, WealthTaxReportService>();
builder.Services.AddSingleton<IPropertyGrowthReportService, PropertyGrowthReportService>();
builder.Services.AddSingleton<IIncomeVolatilityReportService, IncomeVolatilityReportService>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// for CORS support
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsForLocalAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseCors("CorsForLocalAngular");
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapData();
}

// add mapping for reports
app.MapWealthReports();
app.MapPropertyGrowthReports();

// not implemented yet
//app.MapIncomeVolatilityReports();

app.Run();

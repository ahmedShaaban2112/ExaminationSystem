using AspNetCoreRateLimit;
using ExaminationSystem.Models;
using ExaminationSystem.Repositories;
using ExaminationSystem.Service;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration;

Log.Logger = new LoggerConfiguration()
   // .ReadFrom.Configuration(config)
    .WriteTo.Seq("http://localhost:5341")
    .WriteTo.MSSqlServer(
        connectionString: config.GetConnectionString("DefaultConnection"),
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions { TableName = "Logs", AutoCreateSqlTable = true })
    .CreateLogger();

builder.Host.UseSerilog();
    

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddScoped<GenericRepository>();
builder.Services.AddScoped<QuestionRepository>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<RabbitMqPublisherService>();
builder.Services.AddScoped<ExamRepository>();
builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection("RabbitMQ"));
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(config.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();   

builder.Services.AddStackExchangeRedisCache(opt =>
{
    opt.Configuration = "redis-18825.c267.us-east-1-4.ec2.cloud.redislabs.com:18825,Password=SM4NHQoFEfSQnSmHWAu8aOiU4Elh8PWP";
    opt.InstanceName = "ExaminationSystem";
});
    
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

app.UseIpRateLimiting();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseSerilogRequestLogging();

app.MapControllers();

app.Run();

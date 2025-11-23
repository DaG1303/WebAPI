using Applications.Services;
using Core.Abstractions;
using DataAccess;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
try
{
    var builder = WebApplication.CreateBuilder(args);


    builder.Services.AddLogging();
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    

    builder.Services.AddDbContext<ApplicationContext>(
        context =>
        {
            context.UseNpgsql(builder.Configuration
                .GetConnectionString("NoteDbContext"));
    });

    builder.Services.AddScoped<INoteService, NoteService>();
    builder.Services.AddScoped<INoteRepository, NoteRepository>();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch(Exception exeption)
{
    logger.Error(exeption, "Stopped program because of exception");
    throw;
}
finally
{
    LogManager.Shutdown();
}
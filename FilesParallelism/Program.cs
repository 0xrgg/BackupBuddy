using BackupBuddy;
using BackupBuddy.Util;
using LiteBus.Commands;
using LiteBus.Events;
using LiteBus.Extensions.Microsoft.DependencyInjection;
using LiteBus.Queries;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

if (!ArgsParser.TryParse(args, out var source, out var destination))
    return 1;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddLiteBus(bus =>
{
    bus.AddCommandModule(commands =>
        commands.RegisterFromAssembly(typeof(Program).Assembly));

    bus.AddQueryModule(queries =>
        queries.RegisterFromAssembly(typeof(Program).Assembly));

    bus.AddEventModule(events =>
        events.RegisterFromAssembly(typeof(Program).Assembly));
});

builder.Services.AddSingleton<FilesOrchestrator>();

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Initializing archiver...");

var orchestrator = host.Services.GetRequiredService<FilesOrchestrator>();

await orchestrator.RunAsync(source, destination);

return 0;


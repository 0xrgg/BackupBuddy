using LiteBus.Events.Abstractions;
using Microsoft.Extensions.Logging;

namespace BackupBuddy.Features.Copying
{
    public sealed class OnProcessCompleteEvent : IEvent
    {
        public required TimeSpan ElapsedTime { get; set; }
        public required int DirsCreated { get; set; }
        public required int FilesCreated { get; set; }
    }

    public sealed class OnProcessCompleteEventHandler(ILogger<OnProcessCompleteEventHandler> logger)
        : IEventHandler<OnProcessCompleteEvent>
    {
        private readonly ILogger<OnProcessCompleteEventHandler> _logger = logger;

        public Task HandleAsync(OnProcessCompleteEvent message, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Operation took {ElapsedSeconds:F2} seconds ({ElapsedMinutes:F2} mins)",
                message.ElapsedTime.TotalSeconds,
                message.ElapsedTime.TotalMinutes);
            _logger.LogInformation("Total directories created: {DirsCreated}", message.DirsCreated);
            _logger.LogInformation("Total files created: {FilesCreated}", message.FilesCreated);

            return Task.CompletedTask;
        }
    }
}

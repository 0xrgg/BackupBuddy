using BackupBuddy.Models;
using LiteBus.Events.Abstractions;
using Microsoft.Extensions.Logging;

namespace BackupBuddy.Features.Copying
{
    public sealed class OnCopiedEvent : IEvent
    {
        public required SystemEntity Entity { get; set; }
        public required bool IsDirectory { get; set; }
    }

    public sealed class OnCopiedEventHandler(ILogger<OnCopiedEventHandler> logger) 
        : IEventHandler<OnCopiedEvent>
    {
        private readonly ILogger<OnCopiedEventHandler> _logger = logger;

        public Task HandleAsync(OnCopiedEvent message, CancellationToken cancellationToken = default)
        {
            if (message.IsDirectory)
                _logger.LogInformation("[Directory] {DestinationPath} [created]", message.Entity.DestinationPath);
            else
                _logger.LogInformation("[File] {DestinationPath} [created/updated]", message.Entity.DestinationPath);

            return Task.CompletedTask;
        }
    }
}

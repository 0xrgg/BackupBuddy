using BackupBuddy.Models;
using BackupBuddy.Util;
using LiteBus.Commands.Abstractions;
using LiteBus.Events.Abstractions;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BackupBuddy.Features.Copying
{
    public sealed class RunCopyCommand : ICommand
    {
        public required IEnumerable<SystemDirectory> FileTree { get; set; }
    }

    public sealed class RunCopyCommandHandler(
        IEventMediator evtMediator,
        ILogger<RunCopyCommandHandler> logger)
        : ICommandHandler<RunCopyCommand>
    {
        private readonly IEventMediator _evtMediator = evtMediator;
        private readonly ILogger<RunCopyCommandHandler> _logger = logger;

        private readonly TaskPool<SystemFile, CopyStats, bool> TaskPool = new TaskPool<SystemFile, CopyStats, bool>(8);

        public async Task HandleAsync(RunCopyCommand message, CancellationToken cancellationToken = default)
        {
            var stats = new CopyStats();
            var clock = Stopwatch.StartNew();

            foreach (var root in message.FileTree)
            {
                await CopyTreeAsync(root, stats, cancellationToken);
            }

            clock.Stop();

            await _evtMediator.PublishAsync(new OnProcessCompleteEvent
            {
                ElapsedTime = clock.Elapsed,
                DirsCreated = stats.DirectoriesCreated,
                FilesCreated = stats.FilesCopied
            }, cancellationToken);
        }

        private async Task CopyTreeAsync(SystemDirectory root, CopyStats stats, CancellationToken ct)
        {
            // GetDirectories already flattens the whole tree, so no further recursion is needed.
            var directories = GetDirectories(root).ToList();

            // Create all destination directories first so files have somewhere to land.
            foreach (var dir in directories)
            {
                if (Directory.Exists(dir.DestinationPath))
                    continue;

                Directory.CreateDirectory(dir.DestinationPath);
                stats.RecordDirectoryCreated();

                await _evtMediator.PublishAsync(
                    new OnCopiedEvent { Entity = dir, IsDirectory = true }, ct);
            }

            var files = directories
                .SelectMany(d => d.Files)
                .Where(NeedsCopy)
                .ToList();

            await TaskPool.RunAsync(files, stats, CopyFileAsync, ct);
        }

        private async Task<bool> CopyFileAsync(SystemFile file, CopyStats stats)
        {
            try
            {
                File.Copy(file.FullPath, file.DestinationPath, overwrite: true);
                stats.RecordFileCopied();

                await _evtMediator.PublishAsync(
                    new OnCopiedEvent { Entity = file, IsDirectory = false });

                return true;
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "Failed to copy file {FullPath}", file.FullPath);
                return false;
            }
        }

        private static bool NeedsCopy(SystemFile file) =>
            !File.Exists(file.DestinationPath) ||
            File.GetLastWriteTimeUtc(file.FullPath) > File.GetLastWriteTimeUtc(file.DestinationPath);

        private static IEnumerable<SystemDirectory> GetDirectories(SystemDirectory root)
        {
            yield return root;

            foreach (var child in root.SubDirectories)
            {
                foreach (var directory in GetDirectories(child))
                    yield return directory;
            }
        }
    }
}

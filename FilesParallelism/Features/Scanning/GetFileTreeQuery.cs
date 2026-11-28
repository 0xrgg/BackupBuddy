using BackupBuddy.Models;
using LiteBus.Queries.Abstractions;
using Microsoft.Extensions.Logging;

namespace BackupBuddy.Features.Scanning
{
    public sealed class GetFileTreeQuery : IQuery<IEnumerable<SystemDirectory>>
    {
        public required string Path;
        public required string Destination;
    }

    public sealed class GetFileTreeQueryHandler(ILogger<GetFileTreeQueryHandler> logger) 
        : IQueryHandler<GetFileTreeQuery, IEnumerable<SystemDirectory>>
    {
        private const int MaxConcurrentScans = 2;

        private readonly ILogger<GetFileTreeQueryHandler> _logger = logger;

        public async Task<IEnumerable<SystemDirectory>> HandleAsync(GetFileTreeQuery message, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating file tree for {Path}...", message.Path);

            // One limiter shared by the whole scan, so the cap is global rather than per tree level.
            using var limiter = new SemaphoreSlim(MaxConcurrentScans);

            var root = await ScanDirectoryAsync(message.Path, message.Destination, limiter, cancellationToken);

            return [root];
        }

        private async Task<SystemDirectory> ScanDirectoryAsync(
            string path, string destinationPath, SemaphoreSlim limiter, CancellationToken ct)
        {
            var directory = new DirectoryInfo(path);

            // Only hold a slot while touching the disk. Holding it while awaiting children
            // would deadlock once the tree is deeper than MaxConcurrentScans.
            List<FileSystemInfo> entries;
            await limiter.WaitAsync(ct);
            try
            {
                _logger.LogInformation("Scanning {Path}...", path);
                entries = directory.EnumerateFileSystemInfos().ToList();
            }
            finally
            {
                limiter.Release();
            }

            var files = entries
                .OfType<FileInfo>()
                .Select(f => new SystemFile
                {
                    Attributes = f.Attributes,
                    FullPath = f.FullName,
                    IsFile = true,
                    LastModified = f.LastWriteTimeUtc,
                    Name = f.Name,
                    Root = Path.GetPathRoot(f.FullName) ?? string.Empty,
                    Size = f.Length,
                    DestinationPath = Path.Join(destinationPath, f.Name)
                })
                .ToList();

            var children = await Task.WhenAll(entries
                .OfType<DirectoryInfo>()
                .Select(d => Task.Run(() => ScanDirectoryAsync(d.FullName, Path.Join(destinationPath, d.Name), limiter, ct), ct)));

            return new SystemDirectory
            {
                Name = directory.Name,
                Attributes = directory.Attributes,
                Files = files,
                FullPath = directory.FullName,
                IsDirectory = true,
                LastModified = directory.LastWriteTimeUtc,
                Root = Path.GetPathRoot(directory.FullName) ?? string.Empty,
                SubDirectories = children,
                DestinationPath = destinationPath
            };
        }
    }
}

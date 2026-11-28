namespace BackupBuddy.Models
{
    /// <summary>
    /// Thread-safe counters for a copy run.
    /// </summary>
    public sealed class CopyStats
    {
        private int _directoriesCreated;
        private int _filesCopied;

        public int DirectoriesCreated => _directoriesCreated;
        public int FilesCopied => _filesCopied;

        public void RecordDirectoryCreated() => Interlocked.Increment(ref _directoriesCreated);
        public void RecordFileCopied() => Interlocked.Increment(ref _filesCopied);
    }
}

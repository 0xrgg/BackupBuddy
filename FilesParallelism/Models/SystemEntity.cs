namespace BackupBuddy.Models
{
    public abstract class SystemEntity
    {
        public required string Name { get; set; }
        public DateTime LastModified { get; set; }
        public FileAttributes Attributes { get; set; }
        public required string FullPath { get; set; }
        public required string Root { get; set; }
        public required string DestinationPath { get; set; }
    }
}
namespace BackupBuddy.Models
{
    public class SystemDirectory : SystemEntity
    {
        public required List<SystemFile> Files { get; set; }
        public required IEnumerable<SystemDirectory> SubDirectories { get; set; }
        public bool IsDirectory { get; set; }
    }
}
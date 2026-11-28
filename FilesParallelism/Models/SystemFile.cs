namespace BackupBuddy.Models
{
    public class SystemFile : SystemEntity
    {
        public bool IsFile { get; set; }
        public long Size { get; set; }
    }
}
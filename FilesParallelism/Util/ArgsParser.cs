namespace BackupBuddy.Util
{
    public static class ArgsParser
    {
        public static bool TryParse(string[] args, out string source, out string destination)
        {
            source = string.Empty;
            destination = string.Empty;

            if (args.Length != 2)
            {
                Console.Error.WriteLine(
                    "Usage: backupbuddy <source-dir> <destination-dir>");

                return false;
            }

            if (!Directory.Exists(args[0]))
            {
                Console.Error.WriteLine($"Source dir does not exist: {args[0]}");
                return false;
            }

            source = args[0];
            destination = args[1];

            return true;
        }
    }
}

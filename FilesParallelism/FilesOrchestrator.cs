using BackupBuddy.Features.Copying;
using BackupBuddy.Features.Scanning;
using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;

namespace BackupBuddy
{
    public class FilesOrchestrator(
        IQueryMediator queryMediator,
        ICommandMediator cmdMediator)
    {
        private readonly IQueryMediator _queryMediator = queryMediator;
        private readonly ICommandMediator _cmdMediator = cmdMediator;

        public async Task RunAsync(string targetDirectory, string destinationDirectory)
        {
            var fileTree = await _queryMediator.QueryAsync(new GetFileTreeQuery { Path = targetDirectory, Destination = Path.GetFullPath(destinationDirectory) });

            await _cmdMediator.SendAsync(new RunCopyCommand() { FileTree = fileTree });
        }
    }
}

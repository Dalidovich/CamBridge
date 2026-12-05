namespace CamBridge.Models;

public enum LibraryAddOutcome
{
    Added,
    AlreadyAdded,
    Full
}

public sealed record LibraryAddResult(LibraryAddOutcome Outcome, LibraryFrame? Frame);

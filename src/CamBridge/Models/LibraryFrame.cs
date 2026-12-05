namespace CamBridge.Models;

public sealed record LibraryFrame(int Id, byte[] Data, DateTimeOffset LockedAt, DateTimeOffset AddedAt);

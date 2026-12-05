using CamBridge.Configuration;
using CamBridge.Models;

namespace CamBridge.Services;

public sealed class FrameLibrary
{
    public const int Capacity = MediaLimits.LibraryCapacity;

    private readonly object sync = new();
    private readonly List<LibraryFrame> frames = [];
    private int nextId = 1;
    private bool completed;

    public event Action? Changed;

    public int Count
    {
        get
        {
            lock (sync)
            {
                return frames.Count;
            }
        }
    }

    public LibraryAddResult TryAdd(byte[] data, DateTimeOffset lockedAt)
    {
        LibraryFrame frame;
        lock (sync)
        {
            if (completed || frames.Count >= Capacity)
            {
                return new LibraryAddResult(LibraryAddOutcome.Full, null);
            }

            if (frames.Any(item => ReferenceEquals(item.Data, data)))
            {
                return new LibraryAddResult(LibraryAddOutcome.AlreadyAdded, null);
            }

            frame = new LibraryFrame(nextId++, data, lockedAt, DateTimeOffset.Now);
            frames.Add(frame);
        }

        Changed?.Invoke();
        return new LibraryAddResult(LibraryAddOutcome.Added, frame);
    }

    public IReadOnlyList<LibraryFrame> GetAll()
    {
        lock (sync)
        {
            return frames.ToArray();
        }
    }

    public LibraryFrame? Get(int id)
    {
        lock (sync)
        {
            return frames.Find(item => item.Id == id);
        }
    }

    public bool Remove(int id)
    {
        lock (sync)
        {
            if (frames.RemoveAll(item => item.Id == id) == 0)
            {
                return false;
            }
        }

        Changed?.Invoke();
        return true;
    }

    public int Clear()
    {
        int removed;
        lock (sync)
        {
            removed = frames.Count;
            frames.Clear();
        }

        if (removed > 0)
        {
            Changed?.Invoke();
        }

        return removed;
    }

    public void Complete()
    {
        lock (sync)
        {
            completed = true;
            frames.Clear();
        }
    }
}

namespace Andre.Memory;

/// <summary>Access to a game's memory: another process (<see cref="GameProcess"/>) or the one this code runs in (<see cref="LocalMemory"/>).</summary>
public interface IMemory
{
    /// <summary>Where the game's executable is loaded</summary>
    nint ImageBase { get; }

    /// <summary>Fills <paramref name="buffer"/> from <paramref name="address"/>; false when any of it can't be read</summary>
    bool TryRead(nint address, Span<byte> buffer);

    /// <summary>Writes <paramref name="data"/> to <paramref name="address"/>; false when it can't be written</summary>
    bool TryWrite(nint address, ReadOnlySpan<byte> data);
}

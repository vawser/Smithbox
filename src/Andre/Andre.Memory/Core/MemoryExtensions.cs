using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Andre.Memory;

/// <summary>
/// Typed reads and writes. The pointers belong to the game: outside its process they can't be dereferenced, but taking the
/// address of a field is only arithmetic, so <c>memory.Read(&amp;player->PlayerGameData)</c> works anywhere.
/// </summary>
public static unsafe class MemoryExtensions
{
    /// <summary>The value at <paramref name="address"/></summary>
    /// <exception cref="MemoryAccessException">The address can't be read, null included</exception>
    public static T Read<T>(this IMemory memory, T* address) where T : unmanaged =>
        memory.TryRead(address, out var value) ? value : throw new MemoryAccessException((nint)address, sizeof(T), false);

    /// <summary>The value at <paramref name="address"/>, or false when it can't be read</summary>
    public static bool TryRead<T>(this IMemory memory, T* address, out T value) where T : unmanaged
    {
        value = default;
        return address != null && memory.TryRead((nint)address, MemoryMarshal.AsBytes(new Span<T>(ref value)));
    }

    /// <summary>The pointer stored at <paramref name="address"/>, which may be null</summary>
    /// <exception cref="MemoryAccessException">The address can't be read, null included</exception>
    public static T* ReadPointer<T>(this IMemory memory, T** address) where T : unmanaged => (T*)memory.Read((nint*)address);

    /// <summary>Consecutive values from <paramref name="address"/></summary>
    /// <exception cref="MemoryAccessException">Part of the range can't be read</exception>
    public static T[] ReadArray<T>(this IMemory memory, T* address, int count) where T : unmanaged
    {
        var values = new T[count];
        if (count > 0 && !memory.TryRead((nint)address, MemoryMarshal.AsBytes(values.AsSpan())))
            throw new MemoryAccessException((nint)address, (long)count * sizeof(T), false);
        return values;
    }

    /// <summary>Sets the value at <paramref name="address"/>, usually one field: <c>memory.Write(&amp;data->Level, 50u)</c></summary>
    /// <exception cref="MemoryAccessException">The address can't be written, null included</exception>
    public static void Write<T>(this IMemory memory, T* address, T value) where T : unmanaged
    {
        if (address == null || !memory.TryWrite((nint)address, MemoryMarshal.AsBytes(new ReadOnlySpan<T>(in value))))
            throw new MemoryAccessException((nint)address, sizeof(T), true);
    }

    /// <summary>The address of something in the executable, given relative to the image base as the layouts do</summary>
    public static nint At(this IMemory memory, uint rva) => memory.ImageBase + (nint)rva;
}

/// <summary>Memory of the game couldn't be read or written.</summary>
public sealed class MemoryAccessException(nint address, long length, bool write)
    : Exception($"Could not {(write ? "write" : "read")} {length} bytes at 0x{address:X}")
{
    public nint Address { get; } = address;
}

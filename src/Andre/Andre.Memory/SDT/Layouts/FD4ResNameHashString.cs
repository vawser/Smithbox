using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4BasicHashString&lt;FD4::FD4ResNameHashStringTraits&gt;. Name of a resource together with its hash</summary>
[GameClass("FD4::FD4BasicHashString<FD4::FD4ResNameHashStringTraits>", Vtable = 0x299C8C0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4ResNameHashString
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the name</summary>
    [FieldOffset(0x8)]
    [Source("4E64F0 makes the hash from it")]
    public nint NameAllocator;

    /// <summary>The name, if NameCapacity is 7; else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x10)]
    [Source("4E64F0 makes the hash from it")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the name</summary>
    [FieldOffset(0x20)]
    [Source("4E64F0 makes the hash from it")]
    public ulong NameLength;

    /// <summary>Most letters the buffer of the name can hold; 7 while it is kept inside</summary>
    [FieldOffset(0x28)]
    [Source("4E64F0 makes the hash from it")]
    public ulong NameCapacity;

    /// <summary>Hash of the name; case and the kind of slash do not matter</summary>
    [FieldOffset(0x38)]
    [Source("4E64F0 makes it from the text when IsHashOutdated is set")]
    public uint Hash;

    /// <summary>True if the name has changed since the hash was made</summary>
    [FieldOffset(0x3C)]
    [Source("4E64F0 tests it and clears it once the hash is made")]
    public bool IsHashOutdated;
}

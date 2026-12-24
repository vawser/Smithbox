using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4BasicHashString&lt;FD4::FD4ResNameHashStringTraits&gt;. Name of a resource together with its hash</summary>
[GameClass("FD4::FD4BasicHashString<FD4::FD4ResNameHashStringTraits>", Vtable = 0x29D6718, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4ResNameHashString
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The name</summary>
    [FieldOffset(0x8)]
    [Source("string constructed here; the hash is made from it")]
    public DLString Text;

    /// <summary>Hash of the name; case and the kind of slash do not matter</summary>
    [FieldOffset(0x38)]
    [Source("made from the text when IsHashOutdated is set")]
    public uint Hash;

    /// <summary>True if the name has changed since the hash was made</summary>
    [FieldOffset(0x3C)]
    [Source("tested before Hash is read, cleared after the hash is made")]
    public bool IsHashOutdated;
}

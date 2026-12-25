using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4BasicHashString&lt;FD4::FD4ResNameHashStringTraits&gt;. Name of a resource together with its hash</summary>
[GameClass("FD4::FD4BasicHashString<FD4::FD4ResNameHashStringTraits>", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4ResNameHashString
{
    /// <summary>The name</summary>
    [FieldOffset(0x8)]
    [Source("321FCB0 takes the text of a resource's name from here, with the capacity test of a string")]
    public DLString Text;

    /// <summary>Hash of the text</summary>
    [FieldOffset(0x38)]
    [Source("254AD0 makes it from the text while IsHashOutdated is set and returns it for the look-up 323A720; constructor 327FD90 stores 0")]
    public uint Hash;

    /// <summary>True if Hash does not belong to the text yet</summary>
    [FieldOffset(0x3C)]
    [Source("constructor 327FD90 sets it; 254AD0 makes the hash anew while it is set and clears it")]
    public bool IsHashOutdated;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventStateImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjEventStateImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3)]
public unsafe struct SprjEventStateImplement
{
    /// <summary>Not named yet. Seen: returned by 677BD0; set to argument rdx.</summary>
    [FieldOffset(0x0)]
    public byte Unk_0;

    /// <summary>Not named yet. Seen: returned by 678420.</summary>
    [FieldOffset(0x2)]
    public byte Unk_2;
}

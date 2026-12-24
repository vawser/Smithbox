using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehTimeActAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehTimeActAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjHkBehTimeActAdapterImplement
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}

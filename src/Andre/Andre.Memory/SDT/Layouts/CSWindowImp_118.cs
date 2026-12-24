using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSWindowImp points to at 0x118. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::CSWindowImp+118")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSWindowImp_118
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}

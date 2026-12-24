using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFileImp points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjFileImp+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct SprjFileImp_20
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x90)]
    public ulong Unk_90;
}

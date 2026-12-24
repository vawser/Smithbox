using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjFileImp points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjFileImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1EC)]
public unsafe struct SprjFileImp_10
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x1EB)]
    public byte Unk_1EB;
}

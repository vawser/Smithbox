using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::FrpgNetManImp points to at 0xBE8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::FrpgNetManImp+BE8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x350)]
public unsafe struct FrpgNetMan_BE8
{
    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x348)]
    public byte Unk_348;

    [FieldOffset(0x349)]
    public byte Unk_349;

    [FieldOffset(0x34C)]
    public float Unk_34C;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjBulletManagerImp points to at 0x48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4420)]
public unsafe struct SprjBulletManager_48
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x4410)]
    public byte Unk_4410;

    [FieldOffset(0x4418)]
    public SprjBulletManager_48* Unk_4418;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSBulletManagerImp points to at 0x48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSBulletManagerImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4220)]
public unsafe struct CSBulletManager_48
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x4210)] public byte Unk_4210;
    [FieldOffset(0x4218)] public CSBulletManager_48* Unk_4218;
}

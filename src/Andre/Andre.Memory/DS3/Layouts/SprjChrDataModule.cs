using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrDataModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjChrDataModule", Vtable = 0x289D918)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct SprjChrDataModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xD8)]
    [Source("state machine 1000 HP取得")]
    public int Hp;

    [FieldOffset(0xDC)]
    [Source("inferred from its place between HP and FP; not traced")]
    public int MaxHp;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    [Source("state machine 2016 MP取得")]
    public int Fp;

    [FieldOffset(0xF0)]
    [Source("state machine 1001 スタミナ取得")]
    public int Stamina;

    [FieldOffset(0xF4)]
    [Source("state machine 2010 最大スタミナ取得")]
    public int MaxStamina;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}

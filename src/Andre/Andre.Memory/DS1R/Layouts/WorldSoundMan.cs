using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldSoundManImp</summary>
[GameClass("NS_FRPG::WorldSoundManImp", Vtable = 0x1343AB0, Size = 0x910)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x910)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x8F8)]
    public ulong Unk_8F8;
}

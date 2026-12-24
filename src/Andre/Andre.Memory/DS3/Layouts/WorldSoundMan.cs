using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldSoundManImp</summary>
[GameClass("NS_SPRJ::WorldSoundManImp", Vtable = 0x27E7070, Size = 0xDF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDF0)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x14)]
    public int Unk_14;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0xDD8)]
    public ulong Unk_DD8;
}

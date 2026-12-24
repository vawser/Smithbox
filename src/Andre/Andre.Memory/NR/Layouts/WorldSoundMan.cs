using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldSoundManImp</summary>
[GameClass("CS::WorldSoundManImp", Vtable = 0x2C83848, Size = 0x4300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4300)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x1C)] public int Unk_1C;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public int Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public int Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public WorldBlockSound* WorldBlockSound;
    [FieldOffset(0x3E90)] public ulong Unk_3E90;
    [FieldOffset(0x3F80)] public int Unk_3F80;
    [FieldOffset(0x3F88)] public ulong Unk_3F88;
    [FieldOffset(0x3F90)] public ulong Unk_3F90;
    [FieldOffset(0x3F98)] public ulong Unk_3F98;
    [FieldOffset(0x4008)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x4240)] public ulong Unk_4240;
    [FieldOffset(0x4248)] public ulong Unk_4248;
    [FieldOffset(0x42E0)] public ulong Unk_42E0;
    [FieldOffset(0x42E8)] public ulong Unk_42E8;
}

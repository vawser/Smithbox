using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldSoundManImp</summary>
[GameClass("CS::WorldSoundManImp", Vtable = 0x2B5E850, Size = 0x5FA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5FA0)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x1C)] public int Unk_1C;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x5C20)] public uint Unk_5C20;
    [FieldOffset(0x5C28)] public WorldSoundMan_5C28* Unk_5C28;
    [FieldOffset(0x5C30)] public WorldSoundMan_5C30* Unk_5C30;
    [FieldOffset(0x5C38)] public WorldSoundMan_5C38* Unk_5C38;
    [FieldOffset(0x5CA8)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x5EE0)] public ulong Unk_5EE0;
    [FieldOffset(0x5EE8)] public ulong Unk_5EE8;
    [FieldOffset(0x5F80)] public ulong Unk_5F80;
    [FieldOffset(0x5F88)] public ulong Unk_5F88;
}

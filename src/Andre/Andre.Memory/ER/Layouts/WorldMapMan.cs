using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapManImp</summary>
[GameClass("CS::WorldMapManImp", Vtable = 0x2A94A88, Size = 0x19FB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19FB0)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public int Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public WorldBlockMap* WorldBlockMap;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public int Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x19F50)] public ulong Unk_19F50;
    [FieldOffset(0x19F58)] public ulong Unk_19F58;
    [FieldOffset(0x19F68)] public ulong Unk_19F68;
    [FieldOffset(0x19F70)] public ulong Unk_19F70;
    [FieldOffset(0x19F78)] public ulong Unk_19F78;
    [FieldOffset(0x19F80)] public float Unk_19F80;
    [FieldOffset(0x19FA8)] public byte Unk_19FA8;
}

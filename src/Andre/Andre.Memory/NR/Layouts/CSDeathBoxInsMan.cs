using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDeathBoxInsManImpl</summary>
[GameClass("CS::CSDeathBoxInsManImpl", Vtable = 0x2C1C760, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSDeathBoxInsMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public CSDisplayGhost* DisplayGhost;
    [FieldOffset(0x70)] public uint Unk_70;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public float Unk_88;
    [FieldOffset(0x8C)] public byte Unk_8C;
}

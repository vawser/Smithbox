using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRegulationManagerImp</summary>
[GameClass("CS::CSRegulationManagerImp", Vtable = 0x2BDDFB0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x5C)] public byte Unk_5C;
    [FieldOffset(0x89)] public byte Unk_89;
}

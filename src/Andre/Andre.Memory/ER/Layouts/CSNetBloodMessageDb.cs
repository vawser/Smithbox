using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetBloodMessageDb</summary>
[GameClass("CS::CSNetBloodMessageDb", Vtable = 0x29CEC68, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct CSNetBloodMessageDb
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public uint Unk_58;

    /// <summary>Points to a CS::BloodMessageInsMan</summary>
    [FieldOffset(0x60)] public nint BloodMessageInsMan;

    /// <summary>Points to a CS::BloodMessageInsMan</summary>
    [FieldOffset(0x68)] public nint BloodMessageInsMan_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public uint Unk_88;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
}

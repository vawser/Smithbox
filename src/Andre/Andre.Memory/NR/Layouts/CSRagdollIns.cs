using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRagdollIns</summary>
[GameClass("CS::CSRagdollIns", Vtable = 0x2C9F160, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSRagdollIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA)] public byte Unk_A;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public CSPhysicsAppendData PhysicsAppendData;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public uint Unk_100;
    [FieldOffset(0x114)] public byte Unk_114;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x250)] public byte Unk_250;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::RumbleManImp</summary>
[GameClass("CS::RumbleManImp", Vtable = 0x2A5FAE0, Size = 0x5270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5270)]
public unsafe struct RumbleMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x5010)] public uint Unk_5010;
    [FieldOffset(0x5014)] public ushort Unk_5014;
    [FieldOffset(0x5218)] public ulong Unk_5218;
    [FieldOffset(0x5228)] public ulong Unk_5228;
    [FieldOffset(0x5230)] public ulong Unk_5230;
    [FieldOffset(0x5258)] public byte Unk_5258;
    [FieldOffset(0x5260)] public ulong Unk_5260;
}

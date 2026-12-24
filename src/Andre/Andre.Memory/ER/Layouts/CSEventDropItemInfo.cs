using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventDropItemInfo</summary>
[GameClass("CS::CSEventDropItemInfo", Vtable = 0x2A77978, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSEventDropItemInfo
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x3C)] public byte Unk_3C;
}

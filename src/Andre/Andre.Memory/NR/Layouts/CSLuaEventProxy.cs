using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLuaEventProxy</summary>
[GameClass("CS::CSLuaEventProxy", Vtable = 0x2C259F0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSLuaEventProxy
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public CSLuaEventMsgMap LuaEventMsgMap;
    [FieldOffset(0x52)] public byte Unk_52;
    [FieldOffset(0x53)] public byte Unk_53;
    [FieldOffset(0x54)] public byte Unk_54;
    [FieldOffset(0x55)] public byte Unk_55;
    [FieldOffset(0x58)] public uint Unk_58;
}

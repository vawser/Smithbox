using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjLuaEventProxy</summary>
[GameClass("NS_SPRJ::SprjLuaEventProxy", Vtable = 0x2775760, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct SprjLuaEventProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public SprjLuaEventMsgMap LuaEventMsgMap;

    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x51)]
    public byte Unk_51;

    [FieldOffset(0x52)]
    public byte Unk_52;

    [FieldOffset(0x53)]
    public byte Unk_53;

    [FieldOffset(0x54)]
    public uint Unk_54;
}

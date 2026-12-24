using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DbgMenuMan</summary>
[GameClass("NS_FRPG::DbgMenuMan", Vtable = 0xD6341C, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DbgMenuMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_CAddress;
    public readonly DbgMenuMan_C* Unk_C => (DbgMenuMan_C*)Unk_CAddress;

    [FieldOffset(0x10)]
    public uint Unk_10Address;
    public readonly DbgMenuMan_10_4* Unk_10 => (DbgMenuMan_10_4*)Unk_10Address;
}

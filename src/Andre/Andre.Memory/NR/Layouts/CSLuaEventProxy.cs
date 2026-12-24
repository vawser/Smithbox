using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLuaEventProxy. What the Lua event scripts call to act on the game.</summary>
[GameClass("CS::CSLuaEventProxy", Vtable = 0x2C259F0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSLuaEventProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    [Source("constructor builds it here")]
    public CSLuaEventMsgMap MessageMap;

    [FieldOffset(0x52)]
    public byte Unk_52;

    [FieldOffset(0x53)]
    public byte Unk_53;

    [FieldOffset(0x54)]
    public byte Unk_54;

    /// <summary>An event script has turned the action prompts off.</summary>
    [FieldOffset(0x55)]
    [Source("5BCE10 copies it to CSActionButtonMan.IsBlockedByEvent")]
    public bool BlocksActionPrompts;

    [FieldOffset(0x58)]
    public uint Unk_58;
}

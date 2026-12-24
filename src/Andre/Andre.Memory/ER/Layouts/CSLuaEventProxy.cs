using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLuaEventProxy. What the Lua event scripts call to act on the game.</summary>
[GameClass("CS::CSLuaEventProxy", Vtable = 0x2A65718, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSLuaEventProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    [Source("constructor builds it here")]
    public CSLuaEventMsgMap MessageMap;

    [FieldOffset(0x72)]
    public byte Unk_72;

    [FieldOffset(0x73)]
    public byte Unk_73;

    [FieldOffset(0x74)]
    public byte Unk_74;

    /// <summary>An event script has turned the action prompts off; they stay off until the Lua event proxy is made anew.</summary>
    [FieldOffset(0x75)]
    [Source("595E80 sets it, only the constructor clears it; 596290 copies it to IsBlockedByEvent of the action button manager")]
    public bool BlocksActionPrompts;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint FD4TimeTemplate_float;

    [FieldOffset(0x88)]
    public uint Unk_88;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLuaEventProxy. What the Lua event scripts call to act on the game.</summary>
[GameClass("CS::CSLuaEventProxy", Vtable = 0x2A65718, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSLuaEventProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 1EC5F60; passed as rcx to 1EC5E00.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: copied to CS::CSLuaEventProxy+20; tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    [Source("constructor builds it here")]
    public CSLuaEventMsgMap MessageMap;

    /// <summary>Not named yet. Seen: set to 0; set to 1; set to 101h.</summary>
    [FieldOffset(0x72)]
    public byte Unk_72;

    /// <summary>Script messages also go to the other players of the session.</summary>
    [FieldOffset(0x73)]
    [Source("595510 sends each script message to the other players (CA0360) when it is set; the constructor sets it")]
    public bool SendsMessages;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x74)]
    public byte Unk_74;

    /// <summary>An event script has turned the action prompts off; they stay off until the Lua event proxy is made anew.</summary>
    [FieldOffset(0x75)]
    [Source("595E80 sets it, only the constructor clears it; 596290 copies it to IsBlockedByEvent of the action button manager")]
    public bool BlocksActionPrompts;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint FD4TimeTemplate_float;

    /// <summary>Not named yet. Seen: bits 1 tested; shr 5; shr 9.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;
}

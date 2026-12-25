using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSLuaEventProxy. What the Lua event scripts call to act on the game.</summary>
[GameClass("CS::CSLuaEventProxy", Vtable = 0x38804C0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSLuaEventProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 292C1B0; passed as rcx to 292C050.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: copied to CS::CSLuaEventProxy+20; tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    [Source("the constructor builds it here")]
    public CSLuaEventMsgMap MessageMap;

    /// <summary>Handlers that a script adds now also reach the other players.</summary>
    [FieldOffset(0x70)]
    [Source("inferred: AA7040 sets it around script calls, AA7030 clears it, AA7280 and AA7660 pass it on when they register a handler")]
    public bool SendsMessages;

    [FieldOffset(0x71)]
    public byte Unk_71;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x72)]
    public byte Unk_72;

    /// <summary>Action prompts are switched off.</summary>
    [FieldOffset(0x73)]
    [Source("AA8470 copies it to the switch of CSActionButtonMan; AA8240 sets it on the way to the title")]
    public bool BlocksActionPrompts;

    /// <summary>Bit 0: IsReturningToTitle. The return to the title screen has been asked for (AA8240 sets it; AA3540 does not ask for the return a second time while it is set)</summary>
    [FieldOffset(0x88)]
    public byte Flags_88;
    public readonly bool IsReturningToTitle => (Flags_88 >> 0 & 1) != 0;
}

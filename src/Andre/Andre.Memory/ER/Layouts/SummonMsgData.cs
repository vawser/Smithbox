using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SummonMsgData. One summoning or multiplayer message waiting to be shown on the HUD</summary>
[GameClass("CS::SummonMsgData", Vtable = 0x2AD2578, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SummonMsgData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Priority from NetworkMsgParam; a higher one replaces lower ones that wait, -1 is empty</summary>
    [FieldOffset(0x8)]
    [Source("negative is dropped, as is one below the shown or waiting priority; a higher one clears the waiting list (845410)")]
    public short Priority;

    /// <summary>True to come before waiting messages of the same priority that don't have it</summary>
    [FieldOffset(0xA)]
    [Source("with equal priority, clear puts it at the end, set puts it before the first message without the flag (845410)")]
    public bool IsShownFirst;

    /// <summary>Text of the message</summary>
    [FieldOffset(0x10)]
    [Source("menu text; 845770 copies it with the message, 844D70 empties it")]
    public nint MessageText;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}

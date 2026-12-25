using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPad. Input as one part of the game sees it: actions in place of buttons</summary>
[GameClass("CS::CSPad", Vtable = 0x3B4CD98, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSPad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); set to argument r9; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Pointer to the name of the pad, UTF-16</summary>
    [FieldOffset(0x18)]
    [Source("constructor 3230480 stores a text for a pad that is not set; 322EC90 returns it")]
    public nint Name;

    /// <summary>True if the pad may be read; set again in each update</summary>
    [FieldOffset(0x20)]
    [Source("322E850 and 322E950 return no input without it; the update 3232C70 sets it for every pad")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>Which input belongs to which action</summary>
    [FieldOffset(0x28)]
    [Source("322EB10 stores it; 322E850 looks the action up in it")]
    public CSKeyAssign* KeyAssign;

    /// <summary>Not named yet. Seen: set to the result of 328C950; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Pointer to the map that tells for each action if it may be read</summary>
    [FieldOffset(0x40)]
    [Source("322EF40 looks the action up in the map and returns no input when byte 20 of the node is off; 3232C70 sets that byte again after each update")]
    public nint ActionStates;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2479D0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; passed as rcx to 2921E60; tested for 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); address passed as rcx to 279FB0; address passed as rcx to 276020.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: set to the result of 278280; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}

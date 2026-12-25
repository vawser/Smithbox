using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MultiPlayViewModel</summary>
[GameClass("CS::MultiPlayViewModel", Vtable = 0x2AD87E0, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct MultiPlayViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Multiplayer password as the menu shows it</summary>
    [FieldOffset(0x10)]
    [Source("menu text; 867670 writes PlayerGameData MultiplayPassword or, if empty, menu message 1E082h")]
    public nint PasswordText;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt16); set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Name of the item paid to host other players</summary>
    [FieldOffset(0x80)]
    [Source("menu text; 867670 ends with the item name 84AAB0 of GameSystemCommonParam.hostModeCostItemId")]
    public nint HostItemName;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}

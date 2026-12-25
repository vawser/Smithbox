using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBattleRoyalContext. Answers for the rules of a colosseum match</summary>
[GameClass("CS::CSBattleRoyalContext", Vtable = 0x2B394F8, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSBattleRoyalContext
{
    [FieldOffset(0x0)]
    public CSQuickMatchContext Base;

    /// <summary>Not named yet. Seen: compared with 1.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>Not named yet. Seen: returned by A00A30 virtual CS::CSBattleRoyalContext[30]; copied to another object; set to argument rdx.</summary>
    [FieldOffset(0xB0)]
    public uint Unk_B0;

    /// <summary>Not named yet. Seen: copied to another object; set to argument rdx.</summary>
    [FieldOffset(0xBC)]
    public byte Unk_BC;

    /// <summary>Text the players use to find each other</summary>
    [FieldOffset(0xC0)]
    [Source("inferred: virtual 58 stores a text, the registration A00680 passes it to E747A0 and A00870 sends up to 31 letters of it with the settings")]
    public DLString MatchPassword;

    /// <summary>Not named yet. Seen: returned by A00AB0 virtual CS::CSBattleRoyalContext[50]; set to argument rdx; set to 0.</summary>
    [FieldOffset(0xF0)]
    public byte Unk_F0;

    /// <summary>Not named yet. Seen: returned by A00AA0 virtual CS::CSBattleRoyalContext[70]; set to argument rdx.</summary>
    [FieldOffset(0xF1)]
    public byte Unk_F1;

    /// <summary>Not named yet. Seen: compared with -1; copied to another object; set to -1.</summary>
    [FieldOffset(0xF4)]
    public uint Unk_F4;
}

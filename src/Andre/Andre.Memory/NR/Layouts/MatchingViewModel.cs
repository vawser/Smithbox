using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MatchingViewModel</summary>
[GameClass("CS::MatchingViewModel", Vtable = 0x2C48C28, Size = 0x1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
public unsafe struct MatchingViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: address passed as rcx to E7F130; address passed as rcx to 8DE3F0; address passed as rcx to 8DE910.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Multiplayer password of the matchmaking settings</summary>
    [FieldOffset(0x20)]
    [Source("menu text; 8DF060 writes PlayerGameData MultiplayPassword")]
    public nint SessionPasswordText;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x60)]
    public byte Unk_60;

    /// <summary>Not named yet. Seen: compared with 2; copied to another object; set to 0.</summary>
    [FieldOffset(0x61)]
    public byte Unk_61;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x62)]
    public byte Unk_62;

    /// <summary>Nightlords chosen as targets for the matchmaking</summary>
    [FieldOffset(0x70)]
    [Source("list of ints; 8DEE80 writes it as bytes to the menu save next to _NoClearBossSelect (9EF700)")]
    public nint TargetBosses;

    /// <summary>End of the ids at TargetBosses</summary>
    [FieldOffset(0x78)]
    [Source("end of the ints (8DEF10)")]
    public nint TargetBossesEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 8DE380.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>True while the player is in a party</summary>
    [FieldOffset(0xA8)]
    [Source("8DF060: CSTeamSessionManagerImp SessionId is not 0")]
    public bool IsInSession;

    /// <summary>Panel data of the party leader, null for none</summary>
    [FieldOffset(0xB0)]
    [Source("8DF060 points it at LocalEntry or at the entry of the member that leads")]
    public nint LeaderEntry;

    /// <summary>True when the entry of the local player is in use</summary>
    [FieldOffset(0xB8)]
    [Source("8DF060 sets it when the player's own data is filled in")]
    public bool HasLocalEntry;

    /// <summary>True when the local player leads the party</summary>
    [FieldOffset(0xBA)]
    [Source("8DF060 copies byte E0 of the own session member, the same byte marks LeaderEntry")]
    public bool IsLocalLeader;

    /// <summary>Name of the local player on the panel</summary>
    [FieldOffset(0xC0)]
    [Source("menu text; name of the player (7AACE0) written by 8DF060")]
    public nint LocalNameText;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x150)]
    public byte Unk_150;

    /// <summary>Nightfarer of the local player</summary>
    [FieldOffset(0x151)]
    [Source("8DF060 copies PlayerGameData HeroId")]
    public byte LocalHeroId;

    /// <summary>True when the local player owns the expansion</summary>
    [FieldOffset(0x153)]
    [Source("8DF060 asks CSDlcImp (F4ADA0)")]
    public bool HasDlc;

    /// <summary>Panel data of the other party members</summary>
    [FieldOffset(0x160)]
    [Source("8DF060 fills one entry of A0 bytes per member of the session")]
    public nint MemberEntries;

    /// <summary>End of the entries at MemberEntries</summary>
    [FieldOffset(0x168)]
    [Source("end of the loop (8DF060)")]
    public nint MemberEntriesEnd;

    /// <summary>End of the memory at MemberEntries</summary>
    [FieldOffset(0x170)]
    [Source("constructor 8DE470 compares MemberEntriesEnd with it")]
    public nint MemberEntriesCapacity;

    /// <summary>Party members seen in the last update</summary>
    [FieldOffset(0x178)]
    [Source("8DF060 compares it with the members found and sends the settings again when it changed")]
    public int MemberCount;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x180)]
    public nint MenuInputHistory;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x1A0)]
    public nint MenuInputHistory_1A0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1C2)]
    public byte Unk_1C2;

    /// <summary>Asks the menu to show the chosen Nightlords again</summary>
    [FieldOffset(0x1C3)]
    [Source("8DEF10 and 8DF060 set it when the new list differs from TargetBosses")]
    public bool AreTargetBossesChanged;
}

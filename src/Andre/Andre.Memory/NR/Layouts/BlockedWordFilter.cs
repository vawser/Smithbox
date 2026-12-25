using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWordCheckerImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. Word filter that finds blocked words in a text</summary>
[GameClass("CS::CSWordCheckerImpl+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC1)]
public unsafe struct BlockedWordFilter
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Ids of the rules the filter follows, a list of ints</summary>
    [FieldOffset(0x8)]
    [Source("ids of the rules looked up for each check (25B0E70)")]
    public nint RuleIds;

    /// <summary>End of the ids at RuleIds</summary>
    [FieldOffset(0x10)]
    [Source("end of the loop (25B0E70)")]
    public nint RuleIdsEnd;

    /// <summary>End of the memory at RuleIds</summary>
    [FieldOffset(0x18)]
    [Source("freed with the list (25B0CD0)")]
    public nint RuleIdsCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Ids of the word lists to use, a list of ints</summary>
    [FieldOffset(0x28)]
    [Source("ids of the word lists looked up for each check (25B1830)")]
    public nint WordListIds;

    /// <summary>End of the ids at WordListIds</summary>
    [FieldOffset(0x30)]
    [Source("end of the loop (25B1830)")]
    public nint WordListIdsEnd;

    /// <summary>End of the memory at WordListIds</summary>
    [FieldOffset(0x38)]
    [Source("freed with the list (25B0CD0)")]
    public nint WordListIdsCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Word lists used by the running check, a list of pointers</summary>
    [FieldOffset(0x48)]
    [Source("the lists of WordListIds that reach the asked level (25B1830); emptied after the check (25B14D0)")]
    public nint ActiveWordLists;

    /// <summary>End of the pointers at ActiveWordLists</summary>
    [FieldOffset(0x50)]
    [Source("end of the pointers (25B14D0)")]
    public nint ActiveWordListsEnd;

    /// <summary>End of the memory at ActiveWordLists</summary>
    [FieldOffset(0x58)]
    [Source("freed with the list (25B0CD0)")]
    public nint ActiveWordListsCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: compared with BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+70; is an index into a table; passed as rcx to 2695450.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+68; passed as rdx to 2695450; used in sub with BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+70.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+90; is an index into a table; passed as rcx to 2695450.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+88; passed as rdx to 2695450; sub BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+90.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Character sets used by the running check, a list of pointers</summary>
    [FieldOffset(0xA8)]
    [Source("rules of kind 3 (25B0E70); characters found in their list are passed over (25B15B0)")]
    public nint ActiveCharacterSets;

    /// <summary>End of the pointers at ActiveCharacterSets</summary>
    [FieldOffset(0xB0)]
    [Source("end of the pointers (25B15B0)")]
    public nint ActiveCharacterSetsEnd;

    /// <summary>End of the memory at ActiveCharacterSets</summary>
    [FieldOffset(0xB8)]
    [Source("freed with the list (25B0CD0)")]
    public nint ActiveCharacterSetsCapacity;

    /// <summary>True when the running check treats capitals like small letters</summary>
    [FieldOffset(0xC0)]
    [Source("set by a rule of kind 5 (25B0E70); the check then goes on with a lower case copy; cleared after it (25B14D0)")]
    public bool IsCaseIgnored;
}

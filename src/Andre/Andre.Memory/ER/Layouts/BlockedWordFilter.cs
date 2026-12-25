using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWordCheckerImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. Word filter that finds blocked words in a text</summary>
[GameClass("CS::CSWordCheckerImpl+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC1)]
public unsafe struct BlockedWordFilter
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Ids of the rules the filter follows, a list of ints</summary>
    [FieldOffset(0x8)]
    [Source("ids of the rules looked up for each check (241CD50)")]
    public nint RuleIds;

    /// <summary>End of the ids at RuleIds</summary>
    [FieldOffset(0x10)]
    [Source("end of the loop (241CD50)")]
    public nint RuleIdsEnd;

    /// <summary>End of the memory at RuleIds</summary>
    [FieldOffset(0x18)]
    [Source("freed with the list (241BFC0)")]
    public nint RuleIdsCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6DAA10.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Ids of the word lists to use, a list of ints</summary>
    [FieldOffset(0x28)]
    [Source("ids of the word lists looked up for each check (241CCC0)")]
    public nint WordListIds;

    /// <summary>End of the ids at WordListIds</summary>
    [FieldOffset(0x30)]
    [Source("end of the loop (241CCC0)")]
    public nint WordListIdsEnd;

    /// <summary>End of the memory at WordListIds</summary>
    [FieldOffset(0x38)]
    [Source("freed with the list (241BFC0)")]
    public nint WordListIdsCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 241D340.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Word lists used by the running check, a list of pointers</summary>
    [FieldOffset(0x48)]
    [Source("the lists of WordListIds that reach the asked level (241CCC0); emptied after the check (241C100)")]
    public nint ActiveWordLists;

    /// <summary>End of the pointers at ActiveWordLists</summary>
    [FieldOffset(0x50)]
    [Source("end of the pointers (241C100)")]
    public nint ActiveWordListsEnd;

    /// <summary>End of the memory at ActiveWordLists</summary>
    [FieldOffset(0x58)]
    [Source("freed with the list (241BFC0)")]
    public nint ActiveWordListsCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 241D2B0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: copied to BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+70; passed as r8 to 241D2B0; tested for 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: passed as r9 to 241D2B0; set to BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+68; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 241D2B0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: copied to BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+90; passed as r8 to 241D2B0; tested for 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: passed as r9 to 241D2B0; set to BlockedWordFilter&lt;CS::CSWordCheckerImpl+8&gt;+88; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 241D3E0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Character sets used by the running check, a list of pointers</summary>
    [FieldOffset(0xA8)]
    [Source("rules of kind 3 (241CD50); characters found in their list are passed over (241CA80)")]
    public nint ActiveCharacterSets;

    /// <summary>End of the pointers at ActiveCharacterSets</summary>
    [FieldOffset(0xB0)]
    [Source("end of the pointers (241CA80)")]
    public nint ActiveCharacterSetsEnd;

    /// <summary>End of the memory at ActiveCharacterSets</summary>
    [FieldOffset(0xB8)]
    [Source("freed with the list (241BFC0)")]
    public nint ActiveCharacterSetsCapacity;

    /// <summary>True when the running check treats capitals like small letters</summary>
    [FieldOffset(0xC0)]
    [Source("set by a rule of kind 5 (241CD50); the check then goes on with a lower case copy; cleared after it (241C100)")]
    public bool IsCaseIgnored;
}

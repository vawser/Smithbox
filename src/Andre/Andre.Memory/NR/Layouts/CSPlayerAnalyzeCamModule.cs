using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerAnalyzeCamModule</summary>
[GameClass("CS::CSPlayerAnalyzeCamModule", Vtable = 0x2C0CA20, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSPlayerAnalyzeCamModule
{
    [FieldOffset(0x0)]
    public CSChrAnalyzeCamModule Base;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; is an index into a table at CS::CSPlayerAnalyzeCamModule+20+0; compared with 0.</summary>
    [FieldOffset(0x20)]
    public CSPlayerAnalyzeCamModule_20* Unk_20;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; points to an object: reads its +8 (UInt64); returned by 3EEBB0 virtual CS::CSPlayerAnalyzeCamModule[30].</summary>
    [FieldOffset(0x28)]
    public CSPlayerAnalyzeCamModule_28* Unk_28;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; points to a table of 1-byte steps (UInt16); is an index into a table at CS::CSPlayerAnalyzeCamModule+30+0.</summary>
    [FieldOffset(0x30)]
    public CSPlayerAnalyzeCamModule_30* Unk_30;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; compared with 0; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x38)]
    public CSPlayerAnalyzeCamModule_38* Unk_38;

    /// <summary>Allocator of the AnalyzedCharacters set.</summary>
    [FieldOffset(0x40)]
    [Source("DLSet: allocator at the start")]
    public nint AnalyzedCharactersAllocator;

    /// <summary>Head node of the set of characters that were being analyzed.</summary>
    [FieldOffset(0x48)]
    [Source("DLSet (tree): 3ED220 goes through its handles and gives each character found the analysis effect; 3EA8F0 looks for a character in it")]
    public nint AnalyzedCharactersHead;

    /// <summary>Number of characters in AnalyzedCharacters.</summary>
    [FieldOffset(0x50)]
    [Source("DLSet: 3EA8F0 looks nothing up while it is 0")]
    public long AnalyzedCharactersCount;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x65)]
    public byte Unk_65;
}

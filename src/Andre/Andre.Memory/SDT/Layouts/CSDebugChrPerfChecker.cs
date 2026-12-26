using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDebugChrPerfChecker. Debug: measures how much time and memory each character takes</summary>
[GameClass("NS_SPRJ::CSDebugChrPerfChecker", Vtable = 0x2A964C8, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct CSDebugChrPerfChecker
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDebugChrPerfChecker Base;

    /// <summary>Makes the characters that are measured.</summary>
    [FieldOffset(0xA8)]
    [Source("constructor C11B70 stores its argument, WorldChrManImp's CSDebugChrCreator")]
    public CSDebugChrCreator* ChrCreator;

    /// <summary>Debug: model number of the character to add.</summary>
    [FieldOffset(0xB0)]
    [Source("debug menu C129F0")]
    public int ChrId;

    /// <summary>Debug: NpcParam row of the character to add.</summary>
    [FieldOffset(0xB4)]
    [Source("debug menu C129F0")]
    public int NpcParamId;

    /// <summary>Debug: NpcThinkParam row of the character to add.</summary>
    [FieldOffset(0xB8)]
    [Source("debug menu C129F0")]
    public int NpcThinkParamId;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Debug: array of the characters to measure, 12 bytes each.</summary>
    [FieldOffset(0xC8)]
    [Source("C143F0 prints model number, NpcParam and NpcThinkParam row of an entry")]
    public nint CheckList;

    /// <summary>End of the used part of CheckList.</summary>
    [FieldOffset(0xD0)]
    [Source("C16210 takes the number of entries from it")]
    public nint CheckListEnd;

    /// <summary>End of the memory of CheckList.</summary>
    [FieldOffset(0xD8)]
    [Source("constructor C11B70 clears it with the rest")]
    public nint CheckListCapacity;

    /// <summary>Not named yet. Seen: is an index into a table; tested for 0; set to -1.</summary>
    [FieldOffset(0xE0)]
    public uint Unk_E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x180)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}

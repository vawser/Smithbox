using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiCharacter. A character that the AI world steers around others.</summary>
[GameClass("CS::CSHkAiCharacter", Vtable = 0x3AACFD8, Size = 0x290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct CSHkAiCharacter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>inferred: The last steering results, averaged to make the movement smooth.</summary>
    [FieldOffset(0x30)]
    [Source("30 vectors of 4 floats; 13FEA00 adds up the newest ones for an average")]
    public fixed float VectorHistory[120];

    /// <summary>Not named yet. Seen: passed as rcx to 1166CA8; passed as rcx to 13F1BE0; tested for 0.</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); set to 0.</summary>
    [FieldOffset(0x238)]
    public ulong Unk_238;

    /// <summary>Not named yet. Seen: returned by 13FE320 virtual CS::CSHkAiCharacter[78].</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;

    /// <summary>Index in VectorHistory of the oldest entry in use.</summary>
    [FieldOffset(0x248)]
    [Source("13FEA00 moves it so that at most HistoryLength entries are averaged")]
    public int HistoryStart;

    /// <summary>Index in VectorHistory after the newest entry.</summary>
    [FieldOffset(0x24C)]
    [Source("13FEA00 stops there; 13FF0A0 sets HistoryStart to it to clear the history")]
    public int HistoryEnd;

    /// <summary>Number of entries that are averaged.</summary>
    [FieldOffset(0x250)]
    [Source("constructor 13FDFB0 sets 10; 13FEA00 averages at most that many")]
    public int HistoryLength;

    /// <summary>Not named yet. Seen: used in addss with CS::CSHkAiCharacter+260; addss CS::CSHkAiCharacter+260.</summary>
    [FieldOffset(0x260)]
    public float Unk_260;

    /// <summary>Not named yet. Seen: compared with 0f; used in divss with a calculation with CS::CSHkAiCharacter+260; set to 0.</summary>
    [FieldOffset(0x270)]
    public float Unk_270;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x289)]
    public byte Unk_289;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28A)]
    public byte Unk_28A;
}

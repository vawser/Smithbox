using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSJamaisVuManImpl. Its size isn't known: the struct ends at the last field found. Restage, the Duchess's skill: keeps a short record of what every character did and which damage it took, so that it can be replayed.</summary>
[GameClass("CS::CSJamaisVuManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x122)]
public unsafe struct CSJamaisVuMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at RecorderMap")]
    public nint RecorderMapAllocator;

    /// <summary>Head of a tree map from a character handle to its recorder.</summary>
    [FieldOffset(0x8)]
    [Source("732800 finds or makes the recorder of a character here, 733510 updates all of them")]
    public nint RecorderMap;

    [FieldOffset(0x10)]
    [Source("element count of the tree at RecorderMap")]
    public ulong RecorderCount;

    [FieldOffset(0x18)]
    [Source("first member of the vector at 20")]
    public nint ReplayedCharactersAllocator;

    /// <summary>Handles of the characters whose damage was replayed.</summary>
    [FieldOffset(0x20)]
    [Source("733490 adds the handle of a character whose replay starts (44A340)")]
    public nint ReplayedCharactersBegin;

    [FieldOffset(0x28)]
    [Source("end of the vector that starts at ReplayedCharactersBegin")]
    public nint ReplayedCharactersEnd;

    [FieldOffset(0x30)]
    [Source("733490 grows the vector when the end reaches it")]
    public nint ReplayedCharactersCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 5969DEC.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 5969DEC; copied to another object.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    [Source("first member of the tree at ActionRequestMap")]
    public nint ActionRequestAllocator;

    /// <summary>Head of a tree map from a character handle to its last recorded action request.</summary>
    [FieldOffset(0x58)]
    [Source("732440 stores the button state sent by manipulators here; 733510 drops entries after the record time plus 15 seconds")]
    public nint ActionRequestMap;

    [FieldOffset(0x60)]
    [Source("element count of the tree at ActionRequestMap")]
    public ulong ActionRequestCount;

    /// <summary>Lock of ReplayedCharactersBegin.</summary>
    [FieldOffset(0x68)]
    [Source("vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced")]
    public nint ReplayedCharactersLock;

    /// <summary>Lock of RecorderMap.</summary>
    [FieldOffset(0x98)]
    [Source("vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced")]
    public nint RecorderLock;

    /// <summary>Lock of ActionRequestMap.</summary>
    [FieldOffset(0xC8)]
    [Source("vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced")]
    public nint ActionRequestLock;

    /// <summary>Task that updates the records.</summary>
    [FieldOffset(0xF8)]
    [Source("constructed here with this class as owner")]
    public CSEzUpdateTask_CSEzTask UpdateTask;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x120)]
    public byte Unk_120;

    /// <summary>Shows the recorded positions on screen.</summary>
    [FieldOffset(0x121)]
    [Source("732A70 draws the records and \"Elasped:%0.2f\" with it")]
    public bool DebugDraw;
}

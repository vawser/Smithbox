using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::KeywordViewModel</summary>
[GameClass("CS::KeywordViewModel", Vtable = 0x2C48CA8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct KeywordViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MenuInputHistory;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint MenuInputHistory_30;
}

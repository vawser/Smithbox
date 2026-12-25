using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MatchingViewModel</summary>
[GameClass("CS::MatchingViewModel", Vtable = 0x2AD7BB8, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct MatchingViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>vtable of an embedded CS::CSMenuInputHistory, whose own fields aren't traced</summary>
    [FieldOffset(0x60)]
    public nint MenuInputHistory;
}

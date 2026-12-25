using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EzChildStepBase</summary>
[GameClass("CS::EzChildStepBase", Vtable = 0x2BE7D20, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EzChildStepBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rdx to FEC3F0; passed as rdx to 2153380; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded CS::CSSetFinishHelper&lt;CS::CSModelViewerInsStep_forMap&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint SetFinishHelper_CSModelViewerInsStep_forMap;
}

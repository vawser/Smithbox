using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CsResMemStatisticsImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CsResMemStatisticsImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CsResMemStatisticsImpl
{
    /// <summary>vtable of an embedded CS::CsResMemStatusListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint CsResMemStatusListener;
}

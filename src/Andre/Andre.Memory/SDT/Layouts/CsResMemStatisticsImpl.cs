using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsResMemStatisticsImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CsResMemStatisticsImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CsResMemStatisticsImpl
{
    /// <summary>vtable of an embedded NS_SPRJ::CsResMemStatusListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint CsResMemStatusListener;
}

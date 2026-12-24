using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CsResMemStatistics. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CsResMemStatistics")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CsResMemStatistics
{
    /// <summary>vtable of an embedded NS_SPRJ::CsResMemStatusListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint CsResMemStatusListener;
}

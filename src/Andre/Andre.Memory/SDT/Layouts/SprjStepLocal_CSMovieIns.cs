using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjStepLocal&lt;NS_SPRJ::CSMovieIns&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjStepLocal<NS_SPRJ::CSMovieIns>", Vtable = 0x2BBCF30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SprjStepLocal_CSMovieIns
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSMovieIns Base;
}

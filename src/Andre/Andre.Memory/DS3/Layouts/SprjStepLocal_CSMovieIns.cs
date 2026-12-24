using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjStepLocal&lt;NS_SPRJ::CSMovieIns&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjStepLocal<NS_SPRJ::CSMovieIns>", Vtable = 0x29A4FE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct SprjStepLocal_CSMovieIns
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSMovieIns Base;
}

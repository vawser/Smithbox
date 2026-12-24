using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4StepBase&lt;NS_SPRJ::CSMovieIns&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<NS_SPRJ::CSMovieIns>", Vtable = 0x2BBCE88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSMovieIns
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSMovieIns_FD4StepBaseInterface Base;
}

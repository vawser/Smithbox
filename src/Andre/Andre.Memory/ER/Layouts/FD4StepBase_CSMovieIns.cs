using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepBase&lt;CS::CSMovieIns&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSMovieIns>", Vtable = 0x2BE4AE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSMovieIns
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSMovieIns_FD4StepBaseInterface Base;
}

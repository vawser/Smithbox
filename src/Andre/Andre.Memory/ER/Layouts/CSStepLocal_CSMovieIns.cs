using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepLocal&lt;CS::CSMovieIns&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSMovieIns>", Vtable = 0x2BE4BB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSMovieIns
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSMovieIns Base;
}

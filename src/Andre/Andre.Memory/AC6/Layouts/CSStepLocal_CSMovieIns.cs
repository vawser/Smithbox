using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSStepLocal&lt;CS::CSMovieIns&gt;</summary>
[GameClass("CS::CSStepLocal<CS::CSMovieIns>", Vtable = 0x3B4B340, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSMovieIns
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSMovieIns Base;
}

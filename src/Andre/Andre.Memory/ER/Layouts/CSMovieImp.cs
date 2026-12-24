using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMovieImp</summary>
[GameClass("CS::CSMovieImp", Vtable = 0x2BE40D8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSMovieImp
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8)] public nint EzUpdateTask_CSEzRabbitTask_CSMovieImp;
    [FieldOffset(0x28)] public CSMovieImp* Unk_28;
    [FieldOffset(0x38)] public CSMovieIns* MovieIns;
}

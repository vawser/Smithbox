using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieIns&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSMovieIns>", Vtable = 0x2BE4C80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSMovieIns
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;
}

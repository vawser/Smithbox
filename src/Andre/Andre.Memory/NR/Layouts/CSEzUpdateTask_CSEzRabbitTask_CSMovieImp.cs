using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieImp&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSMovieImp>", Vtable = 0x2CC8410)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSMovieImp
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSMovieIns&gt;</summary>
[GameClass("CS::CSEzUpdateTask<CS::CSEzRabbitTask,CS::CSMovieIns>", Vtable = 0x3B4B408, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEzUpdateTask_CSEzRabbitTask_CSMovieIns
{
    [FieldOffset(0x0)]
    public CSEzRabbitTask Base;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}

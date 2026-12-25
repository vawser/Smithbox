using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTaskImp. Owner of the engine's task threads</summary>
[GameClass("CS::CSTaskImp", Vtable = 0x3B8C278, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSTaskImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The part that runs the tasks on worker threads</summary>
    [FieldOffset(0x8)]
    [Source("constructor 17CAD60 makes it with 326A5C0 (E8h bytes) and gives it to the seed of the task manager")]
    public FD4TaskManager* TaskManager;
}

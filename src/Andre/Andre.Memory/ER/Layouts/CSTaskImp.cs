using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTaskImp. Owner of the engine's task manager</summary>
[GameClass("CS::CSTaskImp", Vtable = 0x2C06DB0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSTaskImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The task manager</summary>
    [FieldOffset(0x8)]
    [Source("created by the constructor from the task manager seed")]
    public FD4TaskManager* TaskManager;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTaskImp. Its size isn't known: the struct ends at the last field found. Owner of the engine's task manager</summary>
[GameClass("CS::CSTaskImp", Vtable = 0x2CDF730)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSTaskImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The task manager</summary>
    [FieldOffset(0x8)]
    [Source("constructor FEBEF0 makes it and starts it with 281D260")]
    public FD4TaskManager* TaskManager;
}

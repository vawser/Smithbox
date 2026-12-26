using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTaskImp. Owner of the engine's task manager</summary>
[GameClass("NS_SPRJ::SprjTaskImp", Vtable = 0x2BD8710, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjTaskImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The task manager</summary>
    [FieldOffset(0x8)]
    [Source("11DECE0 allocates it (E8 bytes) and constructs it with 262CF20")]
    public FD4TaskManager* TaskManager;

    [FieldOffset(0x10)]
    public DLPlainLightMutex DLPlainLightMutex;
}

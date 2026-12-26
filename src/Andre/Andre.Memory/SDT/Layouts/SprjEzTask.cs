using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEzTask</summary>
[GameClass("NS_SPRJ::SprjEzTask", Vtable = 0x2BD83C0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjEzTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Registration of the task with the task manager; null while it is not registered</summary>
    [FieldOffset(0x10)]
    [Source("11DE360 takes the task out of the task manager with it (11DE9B0) and clears it")]
    public nint TaskHandle;
}

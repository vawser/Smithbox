using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNvmPhysicsListener</summary>
[GameClass("CS::CSNvmPhysicsListener", Vtable = 0x2B91638, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSNvmPhysicsListener
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}

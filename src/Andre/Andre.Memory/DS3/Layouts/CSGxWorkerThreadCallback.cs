using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSGxWorkerThreadCallback</summary>
[GameClass("NS_SPRJ::CSGxWorkerThreadCallback", Vtable = 0x2957FA8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSGxWorkerThreadCallback
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}

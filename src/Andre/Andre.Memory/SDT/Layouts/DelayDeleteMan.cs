using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DelayDeleteManImp. Frees Havok files, face models and other things a little later, when nothing works with them any more</summary>
[GameClass("NS_SPRJ::DelayDeleteManImp", Vtable = 0x2A139B0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DelayDeleteMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The Havok files that wait to be freed</summary>
    [FieldOffset(0x8)]
    [Source("constructor 9800E0 makes it; 981260 adds to it under the name m_hkxResCapDelayDeleteMan, 981320 frees what it holds each frame")]
    public DelayDeleteList* HkxResCaps;

    [FieldOffset(0x10)]
    public DLPlainSpinLock DLPlainSpinLock;
}

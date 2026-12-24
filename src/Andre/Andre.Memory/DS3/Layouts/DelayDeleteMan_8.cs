using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::DelayDeleteManImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::DelayDeleteManImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4E8)]
public unsafe struct DelayDeleteMan_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public DLLifecycleAdapter_DLPlainSpinLock DLLifecycleAdapter_DLPlainSpinLock;
}

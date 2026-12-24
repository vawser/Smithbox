using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>What KatanaMainApp points to at 0x358. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("KatanaMainApp+358")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct KatanaMainApp_358
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Points to a DLKR::DLPlainSemaphore</summary>
    [FieldOffset(0x20)]
    public nint DLPlainSemaphore;

    [FieldOffset(0x60)]
    public uint Unk_60;

    /// <summary>vtable of an embedded MtTaskQueueOut, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint MtTaskQueueOut;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainSpinLock&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint DLLifecycleAdapter_DLPlainSpinLock;
}

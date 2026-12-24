using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXDrawSceneManager</summary>
[GameClass("GXDrawSceneManager", Vtable = 0x11DFC60, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainSpinLock&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint DLLifecycleAdapter_DLPlainSpinLock;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEzWork</summary>
[GameClass("NS_SPRJ::CSEzWork", Vtable = 0x2BCE520, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSEzWork
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1_A0;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSEzWork&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x100)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSEzWork;

    [FieldOffset(0x120)]
    public CSEzWork* Unk_120;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;
}

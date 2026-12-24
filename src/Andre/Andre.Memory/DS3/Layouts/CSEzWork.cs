using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSEzWork</summary>
[GameClass("NS_SPRJ::CSEzWork", Vtable = 0x29B3F08, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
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

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;NS_SPRJ::CSPlainSceAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLLifecycleAdapter_CSPlainSceAdaptiveMutex_1_78;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSEzWork&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xB0)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSEzWork;

    [FieldOffset(0xD0)]
    public CSEzWork* Unk_D0;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;
}

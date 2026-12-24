using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSItemGetEffectImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSItemGetEffectImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSItemGetEffectImp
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
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public byte Unk_30;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSItemGetEffectImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSItemGetEffectImp;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSDarkSight. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSDarkSight")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSDarkSight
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
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::CSDarkSightImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint EzUpdateTask_SprjEzRabbitTask_CSDarkSightImp;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}

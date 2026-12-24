using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoManager</summary>
[GameClass("Gsv::GsvGizmoManager", Vtable = 0x2B85838, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GsvGizmoManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Points to a Gsv::GsvGizmoMultiSelectPickController</summary>
    [FieldOffset(0x58)]
    public nint GsvGizmoMultiSelectPickController;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    public nint Unk_88;

    /// <summary>Points to a Gsv::GsvGizmoTranslation</summary>
    [FieldOffset(0x90)]
    public nint GsvGizmoTranslation;

    /// <summary>Points to a Gsv::GsvGizmoRotation</summary>
    [FieldOffset(0x98)]
    public nint GsvGizmoRotation;

    /// <summary>Points to a Gsv::GsvGizmoScale</summary>
    [FieldOffset(0xA0)]
    public nint GsvGizmoScale;

    [FieldOffset(0xA8)]
    public nint Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    /// <summary>Points to a Gsv::GsvGizmoMultiSelectPickController</summary>
    [FieldOffset(0xD8)]
    public nint GsvGizmoMultiSelectPickController_D8;

    [FieldOffset(0xE0)]
    public ushort Unk_E0;
}

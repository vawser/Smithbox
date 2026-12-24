using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::NewMenuSystem</summary>
[GameClass("AppMenu::NewMenuSystem", Vtable = 0x2AF36D8, Size = 0x1338B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1338B0)]
public unsafe struct NewMenuSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1C0)]
    public byte Unk_1C0;

    [FieldOffset(0x1C1)]
    public byte Unk_1C1;

    [FieldOffset(0x1C3)]
    public byte Unk_1C3;

    [FieldOffset(0x1DA)]
    public byte Unk_1DA;

    [FieldOffset(0x4231)]
    public byte Unk_4231;

    [FieldOffset(0x4248)]
    public ulong Unk_4248;

    [FieldOffset(0xC8190)]
    public FD4StepBase_CSStealthEffectStep FD4StepBase_CSStealthEffectStep;

    [FieldOffset(0xC8380)]
    public CSEventListDialogViewModel EventListDialogViewModel;

    [FieldOffset(0xC8398)]
    public ulong Unk_C8398;

    [FieldOffset(0xC83B0)]
    public ulong Unk_C83B0;

    /// <summary>vtable of an embedded AppMenu::CSBonfireHomeDialogViewModel, whose own fields aren't traced</summary>
    [FieldOffset(0xC8410)]
    public nint BonfireHomeDialogViewModel;

    [FieldOffset(0x133790)]
    public ArrayMenuWindowJob* ArrayMenuWindowJob;
}

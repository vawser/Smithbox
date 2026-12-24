using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>SaveLoad2::SLSystemImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SaveLoad2::SLSystemImpl", Vtable = 0x326B4D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SLSystem
{
    [FieldOffset(0x0)]
    public DLUserPreferenceNotifyListener Base;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}

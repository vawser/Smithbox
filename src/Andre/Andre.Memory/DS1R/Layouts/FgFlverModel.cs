using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FgFlverModel</summary>
[GameClass("NS_FRPG::FgFlverModel", Vtable = 0x12EB130, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct FgFlverModel
{
    [FieldOffset(0x0)]
    public FlverModel Base;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ushort Unk_148;
}

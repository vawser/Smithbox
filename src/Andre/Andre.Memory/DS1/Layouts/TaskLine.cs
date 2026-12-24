using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::TaskLine</summary>
[GameClass("NS_FRPG::TaskLine", Vtable = 0xD74A44, Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct TaskLine
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8Address;
    public readonly TaskLine* Unk_8 => (TaskLine*)Unk_8Address;
}

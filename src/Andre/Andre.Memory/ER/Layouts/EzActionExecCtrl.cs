using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzActionExecCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzActionExecCtrl", Vtable = 0x2A07230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D)]
public unsafe struct EzActionExecCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public byte Unk_1C;
}

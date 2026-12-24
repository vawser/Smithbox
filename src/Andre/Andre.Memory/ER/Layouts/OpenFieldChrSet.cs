using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::OpenFieldChrSet. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x2A4D620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBC18)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)] public ChrSet Base;
    [FieldOffset(0x5E40)] public ulong Unk_5E40;
    [FieldOffset(0xBC10)] public ulong Unk_BC10;
}

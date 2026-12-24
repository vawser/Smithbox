using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerf. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FrpgPerf", Vtable = 0x2A09CA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FrpgPerf
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x24)]
    public uint Unk_24;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSRegulationManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSRegulationManagerImp", Vtable = 0x29A0EE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x86)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x85)]
    public byte Unk_85;
}

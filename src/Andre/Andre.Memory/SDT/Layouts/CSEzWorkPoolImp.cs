using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEzWorkPoolImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSEzWorkPoolImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEzWorkPoolImp
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public CSEzWork* EzWork;

    [FieldOffset(0x10)]
    public CSEzWork* EzWork_10;

    [FieldOffset(0x18)]
    public CSEzWork* EzWork_18;
}

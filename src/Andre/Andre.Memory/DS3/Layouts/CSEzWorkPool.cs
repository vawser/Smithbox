using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSEzWorkPool. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEzWorkPool")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEzWorkPool
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public CSEzWork* EzWork;

    [FieldOffset(0x10)]
    public CSEzWork* EzWork_10;

    [FieldOffset(0x18)]
    public CSEzWork* EzWork_18;

    [FieldOffset(0x20)]
    public CSEzWork* EzWork_20;

    [FieldOffset(0x28)]
    public CSEzWork* EzWork_28;

    [FieldOffset(0x30)]
    public CSEzWork* EzWork_30;
}

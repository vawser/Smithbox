using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEzWorkPool. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEzWorkPool")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEzWorkPool
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public CSEzWorkPool_8* Unk_8;

    [FieldOffset(0x10)]
    public CSEzWorkPool_10* Unk_10;

    [FieldOffset(0x18)]
    public CSEzWorkPool_18* Unk_18;

    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x28)]
    public CSEzWorkPool_28* Unk_28;

    [FieldOffset(0x30)]
    public CSEzWorkPool_30* Unk_30;

    [FieldOffset(0x38)]
    public CSEzWorkPool_38* Unk_38;

    [FieldOffset(0x40)]
    public CSEzWorkPool_40* Unk_40;

    [FieldOffset(0x48)]
    public CSEzWorkPool_48* Unk_48;

    [FieldOffset(0x50)]
    public CSEzWorkPool_50* Unk_50;
}

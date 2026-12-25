using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScaleformImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSScaleformImp", Vtable = 0x2CB33A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21)]
public unsafe struct CSScaleformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSScaleformSystem* ScaleformSystem;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to F61390.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rcx to F61390; tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>True to leave out one update of the menus</summary>
    [FieldOffset(0x20)]
    [Source("BD1D80 sets it; EB8950 requests no update when it is set and clears it")]
    public bool SkipNextUpdate;
}

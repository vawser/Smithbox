using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4SingleSfxIns. A visual effect that is played in one place.</summary>
[GameClass("CS::CSFD4SingleSfxIns", Vtable = 0x3B10358, Size = 0x370)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x370)]
public unsafe struct CSFD4SingleSfxIns
{
    [FieldOffset(0x0)]
    public CSFD4SfxIns Base;

    /// <summary>Number of the effect.</summary>
    [FieldOffset(0x70)]
    [Source("constructors take it from the caller; 161E770 gives it to CSSfxImp to start the effect")]
    public int SfxId;

    /// <summary>Tells the effect where it is.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 161E2C0 makes it; 161E770 asks it for the place of the effect")]
    public CSFD4LocationSfxInsNotifier* Location;

    /// <summary>Not named yet. Seen: compared with argument rdx; points to an object: reads its +0 (UInt64); points to an object: reads its +C0 (Packed128_Float32).</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x368)]
    public ulong Unk_368;
}

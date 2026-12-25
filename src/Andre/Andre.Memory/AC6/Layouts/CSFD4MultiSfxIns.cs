using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4MultiSfxIns. The same visual effect played in several places at once.</summary>
[GameClass("CS::CSFD4MultiSfxIns", Vtable = 0x3B0FD90, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSFD4MultiSfxIns
{
    [FieldOffset(0x0)]
    public CSFD4SfxIns Base;

    /// <summary>Number of the effect.</summary>
    [FieldOffset(0x70)]
    [Source("constructor 16198E0 takes it from the caller")]
    public int SfxId;

    [FieldOffset(0x78)]
    public CSFD4LocationSfxInsNotifier* CSFD4LocationSfxInsNotifier;

    [FieldOffset(0x80)]
    [Source("allocator of the std::vector at +88")]
    public nint EffectsAllocator;

    /// <summary>Start of the list of effects.</summary>
    [FieldOffset(0x88)]
    [Source("1619B40 walks it in steps of 2E0h and ends each one")]
    public nint EffectsBegin;

    /// <summary>End of the list of effects.</summary>
    [FieldOffset(0x90)]
    [Source("1619B40 stops there")]
    public nint EffectsEnd;

    [FieldOffset(0x98)]
    [Source("end of the memory of the std::vector")]
    public nint EffectsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r9 to 16195C0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: set to the result of 161AE70; points to a table of 1-byte steps (UInt8); is an index into a table.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: set to the result of 161AE70; set to a calculation with CS::CSFD4MultiSfxIns+A8; passed as rcx to 1619680.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Number of places at which the effect is played.</summary>
    [FieldOffset(0xC0)]
    [Source("constructor 16198E0 stores the count it is given; 161AA90 loops up to it")]
    public int EffectCount;

    /// <summary>Not named yet. Seen: passed as rdx to 161AA90; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0xC4)]
    public uint Unk_C4;

    /// <summary>Not named yet. Seen: passed as rdx to 268E540; set to argument rdx; set to -1.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}

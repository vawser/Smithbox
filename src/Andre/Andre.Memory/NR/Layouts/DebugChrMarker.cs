using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x175A8. It has no vtable, so the game doesn't tell its name. Debug display that marks characters chosen by their ID or their part of the map</summary>
[GameClass("CS::WorldChrManImp+175A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct DebugChrMarker
{
    /// <summary>What the markers are made with</summary>
    [FieldOffset(0x0)]
    [Source("4D3E40 receives it from the constructor of CS::WorldChrManImp; nothing is marked when it is 0")]
    public nint DrawTarget;

    /// <summary>Memory source of MarkedChrs</summary>
    [FieldOffset(0x8)]
    [Source("first member of the set 4D3CA0 adds a character to")]
    public nint MarkedChrsAllocator;

    /// <summary>Head node of the set of characters marked already</summary>
    [FieldOffset(0x10)]
    [Source("4D3CA0 looks a character handle up in it, so each is marked once; 4D3E50 removes one")]
    public nint MarkedChrs;

    /// <summary>Only characters with this ID are marked</summary>
    [FieldOffset(0x20)]
    [Source("4D3CA0 compares it with the character's ID when FilterMode is 0")]
    public int ChrIdFilter;

    /// <summary>0 chooses by character ID, another value chooses by where the character was placed</summary>
    [FieldOffset(0x24)]
    [Source("4D3CA0 hands it to 4D3F20 unless it is 0")]
    public int FilterMode;

    /// <summary>The markers are shown</summary>
    [FieldOffset(0x28)]
    [Source("4D3CA0 does nothing when it is 0")]
    public bool IsEnabled;
}

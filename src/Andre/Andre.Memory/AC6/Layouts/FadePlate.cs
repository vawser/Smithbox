using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4FadePlate. One full screen colour that fades from one value to another</summary>
[GameClass("CS::CSFD4FadePlate", Vtable = 0x3A75900, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FadePlate
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Colour of the plate now, RGBA.</summary>
    [FieldOffset(0x10)]
    [Source("12D4D10 moves it towards the next member by the frame time divided by the time left, 12D4C30 returns it")]
    public Vector4 Color;

    /// <summary>Colour the fade ends at.</summary>
    [FieldOffset(0x20)]
    [Source("12D4D10 moves Color towards it and copies it there when the time is over")]
    public Vector4 TargetColor;

    /// <summary>Seconds left of the fade.</summary>
    [FieldOffset(0x38)]
    [Source("12D4D10 takes the frame time away and divides by it for the step of the colour")]
    public float TimeLeft;

    /// <summary>Allocator of the name.</summary>
    [FieldOffset(0x48)]
    [Source("12D4A80 frees long names with it")]
    public nint NameAllocator;

    /// <summary>Name of the plate for debugging.</summary>
    [FieldOffset(0x50)]
    [Source("12D49D0 stores the given name or FadePlate; text of up to 7 characters lies here itself, 12D4A80")]
    public nint Name;

    /// <summary>Number of characters of the name.</summary>
    [FieldOffset(0x60)]
    [Source("12D4A80 sets it to 0 with the name")]
    public long NameLength;

    /// <summary>Room of the name.</summary>
    [FieldOffset(0x68)]
    [Source("12D4A80 compares it with 8 to tell whether the text has its own memory")]
    public long NameCapacity;
}

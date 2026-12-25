using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4FadePlate. One full screen colour that fades from one value to another</summary>
[GameClass("CS::CSFD4FadePlate", Vtable = 0x2C8EC30, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct FadePlate
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Colour of the plate now, RGBA.</summary>
    [FieldOffset(0x10)]
    [Source("C770A0 writes the colour between start and target here")]
    public Vector4 Color;

    /// <summary>Colour the fade starts from.</summary>
    [FieldOffset(0x20)]
    [Source("C770A0 copies it to the colour while the fade rate is 0")]
    public Vector4 StartColor;

    /// <summary>Colour the fade ends at.</summary>
    [FieldOffset(0x30)]
    [Source("C770A0 copies it to the colour when the fade rate reaches 1")]
    public Vector4 TargetColor;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x40)]
    public nint FD4Time;

    /// <summary>Seconds left of the fade.</summary>
    [FieldOffset(0x48)]
    [Source("update subtracts the frame time, divided by the duration for the fade rate")]
    public float TimeLeft;

    /// <summary>Length of the fade in seconds.</summary>
    [FieldOffset(0x58)]
    [Source("C770A0 divides the time left by it")]
    public float Duration;

    /// <summary>Shape of the fade: 0 even, 1 slow start, 2 fast start.</summary>
    [FieldOffset(0x60)]
    [Source("update squares the fade rate, which goes from 0 to 1, for 1 and takes its square root for 2")]
    public byte Easing;

    /// <summary>Allocator of the name.</summary>
    [FieldOffset(0x68)]
    [Source("C76CE0 stores the heap before the text")]
    public nint NameAllocator;

    /// <summary>Name of the plate for debugging.</summary>
    [FieldOffset(0x70)]
    [Source("C76CE0 stores the given name or FadePlate; text of up to 7 characters lies here itself")]
    public nint Name;

    /// <summary>Number of characters of the name.</summary>
    [FieldOffset(0x80)]
    [Source("C76CE0 sets it to 0 before it stores the name")]
    public long NameLength;

    /// <summary>Room of the name.</summary>
    [FieldOffset(0x88)]
    [Source("C76CE0 sets it to 7, the room inside the object")]
    public long NameCapacity;
}

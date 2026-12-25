using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4FadePlate. One full screen colour that fades from one value to another</summary>
[GameClass("CS::CSFD4FadePlate", Vtable = 0x2B6F310, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct FadePlate
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Colour of the plate now, RGBA.</summary>
    [FieldOffset(0x10)]
    [Source("B3CAD0 stores the mix of the next two colours here, the fade system reads it")]
    public Vector4 Color;

    /// <summary>Colour the fade starts from.</summary>
    [FieldOffset(0x20)]
    [Source("B3CAD0 mixes from it at rate 0")]
    public Vector4 StartColor;

    /// <summary>Colour the fade ends at.</summary>
    [FieldOffset(0x30)]
    [Source("B3CAD0 mixes towards it at rate 1")]
    public Vector4 TargetColor;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x40)]
    public nint FD4TimeTemplate_float;

    /// <summary>Seconds left of the fade.</summary>
    [FieldOffset(0x48)]
    [Source("update subtracts the frame time, divided by the duration for the fade rate")]
    public float TimeLeft;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint FD4TimeTemplate_float_50;

    /// <summary>Length of the fade in seconds.</summary>
    [FieldOffset(0x58)]
    [Source("the time left is divided by it")]
    public float Duration;

    /// <summary>Shape of the fade: 0 even, 1 slow start, 2 fast start.</summary>
    [FieldOffset(0x60)]
    [Source("update squares the fade rate, which goes from 0 to 1, for 1 and takes its square root for 2")]
    public byte Easing;

    /// <summary>Allocator of the name.</summary>
    [FieldOffset(0x68)]
    [Source("B3C860 frees long names with it")]
    public nint NameAllocator;

    /// <summary>Name of the plate for debugging.</summary>
    [FieldOffset(0x70)]
    [Source("B3C750 stores the given name or FadePlate; text of up to 7 characters lies here itself, B3C860")]
    public nint Name;

    /// <summary>Number of characters of the name.</summary>
    [FieldOffset(0x80)]
    [Source("B3C860 sets it to 0 with the name")]
    public long NameLength;

    /// <summary>Room of the name.</summary>
    [FieldOffset(0x88)]
    [Source("B3C860 compares it with 8 to tell whether the text has its own memory")]
    public long NameCapacity;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint FD4TimeTemplate_float_A8;
}

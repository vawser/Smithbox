using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrWheelRotModule. Turns the wheels of carriages by the distance moved</summary>
[GameClass("CS::CSChrWheelRotModule", Vtable = 0x2C153E0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSChrWheelRotModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Turns the wheel bones of the model.</summary>
    [FieldOffset(0x10)]
    [Source("same use as in ER, function 4A4940")]
    public CSFD4LocationWheelModifier* WheelModifier;

    /// <summary>Allocator of the Wheels list.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector: allocator at the start")]
    public nint WheelsAllocator;

    /// <summary>First wheel.</summary>
    [FieldOffset(0x20)]
    [Source("DLVector of 48-byte entries: setup 4A5440 adds a wheel with its dummy polygon, type and radius")]
    public nint WheelsBegin;

    /// <summary>Address after the last wheel.</summary>
    [FieldOffset(0x28)]
    [Source("DLVector: end of the used entries")]
    public nint WheelsEnd;

    /// <summary>Address after the last wheel there is room for.</summary>
    [FieldOffset(0x30)]
    [Source("DLVector: end of the buffer")]
    public nint WheelsCapacityEnd;

    /// <summary>Transform of the character at the last update.</summary>
    [FieldOffset(0x40)]
    [Source("update 4A5680 stores the transform of ChrCtrl here and turns the wheels by the way since then; 4A5630 moves its last row with the world's origin")]
    public Matrix4x4 LastChrTransform;

    /// <summary>The wheels are set up on the model.</summary>
    [FieldOffset(0x80)]
    [Source("function 4A4EB0 sets it, and 4A5680 does nothing without it")]
    public bool AreWheelsReady;

    /// <summary>The animation says that the wheels don't turn in this update.</summary>
    [FieldOffset(0x81)]
    [Source("function 4A5620, called by the time act flag event, sets it; update 4A5680 then turns no wheel and clears it")]
    public bool IsWheelRotStopped;

    /// <summary>The module turns wheels.</summary>
    [FieldOffset(0x82)]
    [Source("update 4A5680 and setup 4A4EB0 do nothing without it; starts as true")]
    public bool IsWheelRotEnabled;

    /// <summary>The way since the last update is not counted, as after a jump to another place.</summary>
    [FieldOffset(0x83)]
    [Source("update 4A5680 takes the current transform as LastChrTransform when it is set, and clears it")]
    public bool IsLastTransformStale;

    /// <summary>IsWheelRotStopped of the last update.</summary>
    [FieldOffset(0x91)]
    [Source("update 4A5680 copies IsWheelRotStopped here before clearing it")]
    public bool WasWheelRotStopped;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x92)]
    public byte Unk_92;
}

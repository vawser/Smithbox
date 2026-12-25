using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrWheelRotModule. Turns the wheels of carriages by the distance moved</summary>
[GameClass("CS::CSChrWheelRotModule", Vtable = 0x2A41840, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSChrWheelRotModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Turns the wheel bones of the model.</summary>
    [FieldOffset(0x10)]
    [Source("function 48B950 creates it")]
    public CSFD4LocationWheelModifier* WheelModifier;

    /// <summary>Allocator of the Wheels list.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector: allocator at the start")]
    public nint WheelsAllocator;

    /// <summary>First wheel.</summary>
    [FieldOffset(0x20)]
    [Source("DLVector of 48-byte entries: 48AFA0 adds a wheel with its dummy polygon, type and radius")]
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
    [Source("update 48B3A0 stores the transform of ChrCtrl here and turns the wheels by the way since then; 48B350 moves its last row with the world's origin")]
    public Matrix4x4 LastChrTransform;

    /// <summary>The wheels are set up on the model.</summary>
    [FieldOffset(0x80)]
    [Source("function 48AF60 sets it, 48B150 clears it, and 48B3A0 does nothing without it")]
    public bool AreWheelsReady;

    /// <summary>The animation says that the wheels don't turn in this update.</summary>
    [FieldOffset(0x81)]
    [Source("function 48B340, called by the time act flag event, sets it; update 48B3A0 then turns no wheel and clears it")]
    public bool IsWheelRotStopped;

    /// <summary>The module turns wheels.</summary>
    [FieldOffset(0x82)]
    [Source("update 48B3A0 and setup 48AF60 do nothing without it; starts as true")]
    public bool IsWheelRotEnabled;

    /// <summary>The way since the last update is not counted, as after a jump to another place.</summary>
    [FieldOffset(0x83)]
    [Source("update 48B3A0 takes the current transform as LastChrTransform when it is set, and clears it")]
    public bool IsLastTransformStale;

    /// <summary>Debug: wheelRotType of the first wheel.</summary>
    [FieldOffset(0x84)]
    [Source("function 48B250 copies it from the first wheel, which has it from NpcParam wheelRotType")]
    public byte TestWheelRotType;

    /// <summary>Debug: dummy polygon of the first wheel.</summary>
    [FieldOffset(0x88)]
    [Source("function 48B250 copies it from the first wheel; starts as 600")]
    public int TestWheelDmypolyId;

    /// <summary>Debug: radius of the first wheel in metres.</summary>
    [FieldOffset(0x8C)]
    [Source("function 48B250 copies it from the first wheel, which has it from NpcParam wheelRotRadius")]
    public float TestWheelRadius;

    /// <summary>IsWheelRotStopped of the last update.</summary>
    [FieldOffset(0x91)]
    [Source("update 48B3A0 copies IsWheelRotStopped here before clearing it")]
    public bool WasWheelRotStopped;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x92)]
    public byte Unk_92;
}

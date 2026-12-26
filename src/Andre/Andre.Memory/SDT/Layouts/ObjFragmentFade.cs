using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x310. It has no vtable, so the game doesn't tell its name. Fades the broken pieces of an object out</summary>
[GameClass("NS_SPRJ::ObjIns+310")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct ObjFragmentFade
{
    /// <summary>The object it belongs to.</summary>
    [FieldOffset(0x0)]
    [Source("87D530 makes it with the object")]
    public ObjIns* Object;

    /// <summary>Length of the fade in seconds.</summary>
    [FieldOffset(0x10)]
    [Source("882850 stores ObjectParam.FragmentInvisibleTime; 882A80 fades while RemainingTime is below it")]
    public float FadeTime;

    /// <summary>Wait and fade together, in seconds.</summary>
    [FieldOffset(0x20)]
    [Source("882850 adds ObjectParam.FragmentInvisibleWaitTime to the fade time")]
    public float TotalTime;

    /// <summary>Seconds until the pieces are gone.</summary>
    [FieldOffset(0x30)]
    [Source("882850 starts it at TotalTime, 882A80 takes the frame time off")]
    public float RemainingTime;
}

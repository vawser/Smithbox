using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x2F8. It has no vtable, so the game doesn't tell its name. Lets the wind push an object</summary>
[GameClass("NS_SPRJ::ObjIns+2F8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ObjWindEffect
{
    /// <summary>The object it belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("87D530 makes it with the object")]
    public ObjIns* Object;

    /// <summary>windEffectType of the param row.</summary>
    [FieldOffset(0x30)]
    [Source("87D530 copies ObjectParam.windEffectType; debug menu Wind Effect Module")]
    public int WindType;

    /// <summary>windEffectRate of the param row.</summary>
    [FieldOffset(0x34)]
    [Source("87D530 copies ObjectParam.windEffectRate; debug menu Wind Effect Module")]
    public float WindRate;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehTimeActAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkBehTimeActAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjHkBehTimeActAdapterImplement
{
    /// <summary>Steps the TAE of an animation that a behavior plays</summary>
    [FieldOffset(0x0)]
    [Source("1042480 sets it to B5C920; 1017EE0 calls it")]
    public nint UpdateCallback;

    /// <summary>Asks the TAE of an animation for its blend time</summary>
    [FieldOffset(0x8)]
    [Source("1042480 sets it to B5C170, which looks up the TAE of an animation and returns the entry of its blend table for SprjChrTimeActModule's SpecialBlend (9840F0), -1 when there is no TAE; 1017F80 calls it")]
    public nint BlendTimeCallback;
}

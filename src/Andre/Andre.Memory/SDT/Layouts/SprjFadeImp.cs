using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFadeImp</summary>
[GameClass("NS_SPRJ::SprjFadeImp", Vtable = 0x2B4E210, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SprjFadeImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("F29020 creates it and hands it each plate; F291B0 deletes it")]
    public FadeSystem* FadeSystem;

    /// <summary>The plates that darken or colour the screen, one per kind of fade.</summary>
    [FieldOffset(0x10)]
    [Source("F29020 creates eight plates here; F291B0 releases them")]
    public fixed ulong FadePlates[8];

    /// <summary>Off means no fade is shown.</summary>
    [FieldOffset(0x50)]
    [Source("label フェード有効 (fade enabled) in F29C70; F296B0 does nothing without it; the constructor sets 1")]
    public bool IsEnabled;
}

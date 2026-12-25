using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFadeImp</summary>
[GameClass("CS::CSFadeImp", Vtable = 0x2B6F818, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSFadeImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("B3E810 creates it and hands it each plate; B3E9B0 deletes it")]
    public FadeSystem* FadeSystem;

    /// <summary>The plates that darken or color the screen, one per kind of fade.</summary>
    [FieldOffset(0x10)]
    [Source("B3E810 creates nine plates here; B3E9B0 releases them")]
    public fixed ulong FadePlates[9];

    /// <summary>Off means no fade is shown.</summary>
    [FieldOffset(0x58)]
    [Source("B3F2F0 applies no fade and B3EDE0 returns no colour when it is 0")]
    public bool IsEnabled;

    /// <summary>How strongly fade plate 8 blurs the picture; the last plate drives this blur instead of a colour.</summary>
    [FieldOffset(0x5C)]
    [Source("B3F2F0 multiplies the strength of fade plate 8 by it and writes it into GXSceneBokehFilter, 10 by default")]
    public float BokehScale;
}

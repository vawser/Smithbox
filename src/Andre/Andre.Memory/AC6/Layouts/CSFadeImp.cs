using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFadeImp</summary>
[GameClass("CS::CSFadeImp", Vtable = 0x3A76028, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSFadeImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of four fade systems; mixes the plates InRemo and EventExceptFE.</summary>
    [FieldOffset(0x8)]
    [Source("12D6A80 creates four of them here and hands each plate to the one the table at 4CB9BD0 names; 12D6C40 deletes them")]
    public FadeSystem* FadeSystem0;

    /// <summary>Mixes the plate EventExceptTextEffect.</summary>
    [FieldOffset(0x10)]
    [Source("12D6A80, second of the four")]
    public FadeSystem* FadeSystem1;

    /// <summary>Mixes the plates Title, MapIn, InGame, Remo, Ending, Event, AutoNavi and SoftwareKeyboard.</summary>
    [FieldOffset(0x18)]
    [Source("12D6A80, third of the four")]
    public FadeSystem* FadeSystem2;

    /// <summary>Mixes the plate InGameChroma.</summary>
    [FieldOffset(0x20)]
    [Source("12D6A80, last of the four")]
    public FadeSystem* FadeSystem3;

    /// <summary>The plates that darken or color the screen, in this order: Title, MapIn, InGame, Remo, InRemo, Ending, Event, EventExceptFE, EventExceptTextEffect, InGameChroma, AutoNavi, SoftwareKeyboard.</summary>
    [FieldOffset(0x28)]
    [Source("12D6A80 creates twelve plates here, named by the table at 4CB9BD0; 12D6C40 releases them")]
    public fixed ulong FadePlates[12];

    /// <summary>Off means no fade is shown.</summary>
    [FieldOffset(0x88)]
    [Source("12D73E0 applies no fade and 12D70F0 returns no colour when it is 0; 12D6A80 sets 1")]
    public bool IsEnabled;
}

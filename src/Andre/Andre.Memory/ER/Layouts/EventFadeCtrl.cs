using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSEventManImp points to at 0xD0. It has no vtable, so the game doesn't tell its name. A screen fade that an event started.</summary>
[GameClass("CS::CSEventManImp+D0", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct EventFadeCtrl
{
    [FieldOffset(0x0)]
    [Source("602AE0 clears it when the fade it watches has ended")]
    public bool IsActive;

    /// <summary>Which fade of CSFade it uses.</summary>
    [FieldOffset(0x4)]
    [Source("passed to CSFade as the fade to read and set")]
    public int FadeIndex;

    [FieldOffset(0x8)]
    [Source("602AE0 and 602770 give the fade this colour when it is over")]
    public fixed float EndColor[4];
}

using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAddWeaponHoldAnimModule points to at 0x10. It has no vtable, so the game doesn't tell its name. An added animation for held weapons that is playing</summary>
[GameClass("CS::CSAddWeaponHoldAnimModule+10", Size = 0x2C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct CSWeaponHoldAnim
{
    /// <summary>Animation slot of the model it plays in.</summary>
    [FieldOffset(0xC)]
    [Source("update 76CDC0 stores the slot it took from FreeAnimSlots and puts it back there at the end")]
    public int AnimSlot;

    /// <summary>Number of the added animation.</summary>
    [FieldOffset(0x10)]
    [Source("update 76CDC0 looks for the animation of the held weapon with it")]
    public int AnimId;

    /// <summary>How strongly the animation shows.</summary>
    [FieldOffset(0x14)]
    [Source("update 76CDC0 blends it from the request; the animation ends when it is 0")]
    public float Weight;

    /// <summary>Time in seconds the animation takes to fade out.</summary>
    [FieldOffset(0x18)]
    [Source("update 76CDC0 copies it from the request and hands it to 3A52B0 at the end")]
    public float FadeOutTime;

    /// <summary>Strength at the start of the current blend.</summary>
    [FieldOffset(0x1C)]
    [Source("update 76CDC0 stores the current strength when a new blend starts")]
    public float BlendStartWeight;

    /// <summary>Length of the current blend in seconds; 0 is none.</summary>
    [FieldOffset(0x24)]
    [Source("update 76CDC0 divides BlendTime by it, and sets it to 0 when the blend is done")]
    public float BlendDuration;

    /// <summary>Seconds since the current blend started.</summary>
    [FieldOffset(0x28)]
    [Source("update 76CDC0 adds the frame time to it")]
    public float BlendTime;
}

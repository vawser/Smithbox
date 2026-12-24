using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventSimpleInfo. Small states that event instructions share with the rest of the game.</summary>
[GameClass("CS::CSEventSimpleInfo", Vtable = 0x2A7A2F0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEventSimpleInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("60AB20 sends OnNpServerSignOut to the event script once")]
    public bool HasHandledSignOut;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>Seconds until the player state changed for an event fade is put back, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("counts down in 60AF60; set by EMEVD 2004[77] and 2004[85]")]
    public float FadeResetTime;

    /// <summary>An event has faded the screen out.</summary>
    [FieldOffset(0x30)]
    [Source("60ABE0 and 60AD70 set it when the fade alpha is above 0")]
    public bool IsScreenFaded;

    [FieldOffset(0x31)]
    public byte Unk_31;

    [FieldOffset(0x32)]
    [Source("read by EcTestIsPlayerRespawnedInColiseum")]
    public bool HasRespawnedInColiseum;
}

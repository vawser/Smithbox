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

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 60B0C0; compared with argument r9; compared with .</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>The state the player is put back to.</summary>
    [FieldOffset(0x28)]
    [Source("60AF60 passes it to 5F82B0 when FadeResetTime is over")]
    public bool FadeResetState;

    /// <summary>Seconds until the player state changed for an event fade is put back, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("counts down in 60AF60; set by EMEVD 2004[77] and 2004[85]")]
    public float FadeResetTime;

    /// <summary>An event has faded the screen out.</summary>
    [FieldOffset(0x30)]
    [Source("60ABE0 and 60AD70 set it when the fade alpha is above 0")]
    public bool IsScreenFaded;

    /// <summary>Not named yet. Seen: returned by 60AB00; asked for through 60AB00 by 5F2D50; asked for through 60AB00 by 5FCC80.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;

    [FieldOffset(0x32)]
    [Source("read by EcTestIsPlayerRespawnedInColiseum")]
    public bool HasRespawnedInColiseum;
}

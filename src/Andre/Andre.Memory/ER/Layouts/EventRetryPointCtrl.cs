using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSEventManImp points to at 0xE0. It has no vtable, so the game doesn't tell its name. The Stakes of Marika of the loaded maps.</summary>
[GameClass("CS::CSEventManImp+E0", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct EventRetryPointCtrl
{
    [FieldOffset(0x0)]
    [Source("list allocator, 6093A0 and 609AF0")]
    public nint RetryPointsAllocator;

    /// <summary>Head of the list of retry points.</summary>
    [FieldOffset(0x8)]
    [Source("609560 adds a point for each MSB retry point event of a map, 6097F0 removes those of a map")]
    public nint RetryPointsHead;

    [FieldOffset(0x10)]
    [Source("list size beside its head")]
    public long RetryPointCount;

    /// <summary>The Stake of Marika offered for the respawn.</summary>
    [FieldOffset(0x18)]
    [Source("6098C0 stores the nearest usable point in the frame the player dies, null when alive")]
    public nint DeathRetryPoint;

    [FieldOffset(0x20)]
    [Source("6098C0 stores the player's dead state each frame")]
    public bool WasPlayerDead;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x21)]
    public byte Unk_21;
}

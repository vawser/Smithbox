using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjRouteManager points to at 0xB0. It has no vtable, so the game doesn't tell its name. Notices when a character walks but does not get ahead.</summary>
[GameClass("NS_SPRJ::SprjRouteManager+B0", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RouteStuckCheck
{
    [FieldOffset(0x0)]
    [Source("5B8C00 stores the position of the character and adds the way from the last one to WalkedDistance")]
    public Vector4 LastPosition;

    /// <summary>Seconds since the check started.</summary>
    [FieldOffset(0x10)]
    [Source("5B8C00 counts it up and compares it with 1 or 3")]
    public float ElapsedTime;

    /// <summary>Metres walked since the check started.</summary>
    [FieldOffset(0x14)]
    [Source("5B8C00 compares it with 0.2 or 2 when the time is up")]
    public float WalkedDistance;

    /// <summary>The character did not get ahead.</summary>
    [FieldOffset(0x18)]
    [Source("5B8C00 sets it when WalkedDistance is too short at the end of the time; 5BA2A0 returns it")]
    public bool IsStuck;

    /// <summary>0 at least 0.2 metres in 1 second, 1 at least 2 metres in 3 seconds.</summary>
    [FieldOffset(0x19)]
    [Source("constructor 5B8610 stores its argument, 5B8C00 picks the limits by it")]
    public bool UsesLongCheck;
}

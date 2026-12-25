using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSInteractiveSfxMan. Its size isn't known: the struct ends at the last field found. Smoke and similar effects that react to things flying through them.</summary>
[GameClass("CSInteractiveSfxMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2009)]
public unsafe struct CSInteractiveSfxMan
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CSInteractiveSfxMan.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Addresses of the reacting effects, filled from the front.</summary>
    [FieldOffset(0x8)]
    [Source("120B3C0 looks for one that fits, else makes one in the first free place; 120B590 updates all")]
    public fixed ulong InteractiveSfx[1024];

    /// <summary>Debug: draws the reacting effects.</summary>
    [FieldOffset(0x2008)]
    [Source("120B590 then draws every effect with a debug drawer")]
    public bool DrawDebug;
}

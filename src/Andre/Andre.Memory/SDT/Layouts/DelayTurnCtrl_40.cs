using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::DelayTurnCtrl points to at 0x40. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::DelayTurnCtrl+40")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct DelayTurnCtrl_40
{
    /// <summary>Not named yet. Seen: points to an object: reads its +24 (Float32); points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}

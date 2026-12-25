using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSSessionManagerImp points to at 0x158. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSSessionManagerImp+158")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSSessionManager_158
{
    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); returned by 93BEC0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}

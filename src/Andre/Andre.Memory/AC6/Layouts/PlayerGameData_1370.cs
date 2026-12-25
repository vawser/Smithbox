using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerGameData points to at 0x1370. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerGameData+1370")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct PlayerGameData_1370
{
    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}

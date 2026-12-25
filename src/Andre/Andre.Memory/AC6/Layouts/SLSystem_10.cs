using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What SaveLoad2::SLSystemImpl points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("SaveLoad2::SLSystemImpl+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct SLSystem_10
{
    /// <summary>Not named yet. Seen: copied to SaveLoad2::SLSystemImpl+10+10; compared with SaveLoad2::SLSystemImpl+10+10; points to an object: reads its +278 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with a calculation with SaveLoad2::SLSystemImpl+10+8; compared with SaveLoad2::SLSystemImpl+10+8; set to SaveLoad2::SLSystemImpl+10+8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 2F0C970; tested for 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;
}

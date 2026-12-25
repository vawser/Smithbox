using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ReplayManipulator points to at 0x138. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ReplayManipulator+138")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct ReplayManipulator_138
{
    /// <summary>Not named yet. Seen: returned by 4E96E0; passed as rdx to 4C5580; passed as xmm0 to 4C5580.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Not named yet. Seen: xor a calculation with CS::ReplayManipulator+138+34.</summary>
    [FieldOffset(0x34)]
    public uint Unk_34;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (xor CS::ReplayManipulator+138+38); used in xor with a calculation with CS::ReplayManipulator+138+38; xor a calculation with CS::ReplayManipulator+138+38.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: xor a calculation with CS::ReplayManipulator+138+3C.</summary>
    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;
}

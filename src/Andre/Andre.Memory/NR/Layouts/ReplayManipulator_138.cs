using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ReplayManipulator points to at 0x138. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ReplayManipulator+138")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct ReplayManipulator_138
{
    /// <summary>Not named yet. Seen: returned by 4F5180; passed as xmm0 to B91052; passed as rdx to B91052.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: returned by 4F53A0; passed as xmm0 to 3B1B00; addss CS::ReplayManipulator+108 FrameTimeRemaining.</summary>
    [FieldOffset(0x44)]
    public float Unk_44;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::PadManipulator points to at 0x100. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PadManipulator+100")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct PadManipulator_100
{
    /// <summary>Not named yet. Seen: compared with -1; address passed as r8 to 61F570; address passed as r8 to 24FEAE0.</summary>
    [FieldOffset(0x4)]
    public uint Unk_4;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or a calculation with CS::PadManipulator+100+C); used in xor with the result of 133F90; xor a calculation with CS::PadManipulator+100+C.</summary>
    [FieldOffset(0xC)]
    public uint Unk_C;

    /// <summary>Not named yet. Seen: xor a calculation with CS::PadManipulator+100+10; used in xor with a calculation with the result of 133F90; xor the result of 133F90.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;
}

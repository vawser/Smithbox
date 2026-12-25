using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EzChildStepBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStepBase")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStepBase
{
    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 17CB290; set through 17CEB60 to the result of 1261720 sets up or destroys CS::InGameStep, by 1282F30.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPauseManImp</summary>
[GameClass("CS::CSPauseManImp", Vtable = 0x2C23330, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSPauseMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;
}

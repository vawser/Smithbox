using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FallDieCam</summary>
[GameClass("CS::FallDieCam", Vtable = 0x37D5DE0, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct FallDieCam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 6F4F40 virtual CS::FallDieCam[28].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 6F4F80 virtual CS::FallDieCam[30].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}

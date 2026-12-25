using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WalkAnim</summary>
[GameClass("CS::WalkAnim", Vtable = 0x2A31470, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct WalkAnim
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with -1; set to CS::WalkAnim+50; set to -1.</summary>
    [FieldOffset(0x54)]
    public uint Unk_54;
}

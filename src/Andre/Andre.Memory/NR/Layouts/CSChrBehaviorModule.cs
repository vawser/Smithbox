using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorModule</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x2C0FEF0, Size = 0x19F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19F0)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x15B0)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x1800)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x1960)] public ulong Unk_1960;
    [FieldOffset(0x1968)] public ulong Unk_1968;
}

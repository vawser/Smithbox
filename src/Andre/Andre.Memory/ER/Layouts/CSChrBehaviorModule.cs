using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorModule</summary>
[GameClass("CS::CSChrBehaviorModule", Vtable = 0x2A37D58, Size = 0x19C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19C0)]
public unsafe struct CSChrBehaviorModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x15B0)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x17B0)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x1930)] public ulong Unk_1930;
    [FieldOffset(0x1938)] public ulong Unk_1938;
    [FieldOffset(0x1958)] public ulong Unk_1958;
    [FieldOffset(0x1960)] public ulong Unk_1960;
    [FieldOffset(0x1988)] public ulong Unk_1988;
    [FieldOffset(0x1990)] public ulong Unk_1990;
}

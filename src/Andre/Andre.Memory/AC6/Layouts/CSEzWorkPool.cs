using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEzWorkPool. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEzWorkPool")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEzWorkPool
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public nint Unk_8;
    [FieldOffset(0x10)] public nint Unk_10;
    [FieldOffset(0x18)] public CSEzWorkPool_18* Unk_18;
    [FieldOffset(0x20)] public nint Unk_20;
    [FieldOffset(0x28)] public nint Unk_28;
    [FieldOffset(0x30)] public nint Unk_30;
    [FieldOffset(0x38)] public nint Unk_38;
    [FieldOffset(0x40)] public nint Unk_40;
    [FieldOffset(0x48)] public CSEzWorkPool_48* Unk_48;
    [FieldOffset(0x50)] public nint Unk_50;
}

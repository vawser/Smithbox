using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventGeneratorCtrl</summary>
[GameClass("CS::CSEventGeneratorCtrl", Vtable = 0x2A78838, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventGeneratorCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
}

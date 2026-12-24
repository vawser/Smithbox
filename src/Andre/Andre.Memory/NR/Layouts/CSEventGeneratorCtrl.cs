using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventGeneratorCtrl</summary>
[GameClass("CS::CSEventGeneratorCtrl", Vtable = 0x2C2C528, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventGeneratorCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}

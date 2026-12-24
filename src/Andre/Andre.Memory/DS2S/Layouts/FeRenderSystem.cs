using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>FeRenderSystem</summary>
[GameClass("FeRenderSystem", Vtable = 0x11D99E8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct FeRenderSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}

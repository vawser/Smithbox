using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSTargetVelocityRecorder. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSTargetVelocityRecorder", Vtable = 0x2746848)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF40)]
public unsafe struct CSTargetVelocityRecorder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF18)]
    public ulong Unk_F18;

    [FieldOffset(0xF20)]
    public Vector4 Unk_F20;

    [FieldOffset(0xF30)]
    public Vector4 Unk_F30;
}

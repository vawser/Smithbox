using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>KatanaDrawSystem</summary>
[GameClass("KatanaDrawSystem", Vtable = 0x10F5428, Size = 0x1FE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1FE0)]
public unsafe struct KatanaDrawSystem
{
    [FieldOffset(0x0)]
    public AppFlverShaderReloadListener Base;

    [FieldOffset(0x1F30)]
    public ulong Unk_1F30;

    [FieldOffset(0x1F38)]
    public Texture2D Texture2D;

    [FieldOffset(0x1FC0)]
    public ushort Unk_1FC0;

    [FieldOffset(0x1FC4)]
    public float Unk_1FC4;

    [FieldOffset(0x1FD0)]
    public byte Unk_1FD0;

    [FieldOffset(0x1FD4)]
    public float Unk_1FD4;

    [FieldOffset(0x1FD8)]
    public float Unk_1FD8;

    [FieldOffset(0x1FDC)]
    public ushort Unk_1FDC;

    [FieldOffset(0x1FDE)]
    public byte Unk_1FDE;
}

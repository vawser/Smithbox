using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4TimeTemplate&lt;float&gt;</summary>
[GameClass("FD4::FD4TimeTemplate<float>", Vtable = 0x2948008, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4TimeTemplate_float
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public float Unk_8;

    [FieldOffset(0x10)]
    public sbyte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public ushort Unk_12;

    [FieldOffset(0x18)]
    public FD4TimeTemplate_float* Unk_18;
}

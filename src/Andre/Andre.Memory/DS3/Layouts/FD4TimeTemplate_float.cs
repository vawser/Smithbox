using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4TimeTemplate&lt;float&gt;</summary>
[GameClass("FD4::FD4TimeTemplate<float>", Vtable = 0x27457C8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4TimeTemplate_float
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}

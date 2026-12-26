using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4TimeTemplate&lt;float&gt;</summary>
[GameClass("FD4::FD4TimeTemplate<float>", Vtable = 0x2948008, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FD4TimeTemplate_float
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public float Time;
}

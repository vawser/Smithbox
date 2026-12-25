using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4TimeTemplate&lt;float&gt;</summary>
[GameClass("FD4::FD4TimeTemplate<float>", Vtable = 0x42344C8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4TimeTemplate_float
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Time in seconds.</summary>
    [FieldOffset(0x8)]
    [Source("33C1B0 multiplies it, 47C0E0 adds it to a timer")]
    public float Time;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4TimeTemplate&lt;float&gt;</summary>
[GameClass("FD4::FD4TimeTemplate<float>", Vtable = 0x2BDA580, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FD4TimeTemplate_float
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Time in seconds.</summary>
    [FieldOffset(0x8)]
    [Source("FA61E0 constructor argument")]
    public float Time;
}

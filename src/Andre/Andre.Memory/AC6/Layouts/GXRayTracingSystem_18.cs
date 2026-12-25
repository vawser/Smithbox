using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXRT::GXRayTracingSystem points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXRT::GXRayTracingSystem+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GXRayTracingSystem_18
{
    /// <summary>Not named yet. Seen: points to an object: reads its +198 (Packed128_Float32); points to an object: reads its +1A3 (UInt8); points to an object: reads its +1A4 (UInt32).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSExtparamResolver_forSfx</summary>
[GameClass("CS::CSExtparamResolver_forSfx", Vtable = 0x2A7BBC8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSExtparamResolver_forSfx
{
    [FieldOffset(0x0)]
    public CSExtparamResolver Base;

    /// <summary>Distance the expression reads, in metres</summary>
    [FieldOffset(0x10)]
    [Source("D9A630 and D994A0 store the distance from the camera to the map marker")]
    public float Distance;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBoidsTarget</summary>
[GameClass("NS_SPRJ::SprjBoidsTarget", Vtable = 0x2946E40, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjBoidsTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +30 (Packed128_Float32); set through 612660 to argument rcx, by 5A4470; set through 612660 to argument rcx, by 5A43F0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: returned by 5A50F0 virtual NS_SPRJ::SprjBoidsTarget[90]; set to argument xmm2.</summary>
    [FieldOffset(0x10)]
    public float Unk_10;
}

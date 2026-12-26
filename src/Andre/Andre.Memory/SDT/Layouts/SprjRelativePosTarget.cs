using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjRelativePosTarget</summary>
[GameClass("NS_SPRJ::SprjRelativePosTarget", Vtable = 0x2960140, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjRelativePosTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with -2; set to argument rdx; set to -2.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: set to a calculation with a calculation with argument xmm3.</summary>
    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    /// <summary>Not named yet. Seen: returned by 603E50 virtual NS_SPRJ::SprjRelativePosTarget[90]; set to 0.</summary>
    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 6045E0; set through 612840 to argument rcx, by 5FFEC0; set to argument rdx.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}

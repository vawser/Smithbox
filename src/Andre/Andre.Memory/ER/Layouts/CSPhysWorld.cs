using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPhysWorld</summary>
[GameClass("CS::CSPhysWorld", Vtable = 0x2B98A68, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSPhysWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Havok's physics world<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("created by 18A9CC0 in the constructor")]
    public nint World;

    /// <summary>Not named yet. Seen: passed as rcx to 1684500; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}

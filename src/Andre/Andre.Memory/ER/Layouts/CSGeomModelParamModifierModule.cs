using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGeomModelParamModifierModule</summary>
[GameClass("CS::CSGeomModelParamModifierModule", Vtable = 0x2A8C950, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSGeomModelParamModifierModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B67180.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXShadowParamManager</summary>
[GameClass("GXSR::GXShadowParamManager", Vtable = 0x3256AE0, Size = 0x3B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3B0)]
public unsafe struct GXShadowParamManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 2BC740; points to a table of 1-byte steps (UInt16); is an index into a table.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x280)]
    public GXShadowParam GXShadowParam;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;
}

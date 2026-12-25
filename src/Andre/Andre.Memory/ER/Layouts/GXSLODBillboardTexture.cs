using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardTexture</summary>
[GameClass("GXSR::GXSLODBillboardTexture", Vtable = 0x305C4B8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXSLODBillboardTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B59660.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: used in sub with GXSR::GXSLODBillboardTexture+28; tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to the result of 1C72D30; compared with GXSR::GXSLODBillboardTexture+48; is an index into a table.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (add GXSR::GXSLODBillboardTexture+48); changed by a calculation with itself (add the result of 1C72D30); compared with GXSR::GXSLODBillboardTexture+40.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}

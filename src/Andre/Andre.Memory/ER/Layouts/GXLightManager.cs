using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXLightManager</summary>
[GameClass("GXSR::GXLightManager", Vtable = 0x2F13968, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXLightManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 1A28F00.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 1A28F00; tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rdx to 1A28F00; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r8 to 1A28F00.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: passed as rcx to 1A28F00; tested for 0; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as rdx to 1A28F00; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}

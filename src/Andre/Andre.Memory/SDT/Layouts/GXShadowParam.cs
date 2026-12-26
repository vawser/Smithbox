using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXShadowParam</summary>
[GameClass("GXSR::GXShadowParam", Vtable = 0x3256B00, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct GXShadowParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rdx to 227F30; address passed as rcx to 228140; address passed as rdx to 17CA40.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xC8)]
    public byte Unk_C8;

    /// <summary>Not named yet. Seen: compared with 3; compared with 2; compared with 12h.</summary>
    [FieldOffset(0xEC)]
    public uint Unk_EC;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt8); returned by 2BD0B0; passed as rcx to 227F30.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to argument rdx; set to 0.</summary>
    [FieldOffset(0x110)]
    public uint Unk_110;

    /// <summary>Not named yet. Seen: passed as rdx to 228040; set to argument r8.</summary>
    [FieldOffset(0x114)]
    public uint Unk_114;
}

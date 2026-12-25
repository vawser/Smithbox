using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4MdlMtx</summary>
[GameClass("CS::CSFD4MdlMtx", Vtable = 0x3A871E8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSFD4MdlMtx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 50; points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with argument r8; compared with 0; compared with argument r9.</summary>
    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Not named yet. Seen: set to a pointer to CS::CSFD4MdlMtx+30 (on CS::CSFD4TempMdlMtx); set to a pointer to CS::CSFD4MdlMtx+30; set to the result of 2923890.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}

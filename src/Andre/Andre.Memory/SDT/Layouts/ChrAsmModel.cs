using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrAsmModel</summary>
[GameClass("NS_SPRJ::ChrAsmModel", Vtable = 0x2B2CFC0, Size = 0x630)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x630)]
public unsafe struct ChrAsmModel
{
    [FieldOffset(0x0)]
    public SprjAsmModel Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); address passed as rcx to 237A000.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64); tested for 0.</summary>
    [FieldOffset(0x270)]
    public ulong Unk_270;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 18h); or; and FDh.</summary>
    [FieldOffset(0x484)]
    public byte Unk_484;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to 23595A0.</summary>
    [FieldOffset(0x568)]
    public ulong Unk_568;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x5B8)]
    public ulong Unk_5B8;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrDockingEdgeSelector</summary>
[GameClass("NS_SPRJ::CSChrDockingEdgeSelector", Vtable = 0x2A7E1C0, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSChrDockingEdgeSelector
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to 40A00000h.</summary>
    [FieldOffset(0x3C)]
    public ulong Unk_3C;

    /// <summary>Not named yet. Seen: set to 42940000h.</summary>
    [FieldOffset(0x44)]
    public ulong Unk_44;

    /// <summary>Not named yet. Seen: set to 40A00000h.</summary>
    [FieldOffset(0x4C)]
    public ulong Unk_4C;

    /// <summary>Not named yet. Seen: set to 42940000h.</summary>
    [FieldOffset(0x54)]
    public ulong Unk_54;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2F29C0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x208)]
    public ulong Unk_208;
}

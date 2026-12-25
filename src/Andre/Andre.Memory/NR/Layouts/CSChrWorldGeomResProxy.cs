using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrWorldGeomResProxy</summary>
[GameClass("CS::CSChrWorldGeomResProxy", Vtable = 0x2C16EF0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrWorldGeomResProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +194 (UInt32); passed as rcx to 4D1CD7; passed as rcx to 716EE0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0x22)]
    public byte Unk_22;
}

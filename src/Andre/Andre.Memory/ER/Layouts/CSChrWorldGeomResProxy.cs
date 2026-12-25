using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrWorldGeomResProxy</summary>
[GameClass("CS::CSChrWorldGeomResProxy", Vtable = 0x2A48140, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrWorldGeomResProxy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 6D1B90; points to an object: reads its +1B (UInt8); points to an object: reads its +194 (UInt32).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x22)]
    public byte Unk_22;
}

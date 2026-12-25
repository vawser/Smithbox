using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPhysSysIns</summary>
[GameClass("CS::CSPhysSysIns", Vtable = 0x2B98098, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSPhysSysIns
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    /// <summary>Not named yet. Seen: unpcklps CS::CSPhysSysIns+6C.</summary>
    [FieldOffset(0x64)]
    public float Unk_64;

    /// <summary>Not named yet. Seen: passed as xmm2 to 1EC4940.</summary>
    [FieldOffset(0x68)]
    public float Unk_68;

    /// <summary>Not named yet. Seen: passed as xmm0 to C8A6D0; used in unpcklps with CS::CSPhysSysIns+64.</summary>
    [FieldOffset(0x6C)]
    public float Unk_6C;

    /// <summary>Not named yet. Seen: set to the result of C6FF60; points to an object: reads its +28 (UInt64); points to an object: reads its +30 (Int32).</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public CSPhysicsAppendData PhysicsAppendData;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); points to a table of 1-byte steps (UInt8).</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: set to a calculation with CS::CSPhysSysIns+C0; points to a table of 1-byte steps (UInt16); points to a table of 1-byte steps (UInt8).</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}

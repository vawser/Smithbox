using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPhysSysIns</summary>
[GameClass("CS::CSPhysSysIns", Vtable = 0x2C9ED70, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSPhysSysIns
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    [FieldOffset(0x64)]
    public float Unk_64;

    [FieldOffset(0x68)]
    public float Unk_68;

    [FieldOffset(0x6C)]
    public float Unk_6C;

    /// <summary>Not named yet. Seen: set to the result of DAE690; points to an object: reads its +30 (Int32); points to an object: reads its +40 (Int32).</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public CSPhysicsAppendData PhysicsAppendData;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xE8)]
    public byte Unk_E8;

    [FieldOffset(0xEC)]
    public byte Unk_EC;
}

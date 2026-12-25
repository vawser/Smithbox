using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldGridAreaInfo</summary>
[GameClass("CS::WorldGridAreaInfo", Vtable = 0x38A4F30, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct WorldGridAreaInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to Fh.</summary>
    [FieldOffset(0x44)]
    public uint Unk_44;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; set to Fh.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: passed as xmm1 to 5AF492B; used in subss with CS::WorldGridAreaInfo+6C; used in addss with a calculation with CS::WorldGridAreaInfo+6C.</summary>
    [FieldOffset(0x64)]
    public float Unk_64;

    /// <summary>Not named yet. Seen: passed as xmm1 to 5ADC485; passed as xmm0 to 5AF492B; used in addss with CS::WorldGridAreaInfo+74.</summary>
    [FieldOffset(0x68)]
    public float Unk_68;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::WorldGridAreaInfo+64); changed by a calculation with itself (subss CS::WorldGridAreaInfo+64); changed by a calculation with itself (addss CS::WorldGridAreaInfo+6C).</summary>
    [FieldOffset(0x6C)]
    public float Unk_6C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::WorldGridAreaInfo+70).</summary>
    [FieldOffset(0x70)]
    public float Unk_70;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::WorldGridAreaInfo+68); changed by a calculation with itself (addss CS::WorldGridAreaInfo+74); compared with a calculation with CS::WorldGridAreaInfo+68.</summary>
    [FieldOffset(0x74)]
    public float Unk_74;

    /// <summary>Not named yet. Seen: set to the result of 654EFF6; set to 1f.</summary>
    [FieldOffset(0x78)]
    public float Unk_78;

    [FieldOffset(0x88)]
    public WorldBlockInfo* WorldBlockInfo;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B93B7C.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: set to the result of B42F50; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B50930.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: set to the result of B4FF90; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}

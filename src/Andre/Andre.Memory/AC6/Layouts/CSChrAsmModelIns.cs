using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrAsmModelIns. Its size isn't known: the struct ends at the last field found. Model of an AC, put together from separate models of parts and weapons</summary>
[GameClass("CS::CSChrAsmModelIns")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1B)]
public unsafe struct CSChrAsmModelIns
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSChrAsmModelIns.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Skeleton model that the parts are attached to.</summary>
    [FieldOffset(0x8)]
    [Source("B639F0 hands in ChrIns ModelIns; 10E8040 and 10E8EE0 use it")]
    public CSModelIns* BodyModel;

    /// <summary>Not named yet. Seen: passed as rdx to 1105DA0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +60 (UInt64); points to an object: reads its +68 (Int32).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 1106820; passed as rcx to 1108AC0; passed as rcx to 1109100.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x82)]
    public byte Unk_82;

    /// <summary>Bit 0: IsMainPlayer. The model of the player of this PC (B639F0 calls 10E1AA0 with the result of 741000 (is it the main player))</summary>
    [FieldOffset(0x84)]
    public byte Flags_84;
    public readonly bool IsMainPlayer => (Flags_84 >> 0 & 1) != 0;

    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Models of the parts, one for each slot of AsmModelRes; null when empty (pointers).</summary>
    [FieldOffset(0xA8)]
    [Source("10DDFF0 and 10E0390 go through 33 entries")]
    public fixed ulong PartModels[33];

    /// <summary>Finds the dummy points of the part in the same slot (pointers).</summary>
    [FieldOffset(0x1B0)]
    [Source("10DDFF0 uses the entry 108 behind the model of the part")]
    public fixed ulong PartDmypolyProxies[33];

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 10.</summary>
    [FieldOffset(0x330)]
    public ulong Unk_330;

    /// <summary>Not named yet. Seen: used in addss with CS::CSChrAsmModelIns+7B4.</summary>
    [FieldOffset(0x7B0)]
    public float Unk_7B0;

    /// <summary>Not named yet. Seen: addss CS::CSChrAsmModelIns+7B0.</summary>
    [FieldOffset(0x7B4)]
    public float Unk_7B4;

    [FieldOffset(0x7C4)]
    public float Unk_7C4;

    /// <summary>Not named yet. Seen: passed as xmm0 to 292A3B0.</summary>
    [FieldOffset(0x7D4)]
    public float Unk_7D4;

    [FieldOffset(0x82C)]
    public float Unk_82C;

    /// <summary>Not named yet. Seen: passed as xmm1 to 292A3B0.</summary>
    [FieldOffset(0x830)]
    public float Unk_830;

    /// <summary>Not named yet. Seen: passed as r8 to 11078B0.</summary>
    [FieldOffset(0x834)]
    public uint Unk_834;

    /// <summary>Not named yet. Seen: passed as r8 to 7287D9; passed as r8 to 11078B0.</summary>
    [FieldOffset(0x838)]
    public uint Unk_838;

    /// <summary>Not named yet. Seen: returned by 10DF3D0; passed as xmm1 to 10E13D0; passed as xmm0 to 10E13D0.</summary>
    [FieldOffset(0x840)]
    public float Unk_840;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 8BCB60.</summary>
    [FieldOffset(0x898)]
    public ulong Unk_898;

    /// <summary>Not named yet. Seen: passed as r8 to 7287D9; set through 10E1690 to 0, by B741A0 virtual CS::PlayerIns[100]; set through 10E1690 to 1, by 11B73A0.</summary>
    [FieldOffset(0xCE0)]
    public uint Unk_CE0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrAsmModelIns+CE4); passed as xmm3 to 7287D9; used in addss with argument xmm1.</summary>
    [FieldOffset(0xCE4)]
    public float Unk_CE4;

    /// <summary>Not named yet. Seen: passed as rdx to 133F410.</summary>
    [FieldOffset(0xCE8)]
    public ulong Unk_CE8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    [FieldOffset(0xD05)]
    public byte Unk_D05;

    [FieldOffset(0xD06)]
    public byte Unk_D06;

    [FieldOffset(0xD07)]
    public byte Unk_D07;

    [FieldOffset(0xD08)]
    public byte Unk_D08;

    [FieldOffset(0xD0A)]
    public byte Unk_D0A;

    [FieldOffset(0xD0B)]
    public byte Unk_D0B;

    [FieldOffset(0xD0C)]
    public byte Unk_D0C;

    [FieldOffset(0xD0D)]
    public byte Unk_D0D;

    [FieldOffset(0xD0E)]
    public byte Unk_D0E;

    [FieldOffset(0xD0F)]
    public byte Unk_D0F;

    [FieldOffset(0xD10)]
    public byte Unk_D10;

    [FieldOffset(0xD11)]
    public byte Unk_D11;

    [FieldOffset(0xD12)]
    public byte Unk_D12;

    [FieldOffset(0xD13)]
    public byte Unk_D13;

    [FieldOffset(0xD14)]
    public byte Unk_D14;

    [FieldOffset(0xD15)]
    public byte Unk_D15;

    [FieldOffset(0xD16)]
    public byte Unk_D16;

    [FieldOffset(0xD17)]
    public byte Unk_D17;

    [FieldOffset(0xD18)]
    public byte Unk_D18;

    [FieldOffset(0xD19)]
    public byte Unk_D19;

    [FieldOffset(0xD1A)]
    public byte Unk_D1A;
}

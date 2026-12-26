using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrWetModule. Wetness of the character and its wet footprints</summary>
[GameClass("NS_SPRJ::CSChrWetModule", Vtable = 0x2A8FC28, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrWetModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of BE9B40; is an index into a table; compared with argument rdx.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with argument rdx; passed as rdx to BE77B0; sub NS_SPRJ::CSChrWetModule+18.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::CSChrWetModule+20; sub NS_SPRJ::CSChrWetModule+18; sub NS_SPRJ::CSChrWetModule+20.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to the result of BE95E0; compared with a calculation with NS_SPRJ::CSChrWetModule+20; used in imul with a calculation with NS_SPRJ::CSChrWetModule+20.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss NS_SPRJ::CSChrWetModule+34); set to 0.</summary>
    [FieldOffset(0x34)]
    public float Unk_34;

    /// <summary>Not named yet. Seen: passed as xmm0 to B271D0; copied to another object; set to 0.</summary>
    [FieldOffset(0x38)]
    public float Unk_38;

    /// <summary>Not named yet. Seen: passed as xmm1 to 23594E0; copied to another object; set to 1f.</summary>
    [FieldOffset(0x3C)]
    public float Unk_3C;

    /// <summary>Not named yet. Seen: copied to another object; set to 0; set to 1f.</summary>
    [FieldOffset(0x40)]
    public float Unk_40;

    /// <summary>Debug: pretends the character stands in water.</summary>
    [FieldOffset(0x44)]
    [Source("debug menu BE7F50; BE86F0 tests it")]
    public bool IsDebugWaterEnabled;

    /// <summary>Debug: height of that water.</summary>
    [FieldOffset(0x48)]
    [Source("debug menu BE7F50; BE86F0 uses it")]
    public float DebugWaterHeight;

    /// <summary>Debug: kind of wetness to try.</summary>
    [FieldOffset(0x4C)]
    [Source("debug menu BE7F50")]
    public int DebugWetType;

    /// <summary>Debug: seconds the tried wetness lasts.</summary>
    [FieldOffset(0x50)]
    [Source("debug menu BE7F50; BE86F0 uses it")]
    public float DebugWetTime;

    /// <summary>Footprint decal after water.</summary>
    [FieldOffset(0x54)]
    [Source("BE9570 picks it by the kind of wetness; debug menu BE7F50")]
    public int WaterDecalId;

    /// <summary>Footprint decal after poison.</summary>
    [FieldOffset(0x58)]
    [Source("BE9570; debug menu BE7F50")]
    public int PoisonDecalId;

    /// <summary>Footprint decal after a swamp.</summary>
    [FieldOffset(0x5C)]
    [Source("BE9570; debug menu BE7F50")]
    public int SwampDecalId;

    /// <summary>Footprint decal after cold air.</summary>
    [FieldOffset(0x60)]
    [Source("BE9570; debug menu BE7F50")]
    public int ColdAirDecalId;

    /// <summary>Footprint decal after oil.</summary>
    [FieldOffset(0x64)]
    [Source("BE9570; debug menu BE7F50")]
    public int OilDecalId;

    /// <summary>Footprint decal after sand.</summary>
    [FieldOffset(0x68)]
    [Source("BE9570; debug menu BE7F50")]
    public int SandDecalId;
}

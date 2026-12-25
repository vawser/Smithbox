using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrFootEffectModule. Dust, sounds and footprints of the feet</summary>
[GameClass("CS::CSChrFootEffectModule", Vtable = 0x3818B20, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct CSChrFootEffectModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the list of feet.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 88F2F0 stores the allocator in front of the pointers of the list")]
    public nint FootInfosAllocator;

    /// <summary>State of the first foot.</summary>
    [FieldOffset(0x18)]
    [Source("update 893330 and 892A80 go through the list in steps of 150")]
    public CSFootEffectInfo* FootInfosBegin;

    /// <summary>End of the list of feet.</summary>
    [FieldOffset(0x20)]
    [Source("update 893330 and 892A80 stop there")]
    public nint FootInfosEnd;

    /// <summary>End of the memory of the list of feet.</summary>
    [FieldOffset(0x28)]
    [Source("inferred: constructor 88F2F0 clears it as the last pointer of the list")]
    public nint FootInfosCapacity;

    /// <summary>Allocator of the list of turning effects.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 88F2F0 stores the allocator in front of the pointers of the list")]
    public nint TurnFootSfxAllocator;

    /// <summary>First effect of the feet for turning while boosting.</summary>
    [FieldOffset(0x38)]
    [Source("895F90 goes through entries of 28 bytes and runs TentativePlayerParam.turnFootSfx_SfxId for them with 8936B0")]
    public CSTurnFootSfx* TurnFootSfxBegin;

    /// <summary>End of the list of turning effects.</summary>
    [FieldOffset(0x40)]
    [Source("895F90 and 892A80 stop there")]
    public nint TurnFootSfxEnd;

    /// <summary>End of the memory of the list of turning effects.</summary>
    [FieldOffset(0x48)]
    [Source("inferred: constructor 88F2F0 clears it as the last pointer of the list")]
    public nint TurnFootSfxCapacity;

    /// <summary>Not named yet. Seen: set to the result of 2CC4CC0; compared with 0; address passed as rdx to 165C3D0.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: set to the result of 2B56080; passed as rcx to 2B566D0; set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 58A1C0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: set to the result of 58A1C0; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: compared with 8; dec; set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: is an index into a table; compared with CS::CSChrFootEffectModule+F8; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSChrFootEffectModule+F0; compared with CS::CSChrFootEffectModule+F0; passed as r9 to 5F89BA4.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: used in addss with a calculation with CS::CSChrFootEffectModule+110.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public float Unk_110;

    [FieldOffset(0x114)]
    public float Unk_114;

    /// <summary>Not named yet. Seen: set to 2f.</summary>
    [FieldOffset(0x118)]
    public float Unk_118;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x120)]
    public byte Unk_120;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x121)]
    public byte Unk_121;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x122)]
    public byte Unk_122;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x123)]
    public byte Unk_123;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x124)]
    public byte Unk_124;

    /// <summary>Not named yet. Seen: compared with -1; set to -1.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>How strong the turning effect is for the movement speed, from 0 to 1.</summary>
    [FieldOffset(0x13C)]
    [Source("895F90 works it out from the speed between TentativePlayerParam.turnFootSfx_MinSpeedKMH and MaxSpeedKMH")]
    public float TurnSfxSpeedRate;

    /// <summary>How strong the turning effect is for the turning speed, from 0 to 1.</summary>
    [FieldOffset(0x140)]
    [Source("895F90 works it out from the turn between TentativePlayerParam.turnFootSfx_MinTurnSpeed and MaxTurnSpeed")]
    public float TurnSfxTurnRate;

    /// <summary>How strong the turning effect is for braking; it never falls below the value from the param.</summary>
    [FieldOffset(0x144)]
    [Source("895F90 works it out from the speed lost in the last half second (83F490) and a value of the movement module (848910), between TentativePlayerParam.turnFootSfx_MinBrakeRate and 1")]
    public float TurnSfxBrakeRate;

    /// <summary>Strength of the turning effect, from 0 to 1.</summary>
    [FieldOffset(0x148)]
    [Source("895F90 multiplies TurnSfxSpeedRate, TurnSfxTurnRate and TurnSfxBrakeRate and hands the result to 8936B0, which shows no effect at 0")]
    public float TurnSfxStrength;
}

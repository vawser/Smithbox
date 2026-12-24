using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRegulationManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRegulationManagerImp", Vtable = 0x2CC44D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6A)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Task that downloads and applies a newer regulation.</summary>
    [FieldOffset(0x8)]
    [Source("F4CDB0 constructor argument from F4E300")]
    public CSRegulationStep* RegulationStep;

    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Version of the regulation in use.</summary>
    [FieldOffset(0x44)]
    [Source("F4D300 returns it to the version text 886240 and to the server code B025E0")]
    public int RegulationVersion;

    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>True when a downloaded regulation was applied.</summary>
    [FieldOffset(0x54)]
    [Source("inferred: same place as in ER; F4F430, F4F590 and F4F970 clear it, the code that sets it could not be read")]
    public bool IsDownloadApplied;

    [FieldOffset(0x69)]
    public byte Unk_69;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRegulationManagerImp</summary>
[GameClass("CS::CSRegulationManagerImp", Vtable = 0x2BDDFB0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Task that downloads and applies a newer regulation.</summary>
    [FieldOffset(0x8)]
    [Source("step class of the regulation download")]
    public CSRegulationStep* RegulationStep;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Copy of the regulation in use.</summary>
    [FieldOffset(0x30)]
    [Source("allocated and filled when a regulation is applied; its hash is made from it")]
    public nint RegulationData;

    /// <summary>Size of the copy in bytes.</summary>
    [FieldOffset(0x38)]
    [Source("size of that copy, written as 8 bytes")]
    public long RegulationDataSize;

    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Version of the regulation in use, as one number (11610000 reads 1.16.1).</summary>
    [FieldOffset(0x44)]
    [Source("read from the digits in the regulation file's version; printed as x.xx.x; a file with a lower version is refused")]
    public int RegulationVersion;

    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Version of the regulation loaded from the game's files.</summary>
    [FieldOffset(0x4C)]
    [Source("version output when the regulation file of the game is applied")]
    public int FileRegulationVersion;

    /// <summary>Version of the regulation that was downloaded.</summary>
    [FieldOffset(0x50)]
    [Source("version output when CSRegulationStep STEP_Applay applies a download")]
    public int DownloadedRegulationVersion;

    /// <summary>True when a downloaded regulation was applied.</summary>
    [FieldOffset(0x54)]
    [Source("set by STEP_Applay with data, cleared without data and by STEP_Cancel")]
    public bool IsDownloadApplied;

    /// <summary>True once a regulation was applied.</summary>
    [FieldOffset(0x5C)]
    [Source("set at the end of applying a regulation")]
    public bool IsRegulationLoaded;

    /// <summary>Hash of the regulation in use.</summary>
    [FieldOffset(0x5D)]
    [Source("hash of the regulation copy, made when it is applied; sent with the version")]
    public fixed byte RegulationHash[32];

    [FieldOffset(0x89)]
    public byte Unk_89;
}

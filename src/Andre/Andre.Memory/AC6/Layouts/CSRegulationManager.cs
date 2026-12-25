using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRegulationManagerImp</summary>
[GameClass("CS::CSRegulationManagerImp", Vtable = 0x3B35428, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Task that downloads and applies a newer regulation.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 16B2E40 argument")]
    public CSRegulationStep* RegulationStep;

    [FieldOffset(0x10)]
    [Source("constructor 16B2E40, first member of the vector at 18")]
    public nint RegulationFilesAllocator;

    /// <summary>First entry of the list of param files in the regulation, 8 bytes each.</summary>
    [FieldOffset(0x18)]
    [Source("the destructor 16B3070 goes through the entries")]
    public nint RegulationFilesBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector that starts at RegulationFilesBegin")]
    public nint RegulationFilesEnd;

    [FieldOffset(0x28)]
    [Source("vector end of storage")]
    public nint RegulationFilesCapacityEnd;

    /// <summary>Copy of the regulation in use.</summary>
    [FieldOffset(0x30)]
    [Source("16B3970 reads it with its size, the destructor 16B3070 frees it")]
    public nint RegulationData;

    /// <summary>Size of the copy in bytes.</summary>
    [FieldOffset(0x38)]
    [Source("16B3970")]
    public long RegulationDataSize;

    /// <summary>Where the regulation in use came from.</summary>
    [FieldOffset(0x40)]
    [Source("DDDF00 and 1172800")]
    public int RegulationSource;

    /// <summary>Version of the regulation in use, as one number.</summary>
    [FieldOffset(0x44)]
    [Source("DDDF00 prints it on the title screen, the matchmaking code (113D030, 1143C90) sends it")]
    public int RegulationVersion;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Version of the regulation loaded from the game's files.</summary>
    [FieldOffset(0x4C)]
    [Source("16B3740 has the version of the game's own regulation file written here")]
    public int FileRegulationVersion;

    /// <summary>Version of the regulation that was downloaded.</summary>
    [FieldOffset(0x50)]
    [Source("16B3580 has the version of a downloaded regulation written here")]
    public int DownloadedRegulationVersion;

    /// <summary>True when a downloaded regulation was applied.</summary>
    [FieldOffset(0x54)]
    [Source("16B3940 clears it")]
    public bool IsDownloadApplied;

    /// <summary>Number of the regulation file to download.</summary>
    [FieldOffset(0x58)]
    [Source("16B37D0 puts it into the name \"regulation_%03d.bin\"")]
    public int DownloadNumber;

    /// <summary>True once a regulation was applied.</summary>
    [FieldOffset(0x5C)]
    [Source("the destructor 16B3070 tests it")]
    public bool IsRegulationLoaded;

    /// <summary>Steps done so far, one bit each: bit 0 the regulation in the save asked for, bit 3 empty download, bit 4 game file applied, bit 28 download applied, bits 29 to 31 the step at which it failed.</summary>
    [FieldOffset(0x60)]
    [Source("16B3780 sets bit 0 (called for the save file with the regulation, 497EF0), 16B3740 bit 4, 16B3580 the highest four for a finished or failed download")]
    public uint StateBits;

    /// <summary>How long the download of the regulation took.</summary>
    [FieldOffset(0x84)]
    [Source("16B3580 copies it from CSRegulationStep when the download is there")]
    public float DownloadTime;

    /// <summary>Size of the download in bytes.</summary>
    [FieldOffset(0x88)]
    [Source("16B3580 stores the size of the downloaded data")]
    public int DownloadSize;
}

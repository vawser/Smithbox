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
    [Source("first member of the vector at 18")]
    public nint RegulationFilesAllocator;

    /// <summary>First entry of the list of param files in the regulation, 8 bytes each.</summary>
    [FieldOffset(0x18)]
    [Source("E0BC20 empties and refills it through E0B010 while it applies a regulation")]
    public nint RegulationFilesBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector that starts at RegulationFilesBegin")]
    public nint RegulationFilesEnd;

    [FieldOffset(0x28)]
    [Source("vector end of storage")]
    public nint RegulationFilesCapacityEnd;

    /// <summary>Copy of the regulation in use.</summary>
    [FieldOffset(0x30)]
    [Source("allocated and filled when a regulation is applied; its hash is made from it")]
    public nint RegulationData;

    /// <summary>Size of the copy in bytes.</summary>
    [FieldOffset(0x38)]
    [Source("size of that copy, written as 8 bytes")]
    public long RegulationDataSize;

    /// <summary>Where the regulation in use came from; 3 is a download.</summary>
    [FieldOffset(0x40)]
    [Source("E0BC20 stores its argument, the download gives 3 (E0B850); 82E220 shows the version on the title screen only when it isn't 0")]
    public int RegulationSource;

    /// <summary>Version of the regulation in use, as one number (11610000 reads 1.16.1).</summary>
    [FieldOffset(0x44)]
    [Source("read from the digits in the regulation file's version; printed as x.xx.x; a file with a lower version is refused")]
    public int RegulationVersion;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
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

    /// <summary>How long the download of the regulation took.</summary>
    [FieldOffset(0x80)]
    [Source("E0B850 copies it from the time counter of CSRegulationStep when a download arrives")]
    public float DownloadTime;

    /// <summary>Size of the downloaded regulation file in bytes.</summary>
    [FieldOffset(0x84)]
    [Source("E0B850 stores the size of the downloaded file")]
    public int DownloadSize;

    /// <summary>The download step waits while this is set.</summary>
    [FieldOffset(0x89)]
    [Source("inferred: STEP_WaitDownload waits while it is set; nothing seen sets it")]
    public bool IsDownloadHeld;
}

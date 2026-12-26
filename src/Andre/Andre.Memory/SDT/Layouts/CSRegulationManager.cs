using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSRegulationManagerImp. Keeps the regulation (the param files) in use. It could replace it with a newer one from a download, but the download is left out of this game.</summary>
[GameClass("NS_SPRJ::CSRegulationManagerImp", Vtable = 0x2BB6770, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Task of the regulation download, which does nothing in this game.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 114C3D0 stores its argument; 114CF80 reads its time counter")]
    public CSRegulationStep* RegulationStep;

    [FieldOffset(0x10)]
    [Source("first member of the vector at 18")]
    public nint RegulationFilesAllocator;

    /// <summary>First entry of the list of param files in the regulation, 8 bytes each.</summary>
    [FieldOffset(0x18)]
    [Source("114D440 empties and refills it through 114C1C0 while it applies a regulation")]
    public nint RegulationFilesBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector that starts at RegulationFilesBegin")]
    public nint RegulationFilesEnd;

    [FieldOffset(0x28)]
    [Source("vector end of storage")]
    public nint RegulationFilesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("first member of the vector at 38")]
    public nint StayParamFilesAllocator;

    /// <summary>First entry of the list of param files that stay loaded, 8 bytes each.</summary>
    [FieldOffset(0x38)]
    [Source("114D440 collects the files with \"stayparam\" in the path that 10B1570 returns and copies them into it")]
    public nint StayParamFilesBegin;

    [FieldOffset(0x40)]
    [Source("end of the vector that starts at StayParamFilesBegin")]
    public nint StayParamFilesEnd;

    [FieldOffset(0x48)]
    [Source("vector end of storage")]
    public nint StayParamFilesCapacityEnd;

    /// <summary>Copy of the regulation in use.</summary>
    [FieldOffset(0x50)]
    [Source("114D440 frees the old one and copies the new regulation into it")]
    public nint RegulationData;

    /// <summary>Size of the copy in bytes.</summary>
    [FieldOffset(0x58)]
    [Source("114D440 stores the size it copies to RegulationData")]
    public long RegulationDataSize;

    /// <summary>Where the regulation in use came from: 0 = none, 1 = file of the game, 2 = save file, 3 = download. Only 0 and 1 occur in this game.</summary>
    [FieldOffset(0x60)]
    [Source("114D440 stores its argument: 1 from 114CFD0, 2 from 114E900, 3 from 114CF80; four texts in debug function 114E090")]
    public int RegulationSource;

    /// <summary>Version of the regulation in use.</summary>
    [FieldOffset(0x64)]
    [Source("114D440 only goes on for a newer version and stores it here; E046D0 shows it on the title screen")]
    public uint RegulationVersion;

    /// <summary>Version of the regulation in the save file, 0 in this game.</summary>
    [FieldOffset(0x68)]
    [Source("114E900 has the version of a regulation in a save file stored here, but its caller 114D010 is never called; E07920 reads it; debug text \"loaded version\"")]
    public uint SaveRegulationVersion;

    /// <summary>Version of the regulation file on disk.</summary>
    [FieldOffset(0x6C)]
    [Source("debug menu text for the version of the local file")]
    public uint FileRegulationVersion;

    /// <summary>Version of the downloaded regulation, 0 in this game.</summary>
    [FieldOffset(0x70)]
    [Source("114CF80 has it stored for a download; debug menu text for the downloaded version")]
    public uint DownloadedRegulationVersion;

    /// <summary>True when the last download worked. Nothing is downloaded in this game.</summary>
    [FieldOffset(0x74)]
    [Source("114FB90 sets it when a file has arrived, 114FDC0 and 114FCB0 clear it; debug menu text that asks whether the download worked")]
    public bool IsDownloadSuccessful;

    /// <summary>Number in the name of the regulation file to download, always 0 in this game.</summary>
    [FieldOffset(0x78)]
    [Source("constructor sets 0; 114D0D0 builds the file name \"regulation_%03d.bin\" from it")]
    public int DownloadFileNumber;

    /// <summary>How long the download of the regulation took. Unused in this game.</summary>
    [FieldOffset(0x7C)]
    [Source("114CF80 copies it from the time counter of CSRegulationStep when a download arrives")]
    public float DownloadTime;

    /// <summary>Size of the downloaded regulation file in bytes. Unused in this game.</summary>
    [FieldOffset(0x80)]
    [Source("114CF80 stores the size of the downloaded file")]
    public int DownloadSize;

    /// <summary>Test switch of the debug menu that has no effect: nothing reads it.</summary>
    [FieldOffset(0x84)]
    [Source("debug menu 114E2A0, entry for writing the downloaded file out; nothing else touches it")]
    public bool DebugWriteDownload;

    /// <summary>Test switch: hold the download back.</summary>
    [FieldOffset(0x85)]
    [Source("debug menu 114E2A0, entry for a forced busy state; 114FE60 waits while it is set")]
    public bool DebugDelayDownload;
}

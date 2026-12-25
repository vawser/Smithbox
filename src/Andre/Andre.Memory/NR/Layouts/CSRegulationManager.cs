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

    [FieldOffset(0x10)]
    [Source("first member of the vector at 18; constructor F4CDB0, same order as in ER")]
    public nint RegulationFilesAllocator;

    /// <summary>First entry of the list of param files in the regulation, 8 bytes each.</summary>
    [FieldOffset(0x18)]
    [Source("constructor F4CDB0; same place as in ER")]
    public nint RegulationFilesBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector that starts at RegulationFilesBegin")]
    public nint RegulationFilesEnd;

    [FieldOffset(0x28)]
    [Source("vector end of storage")]
    public nint RegulationFilesCapacityEnd;

    /// <summary>Where the regulation in use came from; 3 is a download.</summary>
    [FieldOffset(0x40)]
    [Source("886240 shows the version text by it, B40C10 reads it with the player's status; same as in ER")]
    public int RegulationSource;

    /// <summary>Version of the regulation in use.</summary>
    [FieldOffset(0x44)]
    [Source("F4D300 returns it to the version text 886240 and to the server code B025E0")]
    public int RegulationVersion;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>True when a downloaded regulation was applied.</summary>
    [FieldOffset(0x54)]
    [Source("inferred: same place as in ER; F4F430, F4F590 and F4F970 clear it, the code that sets it could not be read")]
    public bool IsDownloadApplied;

    /// <summary>How long the download of the regulation took.</summary>
    [FieldOffset(0x60)]
    [Source("5AC4DB1 writes it together with DownloadSize when a download arrives, as in ER")]
    public float DownloadTime;

    /// <summary>Size of the downloaded regulation file in bytes.</summary>
    [FieldOffset(0x64)]
    [Source("5AC4DB1 stores the size of the downloaded file")]
    public int DownloadSize;

    /// <summary>The download step waits while this is set.</summary>
    [FieldOffset(0x69)]
    [Source("inferred: F4FA40 waits while it is set, as in ER; nothing seen sets it")]
    public bool IsDownloadHeld;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSRegulationStep. Meant to download the regulation file again and again. The function that starts a download (114BC60) does nothing in this game, so no file ever comes.</summary>
[GameClass("NS_SPRJ::CSRegulationStep", Vtable = 0x2BB7000, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSRegulationStep
{
    [FieldOffset(0x0)]
    public Step_CSRegulationStep Base;

    /// <summary>The object meant to download the regulation file; its functions are empty in this game</summary>
    [FieldOffset(0x28)]
    [Source("114FDC0 passes it to the start 114BC60, which only returns 1; destructor 114F4A0 frees it")]
    public nint Downloader;

    /// <summary>Time between two downloads, in seconds; 0 in this game</summary>
    [FieldOffset(0x38)]
    [Source("114FDC0 only starts a download once ElapsedTime has reached it; 114F220 sets 0")]
    public float DownloadInterval;

    /// <summary>Seconds since the last download was started</summary>
    [FieldOffset(0x3C)]
    [Source("114F970 adds the frame time; 114FDC0 clears it when a download starts; 114CF80 copies it as the download time")]
    public float ElapsedTime;

    /// <summary>What to download, with a text at 8</summary>
    [FieldOffset(0x40)]
    [Source("114FDC0 passes it to the download; destructor 114F4A0 frees it with the string inside")]
    public nint DownloadTarget;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;

    /// <summary>True to stop the download that runs</summary>
    [FieldOffset(0x49)]
    [Source("114FDC0 calls the stop function 114BC30 of the downloader, which is empty, and clears it when it is set")]
    public bool IsCancelRequested;
}

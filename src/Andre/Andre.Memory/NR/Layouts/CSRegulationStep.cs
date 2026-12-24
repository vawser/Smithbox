using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRegulationStep. Steps that load the regulation file and look for a newer one on the server</summary>
[GameClass("CS::CSRegulationStep", Vtable = 0x2CC4C28, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSRegulationStep
{
    [FieldOffset(0x0)]
    public CSStepTask_CSRegulationStep Base;

    /// <summary>The object that downloads the regulation file</summary>
    [FieldOffset(0xB8)]
    [Source("F4F970 starts a download with it, F4FA40 asks it for the end, F4F590 stops it")]
    public nint Downloader;

    /// <summary>Time between two downloads, in seconds</summary>
    [FieldOffset(0xC8)]
    [Source("F4F970 only starts a download when IdleTime has reached it")]
    public float DownloadInterval;

    /// <summary>Time since the last download was started, in seconds</summary>
    [FieldOffset(0xCC)]
    [Source("F4ED20 adds the frame time each frame; F4F970 clears it when a download starts")]
    public float IdleTime;

    /// <summary>What to download, with a text at 8</summary>
    [FieldOffset(0xD0)]
    [Source("F4F970 passes it to the download; destructor F4E860 frees it with the string inside")]
    public nint DownloadTarget;

    /// <summary>True to stop the download</summary>
    [FieldOffset(0xD9)]
    [Source("F4F970 and the step Cancel F4F590 stop the download (F4C960) and clear it; F4FA40 goes to that step while it is set")]
    public bool IsCancelRequested;
}

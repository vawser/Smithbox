using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRegulationStep. Steps that load the regulation file and look for a newer one on the server</summary>
[GameClass("CS::CSRegulationStep", Vtable = 0x3B35E10, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSRegulationStep
{
    [FieldOffset(0x0)]
    public CSStepTask_CSRegulationStep Base;

    /// <summary>The object that downloads the regulation file</summary>
    [FieldOffset(0xB8)]
    [Source("16B6AE0 starts a download with it, destructor 16B59C0 stops and frees it")]
    public nint Downloader;

    /// <summary>Time between two downloads, in seconds</summary>
    [FieldOffset(0xC8)]
    [Source("16B6AE0 only starts a download when the time at CC has reached it")]
    public float DownloadInterval;

    /// <summary>Time since the last download was started, in seconds</summary>
    [FieldOffset(0xCC)]
    [Source("16B61B0 adds the frame time each frame; 16B6AE0 clears it when a download starts")]
    public float IdleTime;

    /// <summary>What to download, with a text at 8</summary>
    [FieldOffset(0xD0)]
    [Source("16B6AE0 passes it to the download; destructor 16B59C0 frees it with the string inside")]
    public nint DownloadTarget;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0xD8)]
    public byte Unk_D8;
}

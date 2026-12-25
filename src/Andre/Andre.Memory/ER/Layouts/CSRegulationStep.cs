using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRegulationStep</summary>
[GameClass("CS::CSRegulationStep", Vtable = 0x2BDE9F0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSRegulationStep
{
    [FieldOffset(0x0)]
    public CSStepTask_CSRegulationStep Base;

    /// <summary>The object that downloads the regulation file</summary>
    [FieldOffset(0xB8)]
    [Source("E0E030 starts a download with it, destructor E0D110 stops and frees it")]
    public nint Downloader;

    /// <summary>Time between two downloads, in seconds</summary>
    [FieldOffset(0xC8)]
    [Source("E0E030 only starts a download when the time at CC has reached it")]
    public float DownloadInterval;

    /// <summary>Not named yet. Seen: copied to CS::CSRegulationManagerImp+80 DownloadTime.</summary>
    [FieldOffset(0xCC)]
    public uint Unk_CC;

    /// <summary>What to download, with a text at 8</summary>
    [FieldOffset(0xD0)]
    [Source("E0E030 passes it to the download; destructor E0D110 frees it with the string inside")]
    public nint DownloadTarget;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD8)]
    public byte Unk_D8;
}

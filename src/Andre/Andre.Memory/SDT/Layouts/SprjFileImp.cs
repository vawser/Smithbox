using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFileImp. File manager of the game: loads files and keeps them while they are used</summary>
[GameClass("NS_SPRJ::SprjFileImp", Vtable = 0x29A3878, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct SprjFileImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("728180: file look-up, load and release go through it")]
    public CSFileRepository* FileRepository;

    /// <summary>The repository made by the base class; null if the game supplied its own</summary>
    [FieldOffset(0x10)]
    [Source("25E3C30: made here only if FileRepository is still null, then copied to it")]
    public nint OwnFileRepository;

    /// <summary>Task that updates OwnFileRepository; null if the game supplied its own repository</summary>
    [FieldOffset(0x18)]
    [Source("25E3C30 makes it for OwnFileRepository and registers it with the task manager, 25E3AE0 takes it out again")]
    public nint ResourceTask;

    /// <summary>Table of the files that a patch folder replaces</summary>
    [FieldOffset(0x20)]
    [Source("25E3C30 makes it (25F7900); 25E3890 looks through dvdroot and devpatchroot with it")]
    public DevpatchFileTable* DevpatchFiles;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("25F4560 and 25F57D0, the patch steps, count failures and compare with it; negative means no limit")]
    public int DevpatchRetryLimit;

    /// <summary>For tests: meant to let the memory for every patched file fail</summary>
    [FieldOffset(0x2C)]
    [Source("debug menu text AlwaysFail Devpatch Image Allocate in 72A2C0; no code was found that reads it")]
    public bool AlwaysFailPatchImageMemory;

    /// <summary>For tests: meant to let the memory for patched files inside patched files fail</summary>
    [FieldOffset(0x2D)]
    [Source("debug menu text AlwaysFail Child Devpatch Image Allocate in 72A2C0; no code was found that reads it")]
    public bool AlwaysFailChildPatchMemory;

    /// <summary>For tests: meant to let the work memory of patches fail at random</summary>
    [FieldOffset(0x2E)]
    [Source("debug menu text RandomFail Devpatch Work Allocate in 72A2C0; no code was found that reads it")]
    public bool RandomFailPatchWorkMemory;

    /// <summary>The same as FileRepository, under the game's own class</summary>
    [FieldOffset(0x38)]
    [Source("constructor 723820 takes the repository of the seed if its class is CSFileRepository; 723F50 sets a bit in it")]
    public CSFileRepository* GameFileRepository;

    /// <summary>The worker that turns loaded files into resources</summary>
    [FieldOffset(0x40)]
    [Source("723820 has 722CA0 make it; 723BE0 has 722DA0 free it")]
    public LoadProcessWorkers* LoadProcessWorkers;

    /// <summary>Intended limits of loads at a time outside of play: other files, map collision, other map files, map textures, files loaded ahead. Only the debug menu was found to use them.</summary>
    [FieldOffset(0x4C)]
    [Source("debug menu File/LoadNum in 72A2C0 names them Normal: Default, BackRead_MapHit, BackRead_MapDefault, BackRead_MapTpf, Prefetch; set by 723820")]
    public fixed int LoadLimits[5];

    /// <summary>The same limits as LoadLimits, for during play</summary>
    [FieldOffset(0x60)]
    [Source("debug menu File/LoadNum in 72A2C0 names them InGame, in the order of LoadLimits; set by 723820")]
    public fixed int InGameLoadLimits[5];

    /// <summary>Intended limits of batches at a time outside of play, in the order of LoadLimits. Only the debug menu was found to use them.</summary>
    [FieldOffset(0x74)]
    [Source("debug menu File/BatchNum in 72A2C0 names them Normal, in the order of LoadLimits; set by 723820")]
    public fixed int BatchLimits[5];

    /// <summary>The same limits as BatchLimits, for during play</summary>
    [FieldOffset(0x88)]
    [Source("debug menu File/BatchNum in 72A2C0 names them InGame, in the order of LoadLimits; set by 723820")]
    public fixed int InGameBatchLimits[5];

    /// <summary>Debug menu of the file manager</summary>
    [FieldOffset(0xA0)]
    [Source("72A2C0 stores the menu FILE it made")]
    public nint DebugMenu;

    /// <summary>Debug menu of LoadLimits</summary>
    [FieldOffset(0xA8)]
    [Source("72A2C0 stores the menu File/LoadNum it made; 72A180 removes it")]
    public nint LoadLimitsMenu;

    /// <summary>Debug menu of BatchLimits</summary>
    [FieldOffset(0xB0)]
    [Source("72A2C0 stores the menu File/BatchNum it made; 72A180 removes it")]
    public nint BatchLimitsMenu;

    /// <summary>For tests: meant to show the loading display</summary>
    [FieldOffset(0xB9)]
    [Source("debug menu text DbgDispNowLoading in 72A2C0; no code was found that reads it")]
    public bool ShowsNowLoading;
}

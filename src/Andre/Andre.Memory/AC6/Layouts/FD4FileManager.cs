using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4FileManagerImp. Loads files and keeps them while they are used; the base of the game's CSFileImp</summary>
[GameClass("FD4::FD4FileManagerImp", Vtable = 0x4234C70, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FD4FileManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Repository of the loaded files</summary>
    [FieldOffset(0x8)]
    [Source("constructor 32203C0 stores the one of the seed, or else its own from OwnFileRepository; 321FC90 and 3220250 go through it")]
    public FD4FileRepository* FileRepository;

    /// <summary>The same repository if the file manager made it itself, else null</summary>
    [FieldOffset(0x10)]
    [Source("constructor 32203C0 makes it (210h bytes) only if FileRepository is null; destructor 3220270 frees it")]
    public FD4FileRepository* OwnFileRepository;

    /// <summary>Task that updates OwnFileRepository; null when there is none</summary>
    [FieldOffset(0x18)]
    [Source("constructor 32203C0 makes it for OwnFileRepository and adds it to the task manager; destructor 3220270 takes it out")]
    public FD4FileRepositoryUpdateTask* UpdateTask;

    /// <summary>List of the files that a downloaded patch replaces</summary>
    [FieldOffset(0x20)]
    [Source("constructor 32203C0 makes it (C8h bytes); destructor 3220270 frees it")]
    public FD4FileDevpatchRepository* DevpatchRepository;

    /// <summary>Times a downloaded file patch is tried again before it is given up; negative for no limit</summary>
    [FieldOffset(0x28)]
    [Source("constructor 32203C0 takes it from the seed; 3228530, 3229800, 3229C20 and 322A440 compare the number of failures with it")]
    public int DevpatchRetryLimit;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ushort Unk_30;
}

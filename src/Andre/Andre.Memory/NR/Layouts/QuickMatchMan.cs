using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x68. It has no vtable, so the game doesn't tell its name. Matchmaking of expeditions: the matching, its lobby and the settings chosen for the next match</summary>
[GameClass("CS::CSNetManImp+68")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA9)]
public unsafe struct QuickMatchMan
{
    /// <summary>Runs the matching and follows the expedition from start to end.</summary>
    [FieldOffset(0x0)]
    [Source("created by the constructor B66940, B66E30 and the functions around it pass the call on to it")]
    public CSQuickMatchingCtrl* MatchingCtrl;

    /// <summary>Settings of the next match.</summary>
    [FieldOffset(0x8)]
    [Source("created by the constructor B66940 as CSQuickMatchLobbyContext, B67780 and B67CC0 fill it from the settings below")]
    public nint LobbyContext;

    /// <summary>Settings of the match in progress, or null.</summary>
    [FieldOffset(0x10)]
    [Source("B67190 and B671D0 store the lobby context here once matching has started, B67240 clears it")]
    public nint ActiveContext;

    [FieldOffset(0x18)]
    [Source("first member of the job queue counted at 40")]
    public nint JobQueueAllocator;

    [FieldOffset(0x20)]
    [Source("second member of the same queue (80CAD0)")]
    public nint JobQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x28)]
    [Source("80C9D0 finds the first job through it")]
    public nint JobQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x30)]
    [Source("80C9D0 wraps the position with it")]
    public ulong JobQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x38)]
    [Source("80C9D0 reads the first job at it")]
    public ulong JobQueueStart;

    /// <summary>Jobs waiting.</summary>
    [FieldOffset(0x40)]
    [Source("update B674F0 starts the next one when it isn't 0")]
    public long QueuedJobs;

    /// <summary>Job that runs now, or null.</summary>
    [FieldOffset(0x50)]
    [Source("update B674F0 moves the next job of the queue here")]
    public nint RunningJob;

    /// <summary>Not named yet. Seen: passed as rcx to B474C0; copied to another object.</summary>
    [FieldOffset(0x58)]
    public byte Unk_58;

    /// <summary>Players in the next expedition, 1-3.</summary>
    [FieldOffset(0x5C)]
    [Source("B67780 makes a match for one player when it is 1, otherwise one for several; constructor keeps it within 1-3")]
    public int WantedMemberCount;

    /// <summary>First of three choices for the next expedition; -1 for none.</summary>
    [FieldOffset(0x60)]
    [Source("B67780 uses it as an index into the list of targets; the chosen targets are shuffled before the match uses them; the constructor sets 0")]
    public int TargetChoice1;

    /// <summary>Second of three choices; -1 for none.</summary>
    [FieldOffset(0x64)]
    [Source("B67780 uses it as an index into the list of targets, the constructor sets -1")]
    public int TargetChoice2;

    /// <summary>Third of three choices; -1 for none.</summary>
    [FieldOffset(0x68)]
    [Source("B67780 uses it as an index into the list of targets, the constructor sets -1")]
    public int TargetChoice3;

    [FieldOffset(0x6C)]
    public byte Unk_6C;

    [FieldOffset(0x6D)]
    public byte Unk_6D;

    [FieldOffset(0x70)]
    [Source("first member of the string at 78")]
    public nint PasswordAllocator;

    /// <summary>Text of the match password up to 7 characters, otherwise a pointer to it.</summary>
    [FieldOffset(0x78)]
    [Source("the constructor B66940 makes the string, its text goes to the lobby context")]
    public nint Password;

    /// <summary>Characters in the match password.</summary>
    [FieldOffset(0x88)]
    [Source("length of the string object the constructor makes at 70, passed to the lobby context")]
    public long PasswordLength;

    /// <summary>Above 7 the text is behind a pointer.</summary>
    [FieldOffset(0x90)]
    [Source("capacity of the same string object")]
    public long PasswordCapacity;

    /// <summary>Not named yet. Seen: compared with 2.</summary>
    [FieldOffset(0xA0)]
    public uint Unk_A0;

    [FieldOffset(0xA4)]
    public uint Unk_A4;

    [FieldOffset(0xA8)]
    public byte Unk_A8;
}

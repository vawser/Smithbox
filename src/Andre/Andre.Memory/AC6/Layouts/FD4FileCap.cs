using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4FileCap. Its size isn't known: the struct ends at the last field found. A file of the loader: its name, how far it is and what works on it</summary>
[GameClass("FD4::FD4FileCap")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8C)]
public unsafe struct FD4FileCap
{
    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The object that turns the file into resources; null once that is done</summary>
    [FieldOffset(0x78)]
    [Source("32269E0 has it work on the loaded data and frees it when it is done; destructor 3226530 frees it too")]
    public nint LoadProcess;

    /// <summary>First entry of the list of those that wait for this file</summary>
    [FieldOffset(0x80)]
    [Source("32269E0 and 3226800 take every entry out of this list once the file is done")]
    public nint FirstWaiting;

    /// <summary>inferred: how far the file is: 0 not started, 2 loaded and waiting for its LoadProcess, 3 worked on but still in the list of waiting files, 4 done</summary>
    [FieldOffset(0x88)]
    [Source("constructor 3226480 starts with 0; the update 321E800 takes a file from its queue at 2; 32269E0 stores 4 at the end unless it is 3, and 3226800 turns 3 into 4")]
    public byte LoadState;

    /// <summary>
    /// Bit 0: IsReleaseRequested. True if the file is to be thrown away (321E800 and 321E9F0 free the file in place of working on it when it is set)<br/>
    /// Bit 1: IsInWorkQueue. True while the file is in one of the WorkQueues (321E800 clears it when it takes the file from a queue and sets it when it puts the file back)<br/>
    /// Bit 5: IsDcx. True if the file is compressed on the disk and is looked for with the extension .dcx (321FCB0 adds .dcx to the file name when it is set)<br/>
    /// </summary>
    [FieldOffset(0x89)]
    public byte Flags_89;
    public readonly bool IsReleaseRequested => (Flags_89 >> 0 & 1) != 0;
    public readonly bool IsInWorkQueue => (Flags_89 >> 1 & 1) != 0;
    public readonly bool IsDcx => (Flags_89 >> 5 & 1) != 0;

    /// <summary>Place in the WorkQueues: queue number in the lower 3 bits, entry above them</summary>
    [FieldOffset(0x8A)]
    [Source("321E800 stores the entry of the queue times 8 and keeps the lower three bits, constructor 3226480 starts with FFF8h")]
    public ushort QueuePosition;
}

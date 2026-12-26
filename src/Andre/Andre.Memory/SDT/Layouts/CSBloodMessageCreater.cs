using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSBloodMessageCreater. Makes the ghosts that write messages for a character</summary>
[GameClass("NS_SPRJ::CSBloodMessageCreater", Vtable = 0x2B314C8, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSBloodMessageCreater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rdx to E8BD70 sets up or destroys NS_SPRJ::CSBloodMessageCreaterStepIns; set to argument rdx.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Linked list of the messages that are being written.</summary>
    [FieldOffset(0x18)]
    [Source("E8B430 adds an entry, E8B590 updates the entries each frame and removes the finished ones")]
    public nint Steps;

    /// <summary>Number of entries in Steps.</summary>
    [FieldOffset(0x20)]
    [Source("E8B430 raises it with Steps")]
    public long StepCount;

    [FieldOffset(0x28)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x50)]
    public CSBloodMessageCreaterStepIns* BloodMessageCreaterStepIns;
}

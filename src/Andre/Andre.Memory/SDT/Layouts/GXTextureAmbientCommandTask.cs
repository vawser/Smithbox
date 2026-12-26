using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXTextureAmbientCommandTask. Draws the ambient light into textures, one job after the other.</summary>
[GameClass("GXSR::GXTextureAmbientCommandTask", Vtable = 0x3241A30, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct GXTextureAmbientCommandTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1A9DB0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Place of the first job in the queue of waiting jobs.</summary>
    [FieldOffset(0x28)]
    [Source("1A8BC0 raises it when a job is taken out of the queue at +8")]
    public long WaitingStart;

    /// <summary>Number of waiting jobs.</summary>
    [FieldOffset(0x30)]
    [Source("1A8BC0 lowers it when a job is taken out; it starts nothing when it is 0")]
    public long WaitingCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1A9DB0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Place of the first job in the queue of started jobs.</summary>
    [FieldOffset(0x58)]
    [Source("1A8BC0 raises it when a job is taken out of the queue at +38")]
    public long StartedStart;

    /// <summary>Number of started jobs.</summary>
    [FieldOffset(0x60)]
    [Source("1A8BC0 goes through as many jobs and counts their frames")]
    public long StartedCount;

    [FieldOffset(0x68)]
    [Source("1A8BC0 and 1A8F40, which adds a job, take it around the change of the queues")]
    public DLPlainSpinLock QueuesLock;
}

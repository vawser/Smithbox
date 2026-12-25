using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4RemoManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4RemoManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x84)]
public unsafe struct FD4RemoManager
{
    /// <summary>Not named yet. Seen: passed as r8 to 2923280; copied to another object.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2AEB10.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with FD4RemoManager+18; points to an object: reads its +0 (UInt64); passed as rcx to 306D980.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with FD4RemoManager+10; is an index into a table; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 63D24F5.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: compared with FD4RemoManager+38; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with a calculation with FD4RemoManager+30; compared with FD4RemoManager+30; add -8.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: compared with FD4RemoManager+38; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2B0770.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: copied to FD4RemoManager+58; compared with FD4RemoManager+58; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with a calculation with FD4RemoManager+50; compared with FD4RemoManager+50; set to FD4RemoManager+50.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +28 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +40 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +48 (UInt64).</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: returned by 3291830.</summary>
    [FieldOffset(0x80)]
    public float Unk_80;
}

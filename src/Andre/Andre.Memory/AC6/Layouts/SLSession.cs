using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSession. One job of the library: a save, a load, a deletion</summary>
[GameClass("SaveLoad2::SLSession", Vtable = 0x419AD68, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct SLSession
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF51A0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: returned by 2F02DB0; passed as xmm0 to 2F06020; passed as r9 to 6125B08.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as r9 to 2EFD220; set through 2F033C0 to argument r8, by 2F07F50 sets up or destroys SaveLoad2::SLLoadSession; set through 2F033C0 to argument r8, by 2F08790 sets up or destroys SaveLoad2::SLDeleteSession.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF51A0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to a table of 2-byte steps (UInt16); points to an object: reads its +0 (UInt16); returned by 2F031A0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: copied to SaveLoad2::SLSession+88; compared with SaveLoad2::SLSession+88; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with a calculation with SaveLoad2::SLSession+80; compared with SaveLoad2::SLSession+80; set to SaveLoad2::SLSession+80.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: compared with 6; compared with 5; compared with 1.</summary>
    [FieldOffset(0x9C)]
    public uint Unk_9C;

    /// <summary>The result, shared with those who asked for the job</summary>
    [FieldOffset(0xA0)]
    [Source("constructor 2F021B0 makes it and counts a reference")]
    public SLSessionResultInfo* ResultInfo;

    /// <summary>Not named yet. Seen: returned by 2F0EE70; returned by 2F0EAD0; returned by 2F0CED0.</summary>
    [FieldOffset(0xAD)]
    public byte Unk_AD;

    /// <summary>Lock of the session</summary>
    [FieldOffset(0xB0)]
    [Source("2F02DB0, 2F02FE0, 2F03360 and 2F036D0 take it around each access")]
    public DLPlainLightMutex Lock;
}

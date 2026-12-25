using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSystemImpl. The saving and loading library</summary>
[GameClass("SaveLoad2::SLSystemImpl", Vtable = 0x419B0D8, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct SLSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Runs the save and load jobs one after another</summary>
    [FieldOffset(0x8)]
    [Source("2F049B0 makes it; 2F04630 and 2F04FD0 hand new sessions to it")]
    public SLSessionManager* SessionManager;

    /// <summary>Not named yet. Seen: set to a new object of A0h bytes; compared with 0; passed as rcx to 2F068D0.</summary>
    [FieldOffset(0x10)]
    public SLSystem_10* Unk_10;

    /// <summary>True while the library is open</summary>
    [FieldOffset(0x18)]
    [Source("2F049B0 does nothing when it is set; 2F04860 closes the library only then")]
    public bool IsInitialized;

    /// <summary>Not named yet. Seen: compared with the result of 2F058C0; set to 0; set to 1.</summary>
    [FieldOffset(0x19)]
    public byte Unk_19;

    /// <summary>Lock of the library</summary>
    [FieldOffset(0x20)]
    [Source("2F04630, 2F042B0 and 2F04450 take it")]
    public DLPlainLightMutex Lock;

    /// <summary>True once the user whose files are used is known</summary>
    [FieldOffset(0x50)]
    [Source("2F041E0 sets it with the user and does nothing when it is already set; 2F04630 refuses to save without it")]
    public bool HasUser;

    /// <summary>The user whose files are used</summary>
    [FieldOffset(0x54)]
    [Source("2F041E0 stores the user it is given; 2F04630 looks the user up with it")]
    public int UserHandle;

    /// <summary>The format that saves are written in</summary>
    [FieldOffset(0x60)]
    [Source("2F04860 destroys it when the library is closed")]
    public SLContentFormat* ContentFormat;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EF51A0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: passed as rcx to 2F058C0; address passed as rcx to 2F058C0; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4RemoHkxRepositoryImp. Holds the loaded Havok files of cutscenes</summary>
[GameClass("FD4::FD4RemoHkxRepositoryImp", Vtable = 0x4238F58, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4RemoHkxRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("324D170 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; passed as r8 to 2923280.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}

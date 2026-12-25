using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4MqbRepositoryImp. Holds the loaded cutscenes (MQB)</summary>
[GameClass("FD4::FD4MqbRepositoryImp", Vtable = 0x4238D10, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4MqbRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The cutscenes by name</summary>
    [FieldOffset(0x78)]
    [Source("324CB90 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: set to the result of virtual 28 of FD4::FD4MqbRepositorySeed; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiNvmRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiNvmRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSHkAiNvmRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::CSHkAiNvmRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}

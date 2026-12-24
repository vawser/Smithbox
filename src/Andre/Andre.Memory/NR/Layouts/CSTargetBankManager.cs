using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetBankManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetBankManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSTargetBankManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x8C)] public int Unk_8C;
}

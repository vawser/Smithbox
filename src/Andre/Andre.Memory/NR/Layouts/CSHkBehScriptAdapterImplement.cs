using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehScriptAdapterImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehScriptAdapterImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkBehScriptAdapterImplement
{
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
}

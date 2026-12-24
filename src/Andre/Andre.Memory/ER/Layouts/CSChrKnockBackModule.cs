using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrKnockBackModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrKnockBackModule", Vtable = 0x2A3CD68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSChrKnockBackModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] [Source("state machine 1121 ノックバック距離取得")] public float KnockBackDistance;
    [FieldOffset(0x50)] public ulong Unk_50;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerPadManipulator</summary>
[GameClass("CS::PlayerPadManipulator", Vtable = 0x2C0A9C0, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct PlayerPadManipulator
{
    [FieldOffset(0x0)] public PadManipulator Base;
    [FieldOffset(0x1E0)] public nint Unk_1E0;
    [FieldOffset(0x1E8)] public ulong Unk_1E8;

    /// <summary>Points to a CS::NetPackingVector&lt;CS::BehaviorStateSyncInfo,unsigned char&gt;</summary>
    [FieldOffset(0x1F0)] public nint NetPackingVector_BehaviorStateSyncInfo_unsigned_char;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x200)] public float Unk_200;
}

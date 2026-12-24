using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrThrowModule</summary>
[GameClass("CS::CSChrThrowModule", Vtable = 0x2C14908, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrThrowModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public CSThrowNode* ThrowNode;

    /// <summary>
    /// Bit 0: ThrowEscaped (state machine 275 投げ抜けされたか？)<br/>
    /// Bit 1: DiedInThrow (state machine 276 自分が投げ死亡したか？)<br/>
    /// </summary>
    [FieldOffset(0x1C)] public uint Flags_1C;
    public readonly bool ThrowEscaped => (Flags_1C >> 0 & 1) != 0;
    public readonly bool DiedInThrow => (Flags_1C >> 1 & 1) != 0;
}

using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ComManipulator</summary>
[GameClass("CS::ComManipulator", Vtable = 0x2A2ED80, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct ComManipulator
{
    [FieldOffset(0x0)] public ChrManipulator Base;
    [FieldOffset(0xC0)] public ulong Unk_C0;

    /// <summary>vtable of an embedded CS::CSAiThinkOwner, whose own fields aren't traced</summary>
    [FieldOffset(0xC8)] public nint AiThinkOwner;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)] public nint TargetAccessorBase;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x15C)] public uint Unk_15C;
    [FieldOffset(0x160)] public uint Unk_160;
}

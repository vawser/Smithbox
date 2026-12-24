using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldObjActManImpl</summary>
[GameClass("CS::CSWorldObjActManImpl", Vtable = 0x2A71738, Size = 0x9F60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9F60)]
public unsafe struct CSWorldObjActMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x9DA0)] public ulong Unk_9DA0;
    [FieldOffset(0x9EB0)] public int Unk_9EB0;
    [FieldOffset(0x9F18)] public ulong Unk_9F18;
    [FieldOffset(0x9F20)] public uint Unk_9F20;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x9F28)] public nint FD4TimeTemplate_float;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x9F38)] public nint FD4TimeTemplate_float_9F38;
    [FieldOffset(0x9F48)] public ushort Unk_9F48;
}

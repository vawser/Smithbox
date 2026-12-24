using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAiManagerImp</summary>
[GameClass("CS::CSWorldAiManagerImp", Vtable = 0x2A287E8, Size = 0x7BB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7BB0)]
public unsafe struct CSWorldAiManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x6820)] public ulong Unk_6820;
    [FieldOffset(0x6930)] public int Unk_6930;
    [FieldOffset(0x6934)] public uint Unk_6934;
    [FieldOffset(0x6938)] public CSAiLua* AiLua;
    [FieldOffset(0x6940)] public CSWorldAiManager_6940* Unk_6940;
    [FieldOffset(0x6960)] public ulong Unk_6960;
    [FieldOffset(0x6968)] public byte Unk_6968;
    [FieldOffset(0x6969)] public byte Unk_6969;
    [FieldOffset(0x696A)] public byte Unk_696A;
    [FieldOffset(0x6970)] public ulong Unk_6970;
    [FieldOffset(0x6988)] public ulong Unk_6988;
    [FieldOffset(0x6990)] public ulong Unk_6990;
    [FieldOffset(0x6998)] public ulong Unk_6998;
    [FieldOffset(0x69A0)] public ulong Unk_69A0;
    [FieldOffset(0x69A8)] public ulong Unk_69A8;
    [FieldOffset(0x69B0)] public ulong Unk_69B0;
    [FieldOffset(0x69C0)] public ulong Unk_69C0;
    [FieldOffset(0x69C8)] public ulong Unk_69C8;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x75F0)] public nint DLPlainLightMutex;
    [FieldOffset(0x7620)] public CSWorldAiManager_7620* Unk_7620;
    [FieldOffset(0x7628)] public CSWorldAiManager_7628* Unk_7628;
    [FieldOffset(0x79F8)] public ulong Unk_79F8;
    [FieldOffset(0x7A00)] public ulong Unk_7A00;
    [FieldOffset(0x7A18)] public ulong Unk_7A18;
    [FieldOffset(0x7A20)] public ulong Unk_7A20;
    [FieldOffset(0x7A38)] public CSWorldAiManager_7A38* Unk_7A38;
    [FieldOffset(0x7A40)] public CSWorldAiManager_7A40* Unk_7A40;
    [FieldOffset(0x7A48)] public CSWorldAiManager_7A48* Unk_7A48;
    [FieldOffset(0x7A50)] public nint Unk_7A50;
    [FieldOffset(0x7A58)] public CSWorldAiManager_7A58* Unk_7A58;
    [FieldOffset(0x7A60)] public CSWorldAiManager_7A60* Unk_7A60;
    [FieldOffset(0x7A68)] public ulong Unk_7A68;
    [FieldOffset(0x7A70)] public ulong Unk_7A70;
    [FieldOffset(0x7A80)] public ulong Unk_7A80;
    [FieldOffset(0x7A88)] public ulong Unk_7A88;
    [FieldOffset(0x7A98)] public ulong Unk_7A98;
    [FieldOffset(0x7AA0)] public ulong Unk_7AA0;
    [FieldOffset(0x7AA8)] public ulong Unk_7AA8;
    [FieldOffset(0x7AB8)] public ulong Unk_7AB8;
    [FieldOffset(0x7AC0)] public ulong Unk_7AC0;
    [FieldOffset(0x7AC8)] public ulong Unk_7AC8;
    [FieldOffset(0x7AD8)] public ulong Unk_7AD8;
    [FieldOffset(0x7AF0)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x7B18)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_7B18;
    [FieldOffset(0x7B40)] public byte Unk_7B40;
    [FieldOffset(0x7B42)] public byte Unk_7B42;
    [FieldOffset(0x7B64)] public byte Unk_7B64;
    [FieldOffset(0x7B86)] public byte Unk_7B86;
    [FieldOffset(0x7B90)] public ulong Unk_7B90;
    [FieldOffset(0x7B98)] public ulong Unk_7B98;
}

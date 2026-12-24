using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrCtrl points to at 0xD0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrCtrl+D0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDD)]
public unsafe struct ChrCtrl_D0
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x2C)]
    public float Unk_2C;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x60)]
    [Source("state machine 324 ObjAct残り補間時間取得")]
    public float ObjActInterpolationTime;

    [FieldOffset(0x68)]
    [Source("state machine 322 ObjActによる移動補間中か")]
    public byte IsObjActInterpolating;

    [FieldOffset(0xDC)]
    public byte Unk_DC;
}

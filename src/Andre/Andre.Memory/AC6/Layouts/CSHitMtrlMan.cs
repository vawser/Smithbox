using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHitMtrlManImp. Replaces ground materials while it rains</summary>
[GameClass("CS::CSHitMtrlManImp", Vtable = 0x386BB00, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSHitMtrlMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Weather the table was made for; materials are only replaced in weather 1</summary>
    [FieldOffset(0x8)]
    [Source("A3ED10 compares it with the weather now, stores the new one and has the table made again by A3F080")]
    public short WeatherId;

    /// <summary>Replacement for each material id 0 to 99; the hundreds of a larger id are kept</summary>
    [FieldOffset(0x10)]
    [Source("100 numbers of 4 bytes, filled from replaceMateiralId_Rain where the weather makes the ground wet; A3EB80 reads it by the material id modulo 100 and adds the hundreds back")]
    public nint RainMaterialIds;

    /// <summary>Not named yet. Seen: copied to CS::CSHitMtrlManImp+1C; copied to CS::CSHitMtrlManImp+7C; compared with 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Converter through which physics asks for the replaced material</summary>
    [FieldOffset(0x20)]
    [Source("destructor A3EA50 clears the global of its class and frees it")]
    public HitMtrlConv* MaterialConverter;
}

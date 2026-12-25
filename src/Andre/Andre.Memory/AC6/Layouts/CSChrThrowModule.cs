using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrThrowModule. Throws and other attacks that two characters play together</summary>
[GameClass("CS::CSChrThrowModule", Vtable = 0x3826BD8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrThrowModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Throw state of the character.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8F48C0 creates it")]
    public CSThrowNode* ThrowNode;

    /// <summary>
    /// Bit 0: IsEscapeRequested. The animation says that the thrower lets go this frame (time act event 0 type 70 sets it in 777710)<br/>
    /// Bit 1: IsThrowDeathRequested. The animation says that the thrown character dies this frame (time act event 0 type 69 sets it in 777710)<br/>
    /// </summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsEscapeRequested => (Flags_18 >> 0 & 1) != 0;
    public readonly bool IsThrowDeathRequested => (Flags_18 >> 1 & 1) != 0;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Not named yet. Seen: set to 100FFh.</summary>
    [FieldOffset(0x20)]
    public uint Unk_20;
}

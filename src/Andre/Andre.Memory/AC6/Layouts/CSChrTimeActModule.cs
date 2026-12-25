using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrTimeActModule. Animations whose time act events are being played</summary>
[GameClass("CS::CSChrTimeActModule", Vtable = 0x37EDC20, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSChrTimeActModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time act file of the character.</summary>
    [FieldOffset(0x10)]
    [Source("789D60 and 789A90 look an animation up in it by its ID")]
    public nint TimeActResource;

    /// <summary>Plays the events of one animation.</summary>
    [FieldOffset(0x18)]
    [Source("789D60 and 789E80 give it the animation and let it play the events")]
    public CSChrTaeAnimEvent* AnimEvent;

    /// <summary>Ring of 10 animations of 20 bytes each: animation ID (int), two times and a rate (floats) and a number of the action request module (int).</summary>
    [FieldOffset(0x24)]
    [Source("789D60 writes an entry of 20 bytes, 789E80 plays it, 78A080 empties all ten")]
    public fixed byte AnimQueue[200];

    /// <summary>Next free entry of AnimQueue.</summary>
    [FieldOffset(0xEC)]
    [Source("789D60 writes the entry there and moves on, back to 0 after 9")]
    public int AnimWriteIndex;

    /// <summary>Next entry of AnimQueue to play.</summary>
    [FieldOffset(0xF0)]
    [Source("789E80 plays entries from here until it reaches AnimWriteIndex")]
    public int AnimReadIndex;

    /// <summary>Length of LengthAnimId in seconds; -1 when the time act file has no such animation.</summary>
    [FieldOffset(0xF4)]
    [Source("789A90 stores the length it finds in TimeActResource, or -1")]
    public float AnimLength;

    /// <summary>Animation AnimLength belongs to.</summary>
    [FieldOffset(0xF8)]
    [Source("789A90 stores the animation AnimLength was looked up for")]
    public int LengthAnimId;
}

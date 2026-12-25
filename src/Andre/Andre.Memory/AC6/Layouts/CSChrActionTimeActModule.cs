using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrActionTimeActModule. Runs the events of the animations of actions</summary>
[GameClass("CS::CSChrActionTimeActModule", Vtable = 0x37EC078, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSChrActionTimeActModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Animations and events of the character or the part.</summary>
    [FieldOffset(0x10)]
    [Source("772580 stores it; 772400 looks an animation up in it with 3219E80 and does nothing without it")]
    public nint TimeActData;

    /// <summary>Runs the events of an animation.</summary>
    [FieldOffset(0x18)]
    [Source("772400 hands it the animation and the time span with 3BB370, which runs the events in it")]
    public nint EventRunner;

    /// <summary>Allocator of the map of animation times.</summary>
    [FieldOffset(0x20)]
    [Source("constructors 771AC0 and 771B90 store the allocator in front of the head node of the map")]
    public nint AnimTimesAllocator;

    /// <summary>Head node of the map of animation times, whose key is the animation's number.</summary>
    [FieldOffset(0x28)]
    [Source("constructors make it with 772730; 7725D0 looks an animation up from it")]
    public nint AnimTimesHead;

    /// <summary>Number of animations in the map.</summary>
    [FieldOffset(0x30)]
    [Source("size of the map behind its head node; the constructors set it to 0")]
    public ulong AnimTimeCount;

    /// <summary>Number of the part this module belongs to; -1 is the character itself.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 771B90 for a part stores its argument, which 10FAEF0 also uses as the number of the part; constructor 771AC0 for a character stores -1")]
    public int PartsSlotIndex;

    /// <summary>First of the last ten time spans that were run.</summary>
    [FieldOffset(0x3C)]
    [Source("772400 writes one of ten entries of 10 bytes in turn")]
    public CSActionTimeSpan FirstHistoryEntry;

    /// <summary>Number of the history entry that is written next.</summary>
    [FieldOffset(0xDC)]
    [Source("772400 writes the history entry with this number, then counts up to 9 and starts over")]
    public int NextHistoryIndex;
}

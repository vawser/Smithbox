using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPinManImp. Its size isn't known: the struct ends at the last field found. The pins the players place on the world and the map for each other.</summary>
[GameClass("CS::CSPinManImp", Vtable = 0x2C79EC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x59)]
public unsafe struct CSPinMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list at PinList")]
    public nint PinListAllocator;

    /// <summary>Head of a list with a pointer to every pin.</summary>
    [FieldOffset(0x10)]
    [Source("B9E510 adds a pin, B9FEB0 removes the pins of a player who left, BA1370 those whose time is over")]
    public nint PinList;

    [FieldOffset(0x18)]
    [Source("element count of the list at PinList")]
    public ulong PinCount;

    /// <summary>The button to respond to a pin was held at the previous update.</summary>
    [FieldOffset(0x20)]
    [Source("BA03F0 copies IsRespondHeld here and clears that")]
    public bool WasRespondHeld;

    /// <summary>The button to respond to a pin is held.</summary>
    [FieldOffset(0x21)]
    [Source("3B9A10 sets it from the input; BA03F0 counts up the hold time of the focused pin with it")]
    public bool IsRespondHeld;

    /// <summary>Pin the player can respond to now, 0 for none.</summary>
    [FieldOffset(0x28)]
    [Source("BA03F0 stores the pin nearest to the middle of the screen that can still be answered")]
    public Pin* FocusedPin;

    /// <summary>Serial number of the next pin of this player.</summary>
    [FieldOffset(0x30)]
    [Source("B9E510 puts it into the ID of a new pin and counts it up")]
    public byte NextPinSerial;

    /// <summary>Counts all pins; gives each one its place in the order.</summary>
    [FieldOffset(0x34)]
    [Source("B9E510 and BA0D90 count it up and hand it to every new pin")]
    public int NextCreateOrder;

    /// <summary>The pins changed at the last update, so the markers have to be built again.</summary>
    [FieldOffset(0x38)]
    [Source("B9FF80 copies PinsChangedNext here at every update; the map and compass code reads it")]
    public bool PinsChanged;

    /// <summary>The pins changed since the last update.</summary>
    [FieldOffset(0x39)]
    [Source("set wherever a pin is added, removed or answered; B9FF80 moves it to PinsChanged")]
    public bool PinsChangedNext;

    /// <summary>Item of the item pin that was just taken away, 0 for none.</summary>
    [FieldOffset(0x3C)]
    [Source("B9F950 stores the item of an item pin of this player that was removed; B9FF80 clears it when the timer is over")]
    public int RemovedPinItemId;

    /// <summary>Seconds RemovedPinItemId stays set.</summary>
    [FieldOffset(0x40)]
    [Source("B9F950 sets 1, B9FF80 counts it down")]
    public float RemovedPinTimer;

    /// <summary>Debug menu of the pins.</summary>
    [FieldOffset(0x48)]
    [Source("B9F880 stores the address of a fixed object; B9E510 hands it to B9D6F0, which adds a line with the label of a new pin")]
    public nint DebugMenu;

    /// <summary>Not named yet. Seen: copied to CS::CSPinManImp+54; set to -1.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x58)]
    public byte Unk_58;
}

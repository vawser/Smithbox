using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSPinManImp points to at 0x28. It has no vtable, so the game doesn't tell its name. One pin.</summary>
[GameClass("CS::CSPinManImp+28", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct Pin
{
    /// <summary>Row of PinTypeParam: 0 a place, 1 an item, 2 used by B9EA10.</summary>
    [FieldOffset(0x0)]
    [Source("E7F870 looks up PinTypeParam with it; 1 is an item")]
    public byte PinType;

    /// <summary>Serial number among the pins of one player.</summary>
    [FieldOffset(0x1)]
    [Source("taken from NextPinSerial of the player who made it")]
    public byte Serial;

    /// <summary>Session number of the player who made the pin; above 10000 for pins from EMEVD.</summary>
    [FieldOffset(0x2)]
    [Source("B83220 gives the number of the main player to compare it with")]
    public short OwnerNetworkId;

    /// <summary>Packed map ID the position is relative to.</summary>
    [FieldOffset(0x4)]
    [Source("B9D910 copies it with the position")]
    public int MapId;

    /// <summary>Position of the pin, relative to MapId.</summary>
    [FieldOffset(0x8)]
    [Source("B9D910 copies it and adds PinTypeParam.heightOffset")]
    public Vector3 Position;

    /// <summary>Seconds until the pin goes away.</summary>
    [FieldOffset(0x14)]
    [Source("B9DE80 counts it down while LifeTime is above 0; BA1370 removes the pin below 0")]
    public float RemainingTime;

    /// <summary>Full life of the pin in seconds, negative for no limit.</summary>
    [FieldOffset(0x18)]
    [Source("B9DE80 and BA1370 use the timer only when it is not negative")]
    public float LifeTime;

    /// <summary>Item that an item pin points to.</summary>
    [FieldOffset(0x1C)]
    [Source("BA0990 shows its name in the message for an item pin")]
    public int ItemId;

    /// <summary>Players who answered the pin, -1 for a free place.</summary>
    [FieldOffset(0x20)]
    [Source("B9DE00 looks for a player here and removes them")]
    public fixed int Responders[2];

    /// <summary>Places in Responders.</summary>
    [FieldOffset(0x30)]
    [Source("constructor sets 2; B9DE00 goes through that many places")]
    public ulong MaxResponders;

    /// <summary>Place in the order in which the pins were made.</summary>
    [FieldOffset(0x38)]
    [Source("B9D910 stores the running number of the manager")]
    public int CreateOrder;

    /// <summary>Seconds in which other players can still answer the pin.</summary>
    [FieldOffset(0x3C)]
    [Source("B9DD80 sets it from PinTypeParam.unknown_4, B9DE80 counts it down; BA03F0 skips the pin at 0")]
    public float ResponseTimer;

    /// <summary>The pin is the one the player would answer.</summary>
    [FieldOffset(0x40)]
    [Source("BA03F0 sets it for the pin it puts into FocusedPin and clears it for the old one")]
    public bool IsFocused;

    /// <summary>Seconds the respond button has been held on this pin.</summary>
    [FieldOffset(0x44)]
    [Source("BA03F0 adds the frame time while the button is held and answers at GameSystemCommonParam+39C")]
    public float ResponseHoldTime;

    /// <summary>The pin is near enough to the middle of the screen to be answered.</summary>
    [FieldOffset(0x48)]
    [Source("BA03F0 compares the distance on the screen with GameSystemCommonParam+398")]
    public bool IsInFocusRange;

    /// <summary>ScreenPosition is valid.</summary>
    [FieldOffset(0x49)]
    [Source("inferred: BA03F0 uses ScreenPosition only with it")]
    public bool IsOnScreen;

    /// <summary>Place of the pin on the screen.</summary>
    [FieldOffset(0x4C)]
    [Source("BA03F0 takes the distance to the middle of the screen from it")]
    public Vector2 ScreenPosition;
}

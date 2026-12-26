using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x743C. It has no vtable, so the game doesn't tell its name. Requests that map events send to the AI.</summary>
[GameClass("NS_SPRJ::SprjAiThink+743C", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AiEventRequests
{
    /// <summary>The number each of the 4 slots holds; -1 at first.</summary>
    [FieldOffset(0x0)]
    [Source("AI Lua GetEventRequest")]
    public fixed float Values[4];

    /// <summary>Slots that were set and not yet passed on to the scripts, one bit each.</summary>
    [FieldOffset(0x10)]
    [Source("5B4730 sets the bit of the slot")]
    public int NewRequests;

    /// <summary>Slots the scripts can react to in this frame, one bit each.</summary>
    [FieldOffset(0x14)]
    [Source("5B4F10 moves NewRequests here each frame")]
    public int ReceivedRequests;
}

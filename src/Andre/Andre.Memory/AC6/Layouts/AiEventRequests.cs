using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x1E2C. It has no vtable, so the game doesn't tell its name. Requests that map events send to the AI.</summary>
[GameClass("CS::CSAiThink+1E2C", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AiEventRequests
{
    /// <summary>The number each of the 4 slots holds.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 55DEA0 sets -1; AI Lua GetEventRequest answers one of the 4")]
    public fixed float Values[4];

    /// <summary>Slots that were set since the last frame, one bit each.</summary>
    [FieldOffset(0x10)]
    [Source("5615B0 moves it to ReceivedRequests each frame")]
    public int NewRequests;

    /// <summary>Slots the scripts can react to in this frame, one bit each.</summary>
    [FieldOffset(0x14)]
    [Source("5615B0; AI Lua IsEventRequestReceived tests it")]
    public int ReceivedRequests;
}

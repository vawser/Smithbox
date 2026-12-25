using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiPhysicsProxyListener</summary>
[GameClass("CS::CSHkAiPhysicsProxyListener", Vtable = 0x3AB1478, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSHkAiPhysicsProxyListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsWorldListener Base;

    /// <summary>
    /// Game object that is told about the changes<br/>
    /// Points to a CS::CSHkAiPhysicsListenerBase<br/>
    /// </summary>
    [FieldOffset(0x80)]
    [Source("1416AD0 attaches it when none is set; 13F1BA0 hands it the listener of the navmesh manager")]
    public nint Listener;

    /// <summary>AI world the listener belongs to</summary>
    [FieldOffset(0x88)]
    [Source("1417080 passes it to 13F1F00, a function of the AI world")]
    public CSHkAiWorld* AiWorld;
}

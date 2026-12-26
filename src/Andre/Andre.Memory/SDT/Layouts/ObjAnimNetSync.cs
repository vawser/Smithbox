using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x238. It has no vtable, so the game doesn't tell its name. Keeps the animation of an object alike between players</summary>
[GameClass("NS_SPRJ::ObjIns+238")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ObjAnimNetSync
{
    /// <summary>This game sends the animation; false when it follows another player's game.</summary>
    [FieldOffset(0x0)]
    [Source("867510 prints sender or receiver by it; 878D50 only passes a new animation on while it is set")]
    public bool IsSender;

    /// <summary>Animation that is kept alike.</summary>
    [FieldOffset(0x4)]
    [Source("867390 stores it for every new animation; 867510 prints it as ID")]
    public int AnimationId;

    /// <summary>Time in the animation at which it was started here, in seconds.</summary>
    [FieldOffset(0x8)]
    [Source("867390 stores it with the animation; 867140 adds PassedTime to it for the present place in the animation")]
    public float StartTime;

    /// <summary>Seconds since the animation was started here.</summary>
    [FieldOffset(0xC)]
    [Source("867390 sets 0, 867470 adds the frame time; 867510 prints it as Ptime")]
    public float PassedTime;

    /// <summary>Frame time used for the object, in seconds.</summary>
    [FieldOffset(0x1C)]
    [Source("867140 stores the frame time and makes it up to half longer or a quarter shorter to follow the sender; 879A30 then updates the object with it; 867510 prints it as dT")]
    public float FrameTime;

    /// <summary>The object it belongs to.</summary>
    [FieldOffset(0x28)]
    [Source("867390 stores its argument")]
    public ObjIns* Object;
}

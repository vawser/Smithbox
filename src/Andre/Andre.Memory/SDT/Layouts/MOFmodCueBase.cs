using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLMO::MOFmodCueBase</summary>
[GameClass("DLMO::MOFmodCueBase", Vtable = 0x2E4B838, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct MOFmodCueBase
{
    [FieldOffset(0x0)]
    public IMOCue Base;

    /// <summary>Settings of the sound's event, read once when the sound bank is loaded.</summary>
    [FieldOffset(0x158)]
    [Source("1CA9D00 stores it; the bank loader 1C9C370 fills such entries of 28h bytes from the FMOD properties \"PlayDistance\", \"StopDistance\", \"returnType\" and \"NoHDR\" and the parameter names")]
    public nint EventSettings;

    /// <summary>Counter shared by all sounds of the same event. A sound counts from the time it is set up, not only while it plays.</summary>
    [FieldOffset(0x160)]
    [Source("points to an int; 1CA9D00 and 1CA00C0 raise it, 1CA07B0 and 1CA9770 lower it; 1C9F780 lets the group free the event when no other sound counts")]
    public nint EventUseCount;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +4 (UInt32); points to an object: reads its +24 (UInt8).</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    [Source("1CA9180 sets up the list MixersBegin here")]
    public nint MixersAllocator;

    /// <summary>Mixers the sound takes part in, as pointers.</summary>
    [FieldOffset(0x178)]
    [Source("1C9F990 adds a mixer for every event property \"mixerID_%d\"; 1CA9770 lets go of each with 1CABD20")]
    public nint MixersBegin;

    [FieldOffset(0x180)]
    [Source("1C9F990 adds at the end; 1CA9770 sets it back to the start")]
    public nint MixersEnd;

    [FieldOffset(0x188)]
    [Source("third pointer of the list MixersBegin; destructor 1CA9320 clears it")]
    public nint MixersCapacityEnd;

    [FieldOffset(0x190)]
    [Source("1CA9180 sets up the list ParametersBegin here")]
    public nint ParametersAllocator;

    /// <summary>Parameters of the event with their values.</summary>
    [FieldOffset(0x198)]
    [Source("1C9F990 and 1C9FE70 fill it from the names in EventSettings; 1CA0950 writes each value to the FMOD event")]
    public nint ParametersBegin;

    [FieldOffset(0x1A0)]
    [Source("end of the same list; 1CA9770 sets it back to the start")]
    public nint ParametersEnd;

    [FieldOffset(0x1A8)]
    [Source("third pointer of the list ParametersBegin; destructor 1CA9320 clears it")]
    public nint ParametersCapacityEnd;

    /// <summary>Bits for what is asked of the sound: 1 not started yet, 2 start it, 10h set it aside right after the start.</summary>
    [FieldOffset(0x1B0)]
    [Source("1CA9180 sets bit 1; 1CA1010 sets bit 2 to have it played; 1CA0760 sets bit 10h when it is not started yet; 1CA19C0 starts the sound and clears them")]
    public uint PlayRequestFlags;

    /// <summary>Bits for the state of the sound: 4 loaded, 8 started, 20h stopped, 40h paused, 80h without an FMOD event, 100h to be started again, 400h waits for the jump to StartPosition.</summary>
    [FieldOffset(0x1B4)]
    [Source("1C9F580 sets bit 4h when FMOD does not report the event as loading; 1CA19C0 sets 8; 1CA0670 sets 20h; 1C9F890 sets 40h; 1CA07B0 sets 80h; 1CA0060 sets 100h; 1C9FE00 sets 400h")]
    public uint PlaybackFlags;

    /// <summary>FMOD's own number of the event.</summary>
    [FieldOffset(0x1B8)]
    [Source("1C9F990 stores it; 1C9C1A0 hands the same number to EventSystem::getEventBySystemID; 1CA03D0 compares it; starts at FFFFh")]
    public ushort EventSystemId;

    /// <summary>Seconds waited so far before the start.</summary>
    [FieldOffset(0x1BC)]
    [Source("1CA19C0 adds the frame time until it reaches StartDelay")]
    public float StartDelayElapsed;

    /// <summary>Length of the event in milliseconds.</summary>
    [FieldOffset(0x1C0)]
    [Source("1CA19C0 copies it from Event::getInfo, but only while the pointer at 168 is set; starts at -1")]
    public int LengthMs;

    /// <summary>Place in the event that is playing, in milliseconds.</summary>
    [FieldOffset(0x1C4)]
    [Source("1CA19C0 copies it from Event::getInfo, but only while the pointer at 168 is set; 1CA0A90 divides it by LengthMs")]
    public int PositionMs;

    /// <summary>Seconds to wait before the start.</summary>
    [FieldOffset(0x1C8)]
    [Source("1CA1010 divides the distance to the listener by the speed of sound of the sound manager (1C797F0); 1CA9C70 stores a given delay less 0.15 instead")]
    public float StartDelay;

    /// <summary>The sound may start late because it is far away.</summary>
    [FieldOffset(0x1CC)]
    [Source("1C79250 of the sound manager gives the start value from \"IsSoundDelay\"; 1CA9C60 sets it")]
    public bool UsesSoundDelay;

    /// <summary>StartDelay is worked out from the distance to the listener.</summary>
    [FieldOffset(0x1CD)]
    [Source("starts like UsesSoundDelay; 1CA9C70 clears it when it is given a delay; 1CA1010 works StartDelay out only when it is set")]
    public bool DelayFromDistance;

    /// <summary>FMOD has reported the end of the event.</summary>
    [FieldOffset(0x1CF)]
    [Source("1CA9C90 sets it from the FMOD event callback 1CA5770, type 4; 1CA19C0 then ends the sound")]
    public bool IsFinished;

    /// <summary>FMOD has reported the start of the event.</summary>
    [FieldOffset(0x1D0)]
    [Source("1CA9CB0 sets it from the FMOD event callback 1CA5770, type 9; a stopped sound without it ends at once")]
    public bool HasStarted;

    /// <summary>The sound is set aside: its FMOD event is given back until the sound goes on.</summary>
    [FieldOffset(0x1D1)]
    [Source("1CA0760 gives the FMOD event back and sets it; 1CA0060 makes the event again and clears it")]
    public bool IsSuspended;

    /// <summary>Function called when the event reaches a sync point.</summary>
    [FieldOffset(0x1D8)]
    [Source("1CA9F40 stores it; 1CA9450 calls it with the text of a sync point from the FMOD event callback 1CA5770, type 0")]
    public nint SyncPointCallback;

    /// <summary>Value handed to SyncPointCallback.</summary>
    [FieldOffset(0x1E0)]
    [Source("1CA9F40 stores it with SyncPointCallback; 1CA9450 passes it on")]
    public nint SyncPointData;

    /// <summary>FMOD channel group of the event.</summary>
    [FieldOffset(0x1E8)]
    [Source("1CA00C0 and 1C9FE00 get it with Event::getChannelGroup")]
    public nint ChannelGroup;

    /// <summary>FMOD connection of the event's output into DummyGroup.</summary>
    [FieldOffset(0x1F0)]
    [Source("1C9EEF0 gets it from DSP::addInput; 1CA9DA0 and 1CA9E60 set the speaker levels on it")]
    public nint DummyConnection;

    /// <summary>FMOD channel group of this sound alone.</summary>
    [FieldOffset(0x1F8)]
    [Source("1CA00C0 creates a group with a name that ends in \"_DummyGroup\"; 1CA9770 releases it")]
    public nint DummyGroup;

    /// <summary>FMOD sound unit at the head of DummyGroup.</summary>
    [FieldOffset(0x208)]
    [Source("1CA00C0 gets it with ChannelGroup::getDSPHead of DummyGroup")]
    public nint DummyGroupDsp;

    /// <summary>FMOD sound unit at the head of ChannelGroup.</summary>
    [FieldOffset(0x210)]
    [Source("1C9EEF0 gets it with ChannelGroup::getDSPHead of ChannelGroup")]
    public nint ChannelGroupDsp;

    /// <summary>FMOD sound unit the event played into before DummyGroup was put between.</summary>
    [FieldOffset(0x218)]
    [Source("1C9EEF0 gets it with DSP::getOutput and then disconnects the event from it")]
    public nint OriginalOutputDsp;

    /// <summary>FMOD sound that is played in place of one from the bank.</summary>
    [FieldOffset(0x220)]
    [Source("1CA9CC0 stores it; 1CA9AF0 hands it to FMOD from the event callback 1CA5770, type 6")]
    public nint ExternalSound;

    /// <summary>Sound bank the event comes from.</summary>
    [FieldOffset(0x228)]
    [Source("1CA9D00 stores it and counts itself in with 1C9C160; 1C9BFB0 counts it out; 1C9BD10 warns \"SoundBank still referenced by a Cue\"")]
    public nint SoundBank;

    /// <summary>Name of the FMOD category of the event.</summary>
    [FieldOffset(0x230)]
    [Source("1C9F990 gets it as the name of Event::getCategory")]
    public nint CategoryName;

    /// <summary>The sound manager's number of the category.</summary>
    [FieldOffset(0x238)]
    [Source("1C9F990 finds it by CategoryName in the sound manager (1C88490); 1CA0A00 gets the category's volume with it; FFFFh for none")]
    public ushort CategoryId;

    /// <summary>The volume must be handed to FMOD again.</summary>
    [FieldOffset(0x23A)]
    [Source("1CA9470 and 1CA0660 set it with a new volume; 1CA0A00 sets the volume in FMOD and clears it")]
    public bool VolumeChanged;

    /// <summary>Place in the sound to start from, in milliseconds.</summary>
    [FieldOffset(0x23C)]
    [Source("1C9FE00 stores it; 1CA9B60 passes it to Channel::setPosition")]
    public uint StartPosition;

    /// <summary>FMOD sound that is being moved to StartPosition.</summary>
    [FieldOffset(0x240)]
    [Source("1CA9B60 gets it with Channel::getCurrentSound; 1CA19C0 asks for its state with getOpenState and clears it when the jump is done")]
    public nint SeekingSound;

    /// <summary>Loudness of the event in decibels, for the HDR mix.</summary>
    [FieldOffset(0x248)]
    [Source("1CA00C0 and 1CA03D0 work it out from the event's volume, -60 for silence; 1CA19C0 takes the HDR level from it")]
    public float VolumeDecibels;

    /// <summary>Volume of the event after the HDR mix.</summary>
    [FieldOffset(0x24C)]
    [Source("1CA19C0 turns the difference of VolumeDecibels and the HDR level back into a factor and sets it as the event's volume")]
    public float HdrVolume;

    /// <summary>The sound takes part in the HDR mix, in which loud sounds push down quiet ones.</summary>
    [FieldOffset(0x250)]
    [Source("start value from the sound manager through 1C79760; 1CA19C0 works out HdrVolume only when it is set and the event has no \"NoHDR\"")]
    public bool UsesHdr;

    /// <summary>Volume set for the event in the bank.</summary>
    [FieldOffset(0x254)]
    [Source("1C9F990 reads it with Event::getPropertyByIndex; 1CA19C0 multiplies it by what VolumeReduction leaves")]
    public float EventVolume;

    /// <summary>How much the sound is turned down at the moment, in percent.</summary>
    [FieldOffset(0x258)]
    [Source("1CA19C0 multiplies EventVolume by 1 minus a hundredth of it")]
    public float VolumeReduction;

    /// <summary>Spreads a sound with several channels over the speakers.</summary>
    [FieldOffset(0x260)]
    [Source("1CA37F0 finds it by the event property \"MultichannelID\"; 1CA0A00 and 1C9EEF0 set the speaker levels with it through 1CACC00; 1CACBF0 lets go of it")]
    public nint MultichannelPanner;

    /// <summary>Counted object that keeps ExternalSound alive.</summary>
    [FieldOffset(0x268)]
    [Source("1CA9CC0 stores it and raises its count (1C9D700); 1CA9770 lowers the count (1C9D5B0)")]
    public nint ExternalSoundOwner;
}

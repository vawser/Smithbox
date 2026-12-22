#nullable enable
using System.Numerics;
using System.Text.RegularExpressions;

namespace Andre.Formats.GameRead;

/// <summary>
/// Havok files as the games read them. Every tagfile gets its sections, types, items and pointers checked
/// (<see cref="HkxTagfile" />). Skeletons and animations are then followed the way the game does: root, animation
/// container, first skeleton or first binding, its animation, and every block of the compressed curves.
/// Rules are described in Claude/Documentation/File Read Rules (ER)/3. Havok animations (HKX).md.
/// </summary>
public sealed partial class HkxGameReader : IGameFileReader
{
    [GeneratedRegex(@"(^|[\\/])a\d+_\d+\.hkx$", RegexOptions.IgnoreCase)]
    private static partial Regex AnimationName();

    [GeneratedRegex(@"(^|[\\/])skeleton\.hkx$", RegexOptions.IgnoreCase)]
    private static partial Regex SkeletonName();

    public bool Handles(string name, GameFile file)
    {
        // 14170C820 looks at the four letters at 4 only
        return IsPackfile(file) || file.Length >= 8 && System.Text.Encoding.ASCII.GetString(file.Span(4, 4)) is "TAG0" or "TCM0";
    }

    private static bool IsPackfile(GameFile file) => file.Length >= 8 && file.U32(0) == HkxPackfile.Magic;

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (report.Game.Havok.Unread) return;
        if (report.Game.Havok.Packfile)
        {
            var pack = new HkxPackfile(file, report);
            if (pack.Usable && !pack.OtherVersion) new Walk(file, report, pack, AnimationName().IsMatch(name), SkeletonName().IsMatch(name)).Run();
            return;
        }
        // Old files the game never opens (the a00_0000.hkx of three face partsbnds). As animations, AnibndHkxReader reports them.
        if (IsPackfile(file)) return;

        var tag = new HkxTagfile(file, report);
        if (!tag.Usable || tag.IsCompendium || tag.OtherVersion) return;
        if (tag.TypeCount == 0)
        {
            // 1416B09B0: "Compendium with signature {} needed to load". The IDs known here are those of animations: collision has many more.
            if (AnimationName().IsMatch(name) || SkeletonName().IsMatch(name))
                report.Notice("HKX-CompendiumId", 0, $"The file needs a compendium with the ID {tag.CompendiumId:X16}, which none of the game's own binders has. " +
                                                     "Without one in the same binder the game can't load it.");
            return;
        }

        new Walk(file, report, tag, AnimationName().IsMatch(name), SkeletonName().IsMatch(name)).Run();
    }

    private sealed class Walk(GameFile file, GameReadReport report, IHkxObjects tag, bool isAnimation, bool isSkeleton)
    {
        // Native layouts of the game's own classes: it reads a file in place, so its offsets are these. They are the same in
        // every Havok version so far, but for the size of the class they all start with.
        private const int RootVariants = 0x00, VariantSize = 0x18, VariantClass = 0x08, VariantObject = 0x10;
        private const int FrameDuration = 0x40, FrameSamples = 0x48;
        private readonly int ContainerSkeletons = tag.BaseSize, ContainerAnimations = tag.BaseSize + 0x10, ContainerBindings = tag.BaseSize + 0x20;
        private readonly int SkeletonParents = tag.BaseSize + 0x08, SkeletonBones = tag.BaseSize + 0x18, SkeletonPose = tag.BaseSize + 0x28;
        private readonly int AnimType = tag.BaseSize, AnimDuration = tag.BaseSize + 0x04, AnimTracks = tag.BaseSize + 0x08, AnimFloats = tag.BaseSize + 0x0C,
            AnimMotion = tag.BaseSize + 0x10;
        private readonly int BindingAnimation = tag.BaseSize + 0x08, BindingBones = tag.BaseSize + 0x10, BindingFloatSlots = tag.BaseSize + 0x20;
        private readonly int SplineFrames = tag.BaseSize + 0x28, SplineBlocks = tag.BaseSize + 0x2C, SplineMaxFrames = tag.BaseSize + 0x30,
            SplineMaskSize = tag.BaseSize + 0x34, SplineBlockInverse = tag.BaseSize + 0x3C, SplineFrameDuration = tag.BaseSize + 0x40,
            SplineBlockOffsets = tag.BaseSize + 0x48, SplineFloatOffsets = tag.BaseSize + 0x58, SplineData = tag.BaseSize + 0x88;
        private readonly int InterleavedTransforms = tag.BaseSize + 0x28, InterleavedFloats = tag.BaseSize + 0x38;

        private readonly long data = tag.DataStart;

        public void Run()
        {
            var root = tag.Root;
            if (tag.TypeName(root.Type) != "hkRootLevelContainer")
            {
                // 14012F760: another root gives null, which 1401B4CE0 and 1401B5494 use without a check
                if (isAnimation || isSkeleton)
                    report.Fatal("HKX-Root", tag.RootAt, $"The first object is a {tag.TypeName(root.Type)}, not an hkRootLevelContainer. The game drops the file and crashes on the missing animation.");
                return;
            }

            if (Container(root) is not { } container)
            {
                if (isSkeleton) report.Fatal("HKX-NoContainer", data, "The file has no hkaAnimationContainer. The game crashes looking for the skeleton (1401B5494).");
                else if (isAnimation && (report.Game.Havok.Packfile || report.Game.FirstGeneration))
                    report.Fatal("HKX-NoContainer", data, "The file has no hkaAnimationContainer. The game uses it without looking and crashes."); // DS3 1408275E0, DSR 140440DF1
                else if (isAnimation) report.Wrong("HKX-NoContainer", data, "The file has no hkaAnimationContainer, so the animation doesn't exist for the game.");
                return;
            }

            var skeletons = Array(container.Offset + ContainerSkeletons, 8);
            var animations = Array(container.Offset + ContainerAnimations, 8);
            var bindings = Array(container.Offset + ContainerBindings, 8);

            // 1401B53A0: skeletons[0], or no skeleton at all
            if (isSkeleton && skeletons.Count == 0)
                report.Wrong("HKX-NoSkeleton", data + container.Offset + ContainerSkeletons, "The skeleton file has no skeleton in it, so the character has no animation at all.");
            if (skeletons.Count > 0) Skeleton(Object(skeletons, 0));

            if (isAnimation)
            {
                // 1401B4CE0 calls a function of animations[0] without a null check
                if (animations.Count == 0)
                    report.Wrong("HKX-NoAnimation", data + container.Offset + ContainerAnimations, "The animation container lists no animation. The game marks the file as broken.");
                else if (Object(animations, 0) == null)
                    report.Fatal("HKX-NoAnimation", data + animations.Offset, "The first animation of the container is empty. The game crashes on it.");

                // Only bindings[0] is a clip. 1401B3EA0 (binders split in _divNN) takes it without looking at the count.
                if (bindings.Count == 0)
                    report.Fatal("HKX-NoBinding", data + container.Offset + ContainerBindings, "The animation container has no binding. The game doesn't find the animation, or crashes if it is in a split (_div) binder.");
                else if (bindings.Count > 1)
                    report.Notice("HKX-ExtraBindings", data + container.Offset + ContainerBindings, $"The file has {bindings.Count} bindings. The game only plays the first.");
            }

            for (var i = 0; i < bindings.Count; i++)
            {
                if (Object(bindings, i) is { } binding) Binding(binding);
                else if (isAnimation && i == 0) report.Fatal("HKX-NoBinding", data + bindings.Offset, "The first binding of the container is empty. The game crashes on it.");
            }
        }

        // ---- following pointers ---------------------------------------------------------------------------------

        private HkxTagfile.Item? Follow(int at) => tag.Follow(at);

        private HkxTagfile.Item Array(int at, int size) => tag.Array(at, size);

        private HkxTagfile.Item? Object(HkxTagfile.Item pointers, int i) => Follow(pointers.Offset + i * 8);

        private bool Is(HkxTagfile.Item item, string type) => tag.TypeName(item.Type) == type;

        // 141696F60: the first variant of that class, by the object's own type or else by the class name written there
        private HkxTagfile.Item? Container(HkxTagfile.Item root)
        {
            var variants = Array(root.Offset + RootVariants, VariantSize);
            for (var i = 0; i < variants.Count; i++)
            {
                var at = variants.Offset + i * VariantSize;
                var value = Follow(at + VariantObject);
                if (value is { } item && Is(item, "hkaAnimationContainer")) return item;
                if (value is { } other && tag.TypeName(other.Type) == "" && Follow(at + VariantClass) is { } text &&
                    file.Ascii(data + text.Offset) == "hkaAnimationContainer") return other;
            }

            return null;
        }

        // ---- skeleton -------------------------------------------------------------------------------------------

        private void Skeleton(HkxTagfile.Item? found)
        {
            if (found is not { } skeleton) return;
            var bones = Array(skeleton.Offset + SkeletonBones, 0x10);
            var parents = Array(skeleton.Offset + SkeletonParents, 2);
            var pose = Array(skeleton.Offset + SkeletonPose, 0x30);

            // 1417B80E0 writes to bones[0] whatever the count is
            if (bones.Count == 0)
            {
                report.Fatal("HKX-SkeletonBones", data + skeleton.Offset + SkeletonBones, "The skeleton has no bones. The game writes to the first one anyway and crashes.");
                return;
            }

            // 1417B80E0 loops over the bones and reads a parent for each, without looking at the parent count
            if (parents.Count < bones.Count)
                report.Fatal("HKX-SkeletonParents", data + skeleton.Offset + SkeletonParents, $"The skeleton has {bones.Count} bones but {parents.Count} parent indices. The game reads one for every bone.");

            // 141656580 copies 0x30 bytes a bone, again by the bone count only, with aligned reads
            if (pose.Count < bones.Count)
                report.Fatal("HKX-SkeletonPose", data + skeleton.Offset + SkeletonPose, $"The skeleton has {bones.Count} bones but {pose.Count} rest transforms. The game reads one for every bone.");
            Aligned(pose, "The skeleton's rest pose");

            for (var i = 0; i < Math.Min(parents.Count, bones.Count); i++)
            {
                var parent = file.I16(data + parents.Offset + i * 2);
                if (parent >= i)
                    report.Notice("HKX-SkeletonOrder", data + parents.Offset + i * 2, $"Bone {i} comes before its parent {parent}. In the game's own skeletons parents always come first.");
            }
        }

        /// <summary>Data read with movaps, which crashes when it isn't on a 16-byte boundary</summary>
        private void Aligned(HkxTagfile.Item item, string what)
        {
            if (item.Count > 0 && (data + item.Offset) % 16 != 0)
                report.Fatal("HKX-Align", data + item.Offset, $"{what} doesn't start on a multiple of 16 bytes. The game crashes when it reads it.");
        }

        // ---- animation ------------------------------------------------------------------------------------------

        private void Binding(HkxTagfile.Item binding)
        {
            if (Follow(binding.Offset + BindingAnimation) is not { } animation)
            {
                // 1403C4AC8, 141659F50
                report.Fatal("HKX-BindingAnimation", data + binding.Offset + BindingAnimation, "The binding has no animation. The game crashes when it plays it.");
                return;
            }

            var at = data + animation.Offset;
            var tracks = file.I32(at + AnimTracks);
            var floats = file.I32(at + AnimFloats);
            var bones = Array(binding.Offset + BindingBones, 2);
            var slots = Array(binding.Offset + BindingFloatSlots, 2);

            // 14166FC10, 14166F650: the map is read by track number up to the animation's track count.
            // No map at all means track N is bone N. A bone number outside the skeleton is skipped.
            if (bones.Count > 0 && bones.Count < tracks)
                report.Wrong("HKX-TrackMap", data + binding.Offset + BindingBones, $"The animation has {tracks} bone tracks, but its binding names a bone for {bones.Count}. The other tracks move random bones.");
            if (slots.Count > 0 && slots.Count < floats)
                report.Wrong("HKX-TrackMap", data + binding.Offset + BindingFloatSlots, $"The animation has {floats} float tracks, but its binding names a slot for {slots.Count}. The other tracks go to random slots.");

            var duration = file.F32(at + AnimDuration);
            if (!float.IsFinite(duration) || duration < 0)
                report.Wrong("HKX-Duration", at + AnimDuration, $"The animation's length is {duration} seconds, so the game can't tell which frame to show.");

            var type = file.I32(at + AnimType);
            var name = tag.TypeName(animation.Type);
            // 1416584A0, 14165A704: 4 means quantized, whatever the class is
            if (type == 4 && name != "hkaQuantizedAnimation")
                report.Fatal("HKX-AnimationType", at + AnimType, $"The animation is marked as quantized (4), but it is a {name}. The game reads its data as something it is not.");

            if (tracks < 0 || floats < 0)
                report.Fatal("HKX-Tracks", at + AnimTracks, $"The animation has {tracks} bone tracks and {floats} float tracks.");
            else if (name == "hkaSplineCompressedAnimation") Spline(animation, tracks, floats, duration);
            else if (name == "hkaInterleavedUncompressedAnimation") Interleaved(animation, tracks, floats);

            if (Follow(animation.Offset + AnimMotion) is { } motion && Is(motion, "hkaDefaultAnimatedReferenceFrame")) RootMotion(motion, duration);
        }

        // 14167B8D0
        private void RootMotion(HkxTagfile.Item motion, float animationDuration)
        {
            var samples = Array(motion.Offset + FrameSamples, 0x10);
            var duration = file.F32(data + motion.Offset + FrameDuration);
            var at = data + motion.Offset + FrameSamples;
            if (samples.Count == 0)
                report.Fatal("HKX-RootMotion", at, "The root motion has no samples. The game reads one anyway and crashes.");
            else if (samples.Count == 1 && duration > 0) // sample = time / (duration / 0)
                report.Fatal("HKX-RootMotion", at, "The root motion has a single sample over a length of time. The game divides by zero and reads far outside the file. Use at least two samples.");
            Aligned(samples, "The root motion");
            if (samples.Count > 0) Aligned(motion, "The root motion object");

            // Past its own length the last sample is held
            if (Math.Abs(duration - animationDuration) > 0.001f + animationDuration * 0.001f)
                report.Notice("HKX-RootMotionLength", data + motion.Offset + FrameDuration, $"The root motion is {duration:0.###} s long and the animation {animationDuration:0.###} s. The game spreads the samples over the root motion's own length.");
            for (var i = 0; i < samples.Count * 4; i++)
                if (!float.IsFinite(file.F32(data + samples.Offset + i * 4)))
                {
                    report.Wrong("HKX-RootMotionValue", data + samples.Offset + i * 4, $"Root motion sample {i / 4} is not a number, which would move the character nowhere sensible.");
                    break;
                }
        }

        // 14167BB80 (frame count), 14167BBC0, 14167C000
        private void Interleaved(HkxTagfile.Item animation, int tracks, int floats)
        {
            var transforms = Array(animation.Offset + InterleavedTransforms, 0x30);
            var values = Array(animation.Offset + InterleavedFloats, 4);
            var at = data + animation.Offset + InterleavedTransforms;
            if (tracks == 0 && floats == 0)
            {
                report.Fatal("HKX-Frames", at, "The animation has no tracks at all. The game divides by zero counting its frames and crashes.");
                return;
            }

            var frames = tracks > 0 ? transforms.Count / tracks : values.Count / floats;
            if (frames < 1) report.Fatal("HKX-Frames", at, "The animation has no frames. The game reads one anyway and crashes.");
            else if (tracks > 0 && transforms.Count % tracks != 0)
                report.Wrong("HKX-Frames", at, $"The animation has {transforms.Count} transforms for {tracks} bone tracks, which is not a whole number of frames. The rest is ignored.");
            if ((long)frames * floats > values.Count)
                report.Fatal("HKX-Frames", data + animation.Offset + InterleavedFloats, $"The animation has {frames} frames of {floats} float tracks, but only {values.Count} values. The game reads past them.");
            Aligned(transforms, "The animation's transforms");
        }

        // ---- spline compressed ------------------------------------------------------------------------------------

        // 1416756B0 (transforms and floats), 1416751B0, 141674F00
        private void Spline(HkxTagfile.Item animation, int tracks, int floats, float duration)
        {
            var at = data + animation.Offset;
            var frames = file.I32(at + SplineFrames);
            var blocks = file.I32(at + SplineBlocks);
            var maxFrames = file.I32(at + SplineMaxFrames);
            var maskSize = file.I32(at + SplineMaskSize);
            var frameDuration = file.F32(at + SplineFrameDuration);
            var offsets = Array(animation.Offset + SplineBlockOffsets, 4);
            var floatOffsets = Array(animation.Offset + SplineFloatOffsets, 4);
            var bytes = Array(animation.Offset + SplineData, 1);

            if (frames < 1) report.Fatal("HKX-Frames", at + SplineFrames, $"The animation says it has {frames} frames.");
            // block = frame / (maxFramesPerBlock - 1)
            if (maxFrames == 1)
                report.Fatal("HKX-BlockFrames", at + SplineMaxFrames, "The blocks hold 1 frame at most. The game divides by that minus 1, which is zero, and crashes.");
            else if (maxFrames is < 1 or > 256) // the time in a block is a byte
                report.Wrong("HKX-BlockFrames", at + SplineMaxFrames, $"The blocks hold up to {maxFrames} frames. The game counts the frames of a block in one byte, so only 2 to 256 work.");
            else if ((long)blocks * (maxFrames - 1) < frames - 1)
                report.Wrong("HKX-BlockFrames", at + SplineBlocks, $"{blocks} blocks of {maxFrames} frames are too few for {frames} frames. The end of the animation is read from the wrong part of the last block.");

            if (blocks < 1 || offsets.Count < blocks)
            {
                report.Fatal("HKX-BlockOffsets", at + SplineBlockOffsets, $"The animation says it has {blocks} blocks, and has {offsets.Count} block offsets. The game reads outside the list.");
                return;
            }

            // 141675B7B..141675BA1 reads the float offset of the block even when there are no float tracks
            if (floatOffsets.Count < blocks)
            {
                report.Fatal("HKX-BlockOffsets", at + SplineFloatOffsets, $"The animation has {blocks} blocks but {floatOffsets.Count} float block offsets. The game reads one for each block even without float tracks, and crashes.");
                return;
            }

            // time in block = frame * frameDuration, then knot = time * blockInverseDuration * (maxFramesPerBlock - 1)
            var step = frameDuration * file.F32(at + SplineBlockInverse) * (maxFrames - 1);
            if (maxFrames > 1 && (!float.IsFinite(step) || Math.Abs(step - 1) > 0.01f))
                report.Wrong("HKX-BlockTiming", at + SplineBlockInverse, $"One frame moves {step:0.###} knots through the curves instead of 1: the frame duration, inverse block duration and frames per block don't fit together, so the animation plays the wrong moments.");
            // The frame shown is time / duration * (frames - 1), so a wrong duration only changes the speed
            if (frames > 1 && float.IsFinite(duration) && Math.Abs(duration - (frames - 1) * frameDuration) > 0.5f * Math.Abs(frameDuration) + 0.001f)
                report.Notice("HKX-Duration", at + AnimDuration, $"The animation is {duration:0.###} s long, but its {frames} frames of {frameDuration:0.####} s make {(frames - 1) * frameDuration:0.###} s. The game spreads the frames over the length.");

            if (maskSize < tracks * 4L + floats)
            {
                report.Wrong("HKX-MaskSize", at + SplineMaskSize, $"The curve data is said to start {maskSize} bytes into each block, but the {tracks} bone and {floats} float track headers take {tracks * 4L + floats}. The game reads headers as curves.");
                return;
            }

            for (var b = 0; b < blocks; b++)
            {
                var start = (long)file.U32(data + offsets.Offset + b * 4);
                var end = b + 1 < offsets.Count ? Math.Min((long)file.U32(data + offsets.Offset + (b + 1) * 4), bytes.Count) : bytes.Count;
                if (start + maskSize > bytes.Count)
                {
                    report.Fatal("HKX-BlockData", data + offsets.Offset + b * 4, $"Block {b} starts at 0x{start:X}, but there are only 0x{bytes.Count:X} bytes of data.");
                    return;
                }

                var block = new Curves(file, report, data + bytes.Offset, bytes.Count, b);
                if (!block.Read(start, tracks, floats, maskSize, file.U32(data + floatOffsets.Offset + b * 4), end)) return;
            }
        }
    }

    /// <summary>
    /// The curves of one block, stepped through as 1416756B0 does. Padding is to the address, not to the block's start.
    /// </summary>
    private struct Curves(GameFile file, GameReadReport report, long origin, int size, int block)
    {
        private long at;
        private bool failed;

        public bool Read(long start, int tracks, int floats, int maskSize, uint floatStart, long end)
        {
            at = origin + start + maskSize;
            for (var t = 0; t < tracks && !failed; t++)
            {
                var head = origin + start + t * 4L;
                int quantization = file.U8(head);
                int position = quantization & 3, rotation = quantization >> 2 & 0xF, scale = quantization >> 6;
                // 1416758FD, 141675972, 141675AEA: any other number skips the track part without reading its data
                if (position > 1 || rotation > 5 || scale > 1)
                {
                    report.Wrong("HKX-Quantization", head, $"Block {block}, bone track {t} uses a compression the game doesn't have (0x{quantization:X2}). It skips it, and reads the wrong data for the tracks after it.");
                    return false;
                }

                Vector("position", t, file.U8(head + 1), position == 1);
                Rotation(t, file.U8(head + 2), rotation);
                Vector("scale", t, file.U8(head + 3), scale == 1);
            }

            var limit = floats > 0 && floatStart < end - start ? start + floatStart : end;
            if (!failed && at > origin + limit)
            {
                report.Wrong("HKX-BlockOverrun", at, $"The bone tracks of block {block} take 0x{at - origin - limit:X} bytes more than there are before the next part. The game reads other data as curves.");
                return false;
            }

            if (failed || floats == 0) return !failed;
            at = origin + start + floatStart;
            for (var f = 0; f < floats && !failed; f++)
            {
                int mask = file.U8(origin + start + tracks * 4L + f);
                // 141675BD0
                if ((mask >> 1 & 3) > 1)
                {
                    report.Wrong("HKX-Quantization", origin + start + tracks * 4L + f, $"Block {block}, float track {f} uses a compression the game doesn't have (0x{mask:X2}). It skips it, and reads the wrong data for the tracks after it.");
                    return false;
                }

                Vector("value", f, mask & 0xF9, (mask & 2) != 0);
            }

            if (!failed && at > origin + end)
            {
                report.Wrong("HKX-BlockOverrun", at, $"The float tracks of block {block} go 0x{at - origin - end:X} bytes past its end. The game reads other data as curves.");
                return false;
            }

            return !failed;
        }

        private void Align(int to) => at = (at + to - 1) / to * to;

        private bool Take(long bytes, string what, int track)
        {
            if (failed || at + bytes <= origin + size) return !failed;
            report.Fatal("HKX-BlockData", at, $"The {what} of track {track} in block {block} goes past the end of the animation's data. The game reads whatever follows in memory.");
            return !(failed = true);
        }

        // 141673550 (16 bit), 1416738E0 (8 bit)
        private void Vector(string what, int track, int mask, bool wide)
        {
            if (mask != 0)
            {
                var points = (mask & 0xF0) != 0 ? Knots(what, track) : 0;
                if (failed) return;
                Align(4);
                for (var axis = 0; axis < 3; axis++)
                {
                    // One value that doesn't change, or the lowest and highest of a curve
                    var values = (mask & 1 << axis) != 0 ? 1 : (mask & 0x10 << axis) != 0 ? 2 : 0;
                    if (!Take(values * 4, what, track)) return;
                    for (; values > 0; values--, at += 4)
                        // Used as it is. The game's own c5800 has bones like this, so it can go unseen.
                        if (!float.IsFinite(file.F32(at)))
                            report.Notice("HKX-CurveValue", at, $"The {what} of track {track} in block {block} is not a number, so the bone has no place.");
                }

                var bytes = (long)points * BitOperations.PopCount((uint)(mask >> 4 & 7)) * (wide ? 2 : 1);
                if (!Take(bytes, what, track)) return;
                at += bytes;
            }

            Align(4);
        }

        // 141673C40..141674190 for the six formats: polar 32, three components in 40, 48 and 24 bits, straight 16, whole
        private static readonly int[] RotationSizes = [4, 5, 6, 3, 2, 16], RotationAlign = [4, 1, 2, 1, 2, 4];

        private void Rotation(int track, int mask, int format)
        {
            if (mask != 0)
            {
                var points = (mask & 0xF0) != 0 ? Knots("rotation", track) : 1;
                if (failed) return;
                Align(RotationAlign[format]);
                if (!Take((long)points * RotationSizes[format], "rotation", track)) return;
                at += (long)points * RotationSizes[format];
            }

            Align(4);
        }

        /// <summary>The start of a curve (141674D60): last point, degree, then the knots. Returns the number of points.</summary>
        private int Knots(string what, int track)
        {
            if (!Take(3, what, track)) return 0;
            int last = file.U16(at), degree = file.U8(at + 2);
            var from = at;
            at += 3;
            if (degree is < 1 or > 3 && report.Game.Havok.SkipsBadDegree)
                // DS3 141294DD6: nothing is written for the bone, and the reading goes on behind the curve
                report.Wrong("HKX-CurveDegree", from + 2, $"The {what} curve of track {track} in block {block} has degree {degree}. The game only has functions for 1, 2 and 3, and leaves the curve out.");
            else if (degree is < 1 or > 3)
            {
                // The table of curve functions (143BD7E20) is empty at 0, and other functions follow 3
                report.Fatal("HKX-CurveDegree", from + 2, $"The {what} curve of track {track} in block {block} has degree {degree}. The game only has functions for 1, 2 and 3, and crashes.");
                failed = true;
                return 0;
            }

            if (last < degree)
            {
                report.Wrong("HKX-CurvePoints", from, $"The {what} curve of track {track} in block {block} has {last + 1} points, too few for degree {degree}. The game reads points from before the curve.");
                failed = true;
                return 0;
            }

            var count = last + degree + 2;
            if (!Take(count, what, track)) return 0;
            var knots = file.Span(at, count);
            for (var k = 1; k < count; k++)
            {
                if (knots[k] >= knots[k - 1]) continue;
                report.Wrong("HKX-CurveKnots", at + k, $"The knots of the {what} curve of track {track} in block {block} go backwards. The game searches them in order, so it can pick the wrong part of the curve or never stop.");
                break;
            }

            at += count;
            return last + 1;
        }
    }
}

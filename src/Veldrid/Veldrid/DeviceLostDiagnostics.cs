using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortice.Vulkan;
using static Vortice.Vulkan.Vulkan;

namespace Veldrid
{
    /// <summary>
    /// Works out what the GPU was doing when the device was lost. Nothing can be asked of the GPU after that,
    /// so command buffers leave named checkpoints behind them, which the driver reports the last of.
    /// <list type="bullet">
    /// <item>Checkpoints: VK_NV_device_diagnostic_checkpoints where there is one, else VK_AMD_buffer_marker: each
    /// checkpoint writes its id into a host visible buffer when the GPU reaches it (top of pipe) and once the work
    /// before it has finished (bottom of pipe), and the buffer is read after the loss.</item>
    /// <item>Fault address: VK_EXT_device_fault gives it; VK_EXT_device_address_binding_report gives the address range
    /// of every buffer and image as it is bound and unbound, so the address can be matched to a live object or to one
    /// freed shortly before.</item>
    /// <item>Recently destroyed buffers and images, by name and frame, for drivers without the binding report.</item>
    /// </list>
    /// </summary>
    internal unsafe sealed class DeviceLostDiagnostics
    {
        private const int MaxCheckpoints = 16384;
        private const int MaxUnbinds = 8192;
        private const int MaxDestroys = 512;

        // The device whose address binding reports arrive through the static debug callback
        private static DeviceLostDiagnostics _current;

        private readonly GraphicsDevice _gd;
        private readonly VkQueue[] _queues;
        private readonly bool _hasCheckpoints;
        private readonly bool _hasBufferMarker;
        private readonly bool _hasCoherentMemory;
        private readonly bool _hasDeviceFault;
        private readonly bool _hasMemoryBudget;
        private readonly bool _hasAddressBinding;

        // A checkpoint can only hold a pointer sized value (a 32 bit one for buffer markers), so it is the index of its
        // name here
        private readonly string[] _checkpointNames = new string[MaxCheckpoints];
        private readonly byte[] _checkpointQueues = new byte[MaxCheckpoints];
        private long _nextCheckpoint;

        // Buffer markers: for each queue type, the last checkpoint reached and the last one whose earlier work finished
        private VkBuffer _markerBuffer;
        private VkDeviceMemory _markerMemory;
        private uint* _markers;
        private string _markerMemoryKind = "";

        // Address bindings: what is bound now, and what was unbound most recently
        private readonly object _bindingLock = new object();
        private readonly Dictionary<ulong, Binding> _live = new Dictionary<ulong, Binding>();
        private readonly Binding[] _unbound = new Binding[MaxUnbinds];
        private long _unboundCount;
        private long _bindReports;

        // Names given to buffers and textures, by handle
        private readonly ConcurrentDictionary<ulong, string> _names = new ConcurrentDictionary<ulong, string>();

        private readonly object _destroyLock = new object();
        private readonly Destroyed[] _destroyed = new Destroyed[MaxDestroys];
        private long _destroyedCount;

        private readonly List<(ulong Address, ulong Precision)> _faultAddresses = new List<(ulong, ulong)>();

        private readonly object _reportLock = new object();
        private string _report;

        private struct Binding
        {
            public VkObjectType Type;
            public ulong Handle;
            public ulong Address;
            public ulong Size;
            public bool Internal;
            public long Frame;
            public string Name;
        }

        private struct Destroyed
        {
            public string Kind;
            public ulong Handle;
            public string Name;
            public long Frame;
        }

        public DeviceLostDiagnostics(GraphicsDevice gd, IEnumerable<VkQueue> queues, bool hasCheckpoints,
            bool hasBufferMarker, bool hasCoherentMemory, bool hasDeviceFault, bool hasMemoryBudget, bool hasAddressBinding)
        {
            _gd = gd;
            _queues = queues.ToArray();
            _hasCheckpoints = hasCheckpoints;
            _hasBufferMarker = hasBufferMarker && !hasCheckpoints;
            _hasCoherentMemory = hasCoherentMemory;
            _hasDeviceFault = hasDeviceFault;
            _hasMemoryBudget = hasMemoryBudget;
            _hasAddressBinding = hasAddressBinding;
            _current = this;

            if (_hasBufferMarker && !CreateMarkerBuffer())
                _hasBufferMarker = false;
        }

        /// <summary>
        /// The marker buffer is made directly rather than through VMA, so its memory type can be picked: device
        /// coherent and uncached memory (VK_AMD_device_coherent_memory) is written past the GPU's caches, so the
        /// markers are still there after a hang.
        /// </summary>
        private bool CreateMarkerBuffer()
        {
            ulong size = (ulong)((int)QueueType.QueueTypeCount * 2 * sizeof(uint));
            VkDevice device = _gd.Device;

            var bufferCI = new VkBufferCreateInfo
            {
                size = size,
                usage = VkBufferUsageFlags.TransferDst,
                sharingMode = VkSharingMode.Exclusive
            };
            if (vkCreateBuffer(device, &bufferCI, null, out _markerBuffer) != VkResult.Success)
                return false;

            vkGetBufferMemoryRequirements(device, _markerBuffer, out VkMemoryRequirements requirements);
            vkGetPhysicalDeviceMemoryProperties(_gd.PhysicalDevice, out VkPhysicalDeviceMemoryProperties memory);

            VkMemoryPropertyFlags hostCoherent = VkMemoryPropertyFlags.HostVisible | VkMemoryPropertyFlags.HostCoherent;
            VkMemoryPropertyFlags deviceCoherent = hostCoherent | VkMemoryPropertyFlags.DeviceCoherentAMD |
                                                   VkMemoryPropertyFlags.DeviceUncachedAMD;

            int type = -1;
            if (_hasCoherentMemory)
            {
                type = FindMemoryType(memory, requirements.memoryTypeBits, deviceCoherent);
                _markerMemoryKind = "device coherent, uncached";
            }

            if (type < 0)
            {
                type = FindMemoryType(memory, requirements.memoryTypeBits, hostCoherent);
                _markerMemoryKind = "host coherent";
            }

            if (type < 0)
            {
                vkDestroyBuffer(device, _markerBuffer, null);
                _markerBuffer = VkBuffer.Null;
                return false;
            }

            var allocateInfo = new VkMemoryAllocateInfo
            {
                allocationSize = requirements.size,
                memoryTypeIndex = (uint)type
            };
            if (vkAllocateMemory(device, &allocateInfo, null, out _markerMemory) != VkResult.Success)
            {
                vkDestroyBuffer(device, _markerBuffer, null);
                _markerBuffer = VkBuffer.Null;
                return false;
            }

            void* mapped;
            if (vkBindBufferMemory(device, _markerBuffer, _markerMemory, 0) != VkResult.Success ||
                vkMapMemory(device, _markerMemory, 0, size, 0, &mapped) != VkResult.Success)
            {
                DestroyMarkerBuffer();
                return false;
            }

            _markers = (uint*)mapped;
            for (int i = 0; i < (int)QueueType.QueueTypeCount * 2; i++)
                _markers[i] = 0;

            return true;
        }

        private static int FindMemoryType(VkPhysicalDeviceMemoryProperties memory, uint typeBits, VkMemoryPropertyFlags flags)
        {
            for (int i = 0; i < memory.memoryTypeCount; i++)
            {
                if ((typeBits & (1u << i)) != 0 && (memory.memoryTypes[i].propertyFlags & flags) == flags)
                    return i;
            }

            return -1;
        }

        public void DestroyMarkerBuffer()
        {
            VkDevice device = _gd.Device;
            if (_markers != null)
            {
                vkUnmapMemory(device, _markerMemory);
                _markers = null;
            }

            if (_markerBuffer != VkBuffer.Null)
            {
                vkDestroyBuffer(device, _markerBuffer, null);
                _markerBuffer = VkBuffer.Null;
            }

            if (_markerMemory != VkDeviceMemory.Null)
            {
                vkFreeMemory(device, _markerMemory, null);
                _markerMemory = VkDeviceMemory.Null;
            }

            if (_current == this)
                _current = null;
        }

        public void SetCheckpoint(VkCommandBuffer commandBuffer, QueueType queue, string name)
        {
            if (!_hasCheckpoints && !_hasBufferMarker)
                return;

            // Starts at 1, as some drivers skip a null marker, and a marker of 0 means none reached
            long id = Interlocked.Increment(ref _nextCheckpoint);
            _checkpointNames[id % MaxCheckpoints] = name;
            _checkpointQueues[id % MaxCheckpoints] = (byte)queue;

            if (_hasCheckpoints)
            {
                vkCmdSetCheckpointNV(commandBuffer, (void*)id);
                return;
            }

            ulong offset = (ulong)((int)queue * 2 * sizeof(uint));
            vkCmdWriteBufferMarkerAMD(commandBuffer, VkPipelineStageFlags.TopOfPipe, _markerBuffer, offset, (uint)id);
            vkCmdWriteBufferMarkerAMD(commandBuffer, VkPipelineStageFlags.BottomOfPipe, _markerBuffer, offset + sizeof(uint), (uint)id);
        }

        /// <summary>The name given to a buffer or image, kept to name it in the report</summary>
        public void NoteName(ulong handle, string name)
        {
            if (handle == 0)
                return;

            if (string.IsNullOrEmpty(name))
                _names.TryRemove(handle, out _);
            else
                _names[handle] = name;
        }

        /// <summary>A buffer or image queued for destruction, freed once the frames that use it have finished</summary>
        public void NoteDestroy(string kind, ulong handle)
        {
            _names.TryGetValue(handle, out string name);

            lock (_destroyLock)
            {
                _destroyed[_destroyedCount % MaxDestroys] = new Destroyed
                {
                    Kind = kind,
                    Handle = handle,
                    Name = name,
                    Frame = _gd.FrameNumber
                };
                _destroyedCount++;
            }
        }

        /// <summary>
        /// Debug messenger callback for VK_EXT_device_address_binding_report. Called from inside the driver, on whatever
        /// thread binds or frees the object, so it must not throw.
        /// </summary>
        [UnmanagedCallersOnly]
        public static uint AddressBindingCallback(VkDebugUtilsMessageSeverityFlagsEXT severity,
            VkDebugUtilsMessageTypeFlagsEXT type, VkDebugUtilsMessengerCallbackDataEXT* data, void* userData)
        {
            try
            {
                DeviceLostDiagnostics diagnostics = _current;
                if (diagnostics == null || data == null || (type & VkDebugUtilsMessageTypeFlagsEXT.DeviceAddressBinding) == 0)
                    return 0;

                // The binding is a structure in the callback data's chain
                void* next = data->pNext;
                while (next != null)
                {
                    if (*(VkStructureType*)next == VkStructureType.DeviceAddressBindingCallbackDataEXT)
                    {
                        var binding = (VkDeviceAddressBindingCallbackDataEXT*)next;
                        VkObjectType objectType = VkObjectType.Unknown;
                        ulong handle = 0;
                        if (data->objectCount > 0 && data->pObjects != null)
                        {
                            objectType = data->pObjects[0].objectType;
                            handle = data->pObjects[0].objectHandle;
                        }

                        diagnostics.OnBinding(objectType, handle, binding->baseAddress, binding->size,
                            binding->bindingType == VkDeviceAddressBindingTypeEXT.Bind,
                            (binding->flags & VkDeviceAddressBindingFlagsEXT.InternalObject) != 0);
                        break;
                    }

                    // Every chained structure starts with sType, then pNext
                    next = ((void**)next)[1];
                }
            }
            catch
            {
                // Losing one record is better than ending the process from inside the driver
            }

            return 0;
        }

        private void OnBinding(VkObjectType type, ulong handle, ulong address, ulong size, bool bind, bool isInternal)
        {
            _names.TryGetValue(handle, out string name);
            long frame = _gd.FrameNumber;

            lock (_bindingLock)
            {
                _bindReports++;

                // An object can be bound in more than one range (sparse); the key keeps them apart
                ulong key = handle ^ (address * 31);
                if (bind)
                {
                    _live[key] = new Binding
                    {
                        Type = type, Handle = handle, Address = address, Size = size, Internal = isInternal,
                        Frame = frame, Name = name
                    };
                }
                else
                {
                    _live.Remove(key);
                    _unbound[_unboundCount % MaxUnbinds] = new Binding
                    {
                        Type = type, Handle = handle, Address = address, Size = size, Internal = isInternal,
                        Frame = frame, Name = name
                    };
                    _unboundCount++;
                    _names.TryRemove(handle, out _);
                }
            }
        }

        /// <summary>
        /// Every use of a lost device fails, so this only does the work for the first of them.
        /// </summary>
        public string GetReport()
        {
            lock (_reportLock)
            {
                if (_report == null)
                {
                    StringBuilder report = new StringBuilder();
                    report.AppendLine("The graphics device was lost (VK_ERROR_DEVICE_LOST).");

                    AppendSection(report, "Device", AppendDevice);
                    AppendSection(report, "GPU fault", AppendDeviceFault);
                    AppendSection(report, "Fault address", AppendAddressLookup);
                    AppendSection(report, "Last GPU checkpoints", AppendCheckpoints);
                    AppendSection(report, "Recently destroyed", AppendDestroyed);
                    AppendSection(report, "Memory", AppendMemoryBudget);
                    AppendSection(report, "Application", AppendApplicationState);

                    if (GraphicsDevice.ValidationErrorCount > 0)
                    {
                        AppendSection(report, "Validation", r =>
                            r.AppendLine($"  {GraphicsDevice.ValidationErrorCount} errors, the latest: {GraphicsDevice.LastValidationError}"));
                    }

                    _report = report.ToString();
                }

                return _report;
            }
        }

        private static void AppendSection(StringBuilder report, string title, Action<StringBuilder> append)
        {
            report.AppendLine();
            report.AppendLine($"{title}:");

            try
            {
                append(report);
            }
            catch (Exception e)
            {
                report.AppendLine($"  Unavailable: {e.Message}");
            }
        }

        private void AppendDevice(StringBuilder report)
        {
            var driver = new VkPhysicalDeviceDriverProperties();
            var properties = new VkPhysicalDeviceProperties2 { pNext = &driver };
            vkGetPhysicalDeviceProperties2(_gd.PhysicalDevice, &properties);

            uint version = properties.properties.driverVersion;
            report.AppendLine($"  {Util.GetString((byte*)properties.properties.deviceName)} (vendor 0x{properties.properties.vendorID:X4})");
            report.AppendLine($"  Driver: {Util.GetString((byte*)driver.driverName)} {Util.GetString((byte*)driver.driverInfo)} " +
                $"({driver.driverID}, version {version >> 22}.{(version >> 12) & 0x3FF}.{version & 0xFFF}, raw 0x{version:X8})");
            report.AppendLine($"  Vulkan {properties.properties.apiVersion}");
            report.AppendLine($"  Wait after each submission: {(GraphicsDevice.WaitAfterEachSubmit ? "on" : "off")}");
        }

        private void AppendCheckpoints(StringBuilder report)
        {
            if (_hasCheckpoints)
            {
                AppendNvCheckpoints(report);
                return;
            }

            if (_hasBufferMarker)
            {
                AppendBufferMarkers(report);
                return;
            }

            report.AppendLine("  Neither VK_NV_device_diagnostic_checkpoints nor VK_AMD_buffer_marker is supported.");
        }

        private string CheckpointName(long id)
        {
            if (id <= 0)
                return "(none)";

            return _nextCheckpoint - id < MaxCheckpoints ? _checkpointNames[id % MaxCheckpoints] : "(overwritten)";
        }

        private void AppendBufferMarkers(StringBuilder report)
        {
            report.AppendLine($"  From VK_AMD_buffer_marker ({_markerMemoryKind} memory), {_nextCheckpoint} checkpoints set.");

            long next = _nextCheckpoint;
            for (int q = 0; q < (int)QueueType.QueueTypeCount; q++)
            {
                // Markers hold the low 32 bits of the id; put back the high bits from the latest id
                long reached = Widen(_markers[q * 2], next);
                long finished = Widen(_markers[q * 2 + 1], next);

                report.AppendLine($"  {(QueueType)q} queue:");
                report.AppendLine($"    Last reached:  #{reached} {CheckpointName(reached)}");
                report.AppendLine($"    Last finished: #{finished} {CheckpointName(finished)}");

                if (reached <= 0)
                    continue;

                if (reached == finished)
                {
                    report.AppendLine("    Everything up to the last reached checkpoint had finished: the fault came after it.");
                    continue;
                }

                // The work between the two was running: one of these was executing when the device was lost
                if (reached > finished && reached - finished <= 4096 && next - finished < MaxCheckpoints)
                {
                    report.AppendLine("    Running (after the last finished, up to the last reached):");
                    int listed = 0;
                    for (long id = finished + 1; id <= reached && listed < 64; id++)
                    {
                        if (_checkpointQueues[id % MaxCheckpoints] != q)
                            continue;

                        report.AppendLine($"      #{id}: {_checkpointNames[id % MaxCheckpoints]}");
                        listed++;
                    }
                }
            }
        }

        private static long Widen(uint marker, long latest)
        {
            if (marker == 0)
                return 0;

            long candidate = (latest & ~0xFFFFFFFFL) | marker;
            return candidate > latest ? candidate - 0x100000000L : candidate;
        }

        private void AppendNvCheckpoints(StringBuilder report)
        {
            VkQueue[] queues = _queues.Distinct().ToArray();
            for (int i = 0; i < queues.Length; i++)
            {
                uint count = 0;
                vkGetQueueCheckpointDataNV(queues[i], &count, null);

                report.AppendLine($"  Queue {i}: {count} reported");

                if (count == 0)
                    continue;

                // Heap array rather than stackalloc: the count comes from the driver and this runs once per queue (CA2014)
                VkCheckpointDataNV[] buffer = new VkCheckpointDataNV[count];
                for (uint c = 0; c < count; c++)
                    buffer[c] = new VkCheckpointDataNV();

                fixed (VkCheckpointDataNV* data = buffer)
                    vkGetQueueCheckpointDataNV(queues[i], &count, data);
                var checkpoints = buffer.AsSpan(0, (int)count);

                long lowest = long.MaxValue;
                long highest = 0;

                foreach (ref readonly var checkpoint in checkpoints)
                {
                    long id = (long)checkpoint.pCheckpointMarker;
                    report.AppendLine($"    #{id} at {checkpoint.stage}: {CheckpointName(id)}");

                    if (id > 0)
                    {
                        lowest = Math.Min(lowest, id);
                        highest = Math.Max(highest, id);
                    }
                }

                // Every checkpoint between the last one finished and the last one started, as one of those was
                // executing when the device was lost
                if (highest > lowest && highest - lowest <= 256 && _nextCheckpoint - lowest < MaxCheckpoints)
                {
                    report.AppendLine("    In flight:");
                    for (long id = lowest + 1; id < highest; id++)
                    {
                        report.AppendLine($"      #{id}: {_checkpointNames[id % MaxCheckpoints]}");
                    }
                }
            }
        }

        private void AppendDeviceFault(StringBuilder report)
        {
            if (!_hasDeviceFault)
            {
                report.AppendLine("  VK_EXT_device_fault is not supported.");
                return;
            }

            VkDeviceFaultCountsEXT counts = new VkDeviceFaultCountsEXT();
            VkResult result = vkGetDeviceFaultInfoEXT(_gd.Device, &counts, null);
            report.AppendLine($"  Query: {result}, {counts.addressInfoCount} addresses, {counts.vendorInfoCount} vendor records");

            VkDeviceFaultAddressInfoEXT* addresses = stackalloc VkDeviceFaultAddressInfoEXT[(int)counts.addressInfoCount];
            VkDeviceFaultVendorInfoEXT* vendor = stackalloc VkDeviceFaultVendorInfoEXT[(int)counts.vendorInfoCount];

            // The binary is only for the vendor's tools, and wasn't asked for
            counts.vendorBinarySize = 0;

            VkDeviceFaultInfoEXT info = new VkDeviceFaultInfoEXT
            {
                pAddressInfos = addresses,
                pVendorInfos = vendor
            };

            vkGetDeviceFaultInfoEXT(_gd.Device, &counts, &info);

            report.AppendLine($"  {Util.GetString((byte*)info.description)}");

            for (uint i = 0; i < counts.addressInfoCount; i++)
            {
                report.AppendLine($"  {addresses[i].addressType} at 0x{addresses[i].reportedAddress:X} (precision {addresses[i].addressPrecision})");
                _faultAddresses.Add((addresses[i].reportedAddress, Math.Max(1UL, addresses[i].addressPrecision)));
            }

            for (uint i = 0; i < counts.vendorInfoCount; i++)
            {
                report.AppendLine($"  {Util.GetString((byte*)vendor[i].description)}: code {vendor[i].vendorFaultCode}, data {vendor[i].vendorFaultData}");
            }
        }

        private static string Describe(Binding b, long frame)
        {
            string name = b.Name ?? "(unnamed)";
            string kind = b.Internal ? $"{b.Type}, driver internal" : b.Type.ToString();
            return $"{name} [{kind} 0x{b.Handle:X}] 0x{b.Address:X}-0x{b.Address + b.Size:X} ({b.Size / 1024} KiB), " +
                   $"{frame - b.Frame} frames ago";
        }

        private void AppendAddressLookup(StringBuilder report)
        {
            if (!_hasAddressBinding)
            {
                report.AppendLine("  VK_EXT_device_address_binding_report is not supported, so the address can't be matched to an object.");
                return;
            }

            if (_faultAddresses.Count == 0)
            {
                report.AppendLine($"  No fault address reported ({_bindReports} bindings recorded).");
                return;
            }

            long frame = _gd.FrameNumber;
            lock (_bindingLock)
            {
                report.AppendLine($"  {_live.Count} bound ranges, {_unboundCount} unbound so far, frame {frame}.");

                foreach (var (address, precision) in _faultAddresses)
                {
                    ulong start = address & ~(precision - 1);
                    ulong end = start + precision;
                    report.AppendLine($"  0x{start:X}-0x{end:X}:");

                    var live = _live.Values.Where(b => b.Address < end && b.Address + b.Size > start)
                        .OrderBy(b => b.Size).Take(8).ToList();
                    foreach (var b in live)
                        report.AppendLine($"    Bound: {Describe(b, frame)}");

                    // Newest first: the most likely culprit is something freed just before the fault
                    var unbound = new List<Binding>();
                    long count = Math.Min(_unboundCount, MaxUnbinds);
                    for (long i = 0; i < count && unbound.Count < 8; i++)
                    {
                        var b = _unbound[(_unboundCount - 1 - i) % MaxUnbinds];
                        if (b.Address < end && b.Address + b.Size > start)
                            unbound.Add(b);
                    }

                    foreach (var b in unbound)
                        report.AppendLine($"    Unbound: {Describe(b, frame)}");

                    if (live.Count == 0 && unbound.Count == 0)
                        report.AppendLine("    Nothing bound there now, nor among the recently unbound: a stale or corrupt address (e.g. a torn descriptor).");
                    else if (live.Count == 0)
                        report.AppendLine("    Only freed objects were there: a use after free.");
                }
            }
        }

        private void AppendDestroyed(StringBuilder report)
        {
            long frame = _gd.FrameNumber;
            lock (_destroyLock)
            {
                long count = Math.Min(_destroyedCount, 16);
                if (count == 0)
                {
                    report.AppendLine("  None.");
                    return;
                }

                for (long i = 0; i < count; i++)
                {
                    var d = _destroyed[(_destroyedCount - 1 - i) % MaxDestroys];
                    report.AppendLine($"  {d.Kind} {d.Name ?? "(unnamed)"} [0x{d.Handle:X}], {frame - d.Frame} frames ago");
                }
            }
        }

        private void AppendMemoryBudget(StringBuilder report)
        {
            if (!_hasMemoryBudget)
            {
                report.AppendLine("  VK_EXT_memory_budget is not supported.");
                return;
            }

            VkPhysicalDeviceMemoryBudgetPropertiesEXT budget = new VkPhysicalDeviceMemoryBudgetPropertiesEXT();
            VkPhysicalDeviceMemoryProperties2 properties = new VkPhysicalDeviceMemoryProperties2 { pNext = &budget };

            vkGetPhysicalDeviceMemoryProperties2(_gd.PhysicalDevice, &properties);

            for (uint i = 0; i < properties.memoryProperties.memoryHeapCount; i++)
            {
                VkMemoryHeap heap = properties.memoryProperties.memoryHeaps[(int)i];
                const float MiB = 1024 * 1024;

                report.AppendLine($"  Heap {i} ({heap.flags}): {budget.heapUsage[(int)i] / MiB:F0} MiB used, " +
                    $"{budget.heapBudget[(int)i] / MiB:F0} MiB budget, {heap.size / MiB:F0} MiB total");
            }
        }

        private static void AppendApplicationState(StringBuilder report)
        {
            Func<string> context = GraphicsDevice.DeviceLostContext;

            if (context == null)
            {
                report.AppendLine("  Nothing registered.");
                return;
            }

            // It may want a lock held by a thread that is stuck waiting on the GPU
            Task<string> state = Task.Run(context);
            report.AppendLine(state.Wait(1000) ? state.Result : "  Timed out.");
        }
    }
}

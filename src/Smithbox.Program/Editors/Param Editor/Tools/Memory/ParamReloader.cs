using Andre.Formats;
using Hexa.NET.ImGui;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Keybinds;
using StudioCore.Logger;
using StudioCore.Memory;
using StudioCore.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.ParamEditor;


public class ParamReloader
{
    public ParamEditorView View;
    public ProjectEntry Project;

    public ParamReloader(ParamEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        UpdateSelectedOffset();
    }

    // Set the game offset to the latest from the JSON so user's always use the latest offset,
    // which is what is expected.
    private void UpdateSelectedOffset()
    {
        var paramData = Project.Handler.ParamData;

        if (CFG.Current.ParamEditor.ParamReloader_Use_Latest_Offset)
        {
            if (paramData.ParamReloaderOffsets != null &&
                paramData.ParamReloaderOffsets.Groups != null)
            {
                var entries = paramData.ParamReloaderOffsets.Groups.Select(entry => entry.exeVersion).ToArray();

                CFG.Current.ParamEditor.ParamReloader_Current_Offsets = entries.Count() - 1;
            }
        }
    }

    private readonly List<ProjectType> _reloaderSupportedGames = new()
    {
        ProjectType.DS1,
        ProjectType.DS1R,
        ProjectType.DS2S,
        ProjectType.SDT,
        ProjectType.DS3,
        ProjectType.ER,
        ProjectType.NR,
        ProjectType.AC6
    };

    public bool ParamReloadSupported(ProjectType gameType)
    {
        return _reloaderSupportedGames.Contains(gameType);
    }

    public bool CanReloadMemoryParams(ParamBank bank)
    {
        if (ParamReloadSupported(Project.Descriptor.ProjectType))
        {
            return true;
        }
        return false;
    }

    public void ReloadMemoryParam(ParamBank bank, string paramName)
    {
        if (paramName != null)
        {
            ReloadMemoryParams(bank, new string[] { paramName });
        }
    }

    public void Display()
    {
        var windowWidth = ImGui.GetWindowWidth();

        // Param Reloader
        if (ParamReloadSupported(View.Project.Descriptor.ProjectType))
        {
            if (ToolSections.Header($"{LOC.Get("PARAM_Tools_Reloader_Header")}##reloaderHeader"))
            {
                ImGui.BeginChild("ParamReloaderSection", ImGuiChildFlags.Borders);

                GUI.WrappedText(LOC.Get("PARAM_Tools_Reloader_Hint"));

                GUI.Spacer();
                GUI.SimpleHeader(
                    LOC.Get("PARAM_Tools_Reloader_Header_Actions"),
                    LOC.Get("PARAM_Tools_Reloader_Header_Actions_TT"));

                var individualShortcut = InputManager.GetHint(KeybindID.ParamEditor_Reload_Selected_Param);
                var allShortcut = InputManager.GetHint(KeybindID.ParamEditor_Reload_All_Params);

                GUI.MultiButtonInput("reloaderActions",
                    "reloadCurrent", 
                    LOC.Get("PARAM_Tools_Reloader_Action_Reload_Individual"),
                    LOC.Get("PARAM_Tools_Reloader_Action_Reload_Individual_TT", individualShortcut),
                    ReloadCurrentParam,

                    "reloadAll",
                    LOC.Get("PARAM_Tools_Reloader_Action_Reload_All"),
                    LOC.Get("PARAM_Tools_Reloader_Action_Reload_All_TT", allShortcut), 
                    ReloadAllParams);

                ImGui.EndChild();
            }
        }
    }

    public void DisplayDropdown()
    {
        var individualShortcut = InputManager.GetHint(KeybindID.ParamEditor_Reload_Selected_Param);
        var allShortcut = InputManager.GetHint(KeybindID.ParamEditor_Reload_All_Params);

        if (ParamReloadSupported(Project.Descriptor.ProjectType))
        {
            if (ImGui.BeginMenu($"{LOC.Get("PARAM_Tools_Reloader_Header")}##reloaderMenuHeader"))
            {
                if (ImGui.MenuItem($"{LOC.Get("PARAM_Tools_Reloader_Action_Current_Param")}##currentParamAction"))
                {
                    ReloadCurrentParam();
                }
                GUI.Tooltip(LOC.Get("PARAM_Tools_Reloader_Action_Current_Param_TT", individualShortcut));
                
                if (ImGui.MenuItem($"{LOC.Get("PARAM_Tools_Reloader_Action_All_Params")}##allParamAction"))
                {
                    ReloadAllParams();
                }
                GUI.Tooltip(LOC.Get("PARAM_Tools_Reloader_Action_All_Params_TT", allShortcut));

                ImGui.EndMenu();
            }
        }
        else
        {
            ImGui.TextDisabled(LOC.Get("PARAM_Tools_Reloader_No_Actions"));
        }
    }


    public void ReloadMemoryParams(ParamBank bank, string[] paramNames)
    {
        TaskManager.LiveTask task = new(
            "paramEditor_reloadParamData",
            LOC.Get("SYS_Header"),
            LOC.Get("PARAM_Tools_Reloader_Task_Success"),
            LOC.Get("PARAM_Tools_Reloader_Task_Fail"),
            TaskManager.RequeueType.None,
            false,
            () =>
            {
                GameOffsetsEntry offsets = GetGameOffsets();
                if (offsets == null)
                {
                    return;
                }

                Process[] processArray = StudioCore.Platforms.PlatformServices.FindGameProcesses(offsets.exeName);
                if (!processArray.Any())
                {
                    processArray = StudioCore.Platforms.PlatformServices.FindGameProcesses(offsets.exeName.Replace(".exe", ""));
                }

                if (processArray.Any())
                {
                    SoulsMemoryHandler memoryHandler = new(View.Editor, processArray.First());

                    ReloadMemoryParamsThreads(bank, offsets, paramNames, memoryHandler);
                    memoryHandler.Terminate();
                }
                else
                {
                    Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Missing_Game"));
                }
            }
        );

        TaskManager.Run(task);
    }

    private void ReloadMemoryParamsThreads(ParamBank bank, GameOffsetsEntry offsets, string[] paramNames,
        SoulsMemoryHandler handler)
    {

        List<Task> tasks = new();

        // Per-map params of maps that are not loaded: reported once when reloading several params.
        var skippedMapParams = 0;
        string loadedMap = null;

        foreach (string param in paramNames)
        {
            bool paramFound = false;
            foreach (GameOffsetBaseEntry paramRepo in offsets.Bases)
            {
                if (!paramRepo.TryGetParamOffset(param, out int paramOffset, out uint? paramMapId))
                {
                    continue;
                }

                paramFound = true;

                try
                {
                    nint paramRepositoryPtr = handler.GetBaseAddress();
                    if (paramRepo.ParamBaseAobPattern != null)
                    {
                        // Key the cache by pattern: games with several bases (NR) have one AOB per base,
                        // and a shared key would return the first base's offset for all of them.
                        if (!handler.TryFindOffsetFromAOB($"ParamBase_{paramRepo.ParamBaseAobPattern}", paramRepo.ParamBaseAobPattern, paramRepo.ParamBaseAobRelativeOffsets, out int paramBase))
                        {
                            Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Missing_AOB", param));
                            continue;
                        }

                        paramRepositoryPtr += paramBase;
                    }
                    else
                    {
                        paramRepositoryPtr += paramRepo.ParamBaseOffset;
                    }

                    if (offsets.type is ProjectType.DS1 or ProjectType.DS1R && param == "ThrowParam")
                    {
                        // DS1 ThrowParam sits in a separate repository, whose pointer is stored after
                        // the main one: +0x10 in PTDE, +0x1E0 in DS1R (module+0x1C7E1E0, found by
                        // Claude/Tools/Ds1rThrowParamProbe on 1.3.1.0).
                        paramRepositoryPtr += offsets.type is ProjectType.DS1R ? 0x1E0 : 0x10;
                    }

                    // Per-map param: only write it into the game when its map is the loaded one.
                    if (paramMapId != null && paramRepo.MapIdOffset != null)
                    {
                        var mapObject = handler.GetOuterPtr(offsets.Is64Bit, paramRepositoryPtr, paramRepo);
                        uint loadedMapId = 0;
                        handler.ReadProcessMemory(mapObject + paramRepo.MapIdOffset.Value, ref loadedMapId);
                        loadedMap = GameOffsetBaseEntry.FormatMapId(loadedMapId);

                        if (loadedMapId != paramMapId.Value)
                        {
                            if (paramNames.Length > 1)
                                skippedMapParams++;
                            else
                                Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Map_Not_Loaded", param, loadedMap));
                            continue;
                        }
                    }

                    tasks.Add(new Task(() =>
                        WriteMemoryPARAM(offsets.type, offsets.Is64Bit, paramRepo, bank.Params[param], paramOffset, handler, paramRepositoryPtr)));
                }
                catch (Exception ex)
                {
                    Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Missing_Base_Address"), LogPriority.High, ex);
                }
            }

            if (!paramFound)
            {
                Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Missing_Param_Offset", param));
            }
        }

        if (skippedMapParams > 0)
        {
            Smithbox.Log(this, LOC.Get("PARAM_Tools_Reloader_Map_Params_Skipped", skippedMapParams, loadedMap));
        }

        foreach (Task task in tasks)
        {
            task.Start();
        }

        foreach (Task task in tasks)
        {
            task.Wait();
        }
    }

    private void WriteMemoryPARAM(ProjectType type, bool is64Bit, GameOffsetBaseEntry entry, Param param, int paramOffset,
        SoulsMemoryHandler memoryHandler, nint soloParamRepositoryPtr)
    {
        var BasePtr = memoryHandler.GetParamPtr(is64Bit, soloParamRepositoryPtr, entry, paramOffset);
        WriteMemoryPARAM(type, entry, param, BasePtr, memoryHandler);
    }

    private void WriteMemoryPARAM(ProjectType type, GameOffsetBaseEntry entry, Param param, nint BasePtr,
        SoulsMemoryHandler memoryHandler)
    {
        var BaseDataPtr = memoryHandler.GetToRowPtr(entry, BasePtr);
        var RowCount = memoryHandler.GetRowCount(type, entry, BasePtr);

        if (RowCount <= 0)
        {
            Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Invalid_Offset", param.ParamType));
            return;
        }

        nint DataSectionPtr;

        var RowId = 0;
        var rowPtr = 0;

        // Track how many times this ID has been defined for the purposes of handing dupe ID row names.
        Dictionary<int, Queue<Param.Row>> rowDictionary = GetRowQueueDictionary(param);

        for (var i = 0; i < RowCount; i++)
        {
            memoryHandler.ReadProcessMemory(BaseDataPtr, ref RowId);
            memoryHandler.ReadProcessMemory(BaseDataPtr + entry.rowPointerOffset, ref rowPtr);
            if (RowId < 0 || rowPtr < 0)
            {
                BaseDataPtr += entry.rowHeaderSize;
                continue;
            }

            DataSectionPtr = nint.Add(BasePtr, rowPtr);

            BaseDataPtr += entry.rowHeaderSize;

            if (rowDictionary.TryGetValue(RowId, out Queue<Param.Row> queue) && queue.TryDequeue(out Param.Row row))
            {
                WriteMemoryRow(row, DataSectionPtr, memoryHandler);
            }
            else
            {
                Smithbox.Log(this, LOC.Get("PARAM_Tools_Reloader_Missing_In_Editor", param.ParamType, RowId, i));
                return;
            }
        }
    }

    private void WriteMemoryRow(Param.Row row, nint RowDataSectionPtr, SoulsMemoryHandler memoryHandler)
    {
        var offset = 0;
        var bitFieldPos = 0;
        BitArray bits = null;

        foreach (Param.Column cell in row.Columns)
        {
            offset += WriteMemoryCell(row[cell], RowDataSectionPtr + offset, ref bitFieldPos, ref bits,
                memoryHandler);
        }
    }

    private int WriteMemoryCell(Param.Cell cell, nint CellDataPtr, ref int bitFieldPos, ref BitArray bits,
        SoulsMemoryHandler memoryHandler)
    {
        PARAMDEF.DefType displayType = cell.Def.DisplayType;
        // If this can be simplified, that would be ideal. Currently we have to reconcile DefType, a numerical size in bits, and the Type used for the bitField array
        if (cell.Def.BitSize != -1)
        {
            int bitSizeTotal;
            switch (displayType)
            {
                case PARAMDEF.DefType.u8:
                case PARAMDEF.DefType.s8:
                    bitSizeTotal = 8; break;
                case PARAMDEF.DefType.u16:
                case PARAMDEF.DefType.s16:
                    bitSizeTotal = 16; break;
                case PARAMDEF.DefType.u32:
                case PARAMDEF.DefType.s32:
                case PARAMDEF.DefType.b32:
                    bitSizeTotal = 32; break;
                //Only handle non-array dummy8 bitfields. Not that we should expect array bitfields.
                case PARAMDEF.DefType.dummy8:
                    bitSizeTotal = 8; break;
                default:
                    throw new Exception(LOC.Get("PARAM_Tools_Reloader_Missing_Bitfield_Type"));
            }
            if (bitFieldPos == 0)
            {
                bits = new BitArray(bitSizeTotal);
            }

            return WriteBitArray(cell, CellDataPtr, ref bitFieldPos, ref bits, memoryHandler, false);
        }
        else if (bits != null && bitFieldPos != 0)
        {
            var offset = WriteBitArray(null, CellDataPtr, ref bitFieldPos, ref bits, memoryHandler, true);
            return offset +
                   WriteMemoryCell(cell, CellDataPtr + offset, ref bitFieldPos, ref bits,
                       memoryHandler); //should recomplete current cell
        }

        if (displayType == PARAMDEF.DefType.f64)
        {
            var valueRead = 0.0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToDouble(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(double);
        }

        if (displayType == PARAMDEF.DefType.f32 || displayType == PARAMDEF.DefType.angle32)
        {
            var valueRead = 0f;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToSingle(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(float);
        }

        if (displayType == PARAMDEF.DefType.s32 || displayType == PARAMDEF.DefType.b32)
        {
            var valueRead = 0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToInt32(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(int);
        }

        if (displayType == PARAMDEF.DefType.s16)
        {
            short valueRead = 0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToInt16(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(short);
        }

        if (displayType == PARAMDEF.DefType.s8)
        {
            sbyte valueRead = 0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToSByte(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(sbyte);
        }

        if (displayType == PARAMDEF.DefType.u32)
        {
            uint valueRead = 0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToUInt32(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(uint);
        }

        if (displayType == PARAMDEF.DefType.u16)
        {
            ushort valueRead = 0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToUInt16(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(ushort);
        }

        if (displayType == PARAMDEF.DefType.u8)
        {
            byte valueRead = 0;
            memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);

            var value = Convert.ToByte(cell.Value);
            if (valueRead != value)
            {
                memoryHandler.WriteProcessMemory(CellDataPtr, ref value);
            }

            return sizeof(byte);
        }

        if (displayType == PARAMDEF.DefType.dummy8 || displayType == PARAMDEF.DefType.fixstr ||
            displayType == PARAMDEF.DefType.fixstrW)
        {
            //We don't handle dummy8[] or strings in reloader
            return cell.Def.ArrayLength * (displayType == PARAMDEF.DefType.fixstrW ? 2 : 1);
        }

        throw new Exception(LOC.Get("PARAM_Tools_Reloader_Missing_Field_Type"));
    }

    private int WriteBitArray(Param.Cell? cell, nint CellDataPtr, ref int bitFieldPos, ref BitArray bits,
        SoulsMemoryHandler memoryHandler, bool flushBits)
    {
        if (!flushBits)
        {
            if (cell == null)
            {
                throw new ArgumentException("A cell is required unless flushing bits.", nameof(cell));
            }

            // The value is boxed as its own type (byte, sbyte, short, ...): an unboxing cast such as
            // (byte)(object)sbyte throws, so convert it, then use its two's complement bits. Only the
            // field's BitSize bits are copied below, so a negative value (s8 x:2 = -1) writes 0b11.
            var raw = unchecked((ulong)Convert.ToInt64(cell.Value.Value)) << bitFieldPos;

            BitArray cellValueBitArray = null;
            if (bits.Count == 8)
            {
                cellValueBitArray = new BitArray(new[] { (byte)raw });
            }
            else if (bits.Count == 16)
            {
                cellValueBitArray = new BitArray(BitConverter.GetBytes((ushort)raw));
            }
            else if (bits.Count == 32)
            {
                cellValueBitArray = new BitArray(BitConverter.GetBytes((uint)raw));
            }
            else
            {
                throw new Exception(LOC.Get("PARAM_Tools_Reloader_Unknown_Bitfield_Length"));
            }

            for (var i = 0; i < cell.Value.Def.BitSize; i++)
            {
                bits.Set(bitFieldPos, cellValueBitArray[bitFieldPos]);
                bitFieldPos++;
            }
        }

        if (bitFieldPos == bits.Count || flushBits)
        {
            var bitField = new byte[bits.Count / 8];
            bits.CopyTo(bitField, 0);
            // Compare with the storage unit at its own width (it used to read one byte for all widths)
            if (bits.Count == 8)
            {
                byte valueRead = 0;
                memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);
                var bitbuffer = bitField[0];
                if (valueRead != bitbuffer)
                {
                    memoryHandler.WriteProcessMemory(CellDataPtr, ref bitbuffer);
                }
            }
            else if (bits.Count == 16)
            {
                ushort valueRead = 0;
                memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);
                var bitbuffer = BitConverter.ToUInt16(bitField, 0);
                if (valueRead != bitbuffer)
                {
                    memoryHandler.WriteProcessMemory(CellDataPtr, ref bitbuffer);
                }
            }
            else if (bits.Count == 32)
            {
                uint valueRead = 0;
                memoryHandler.ReadProcessMemory(CellDataPtr, ref valueRead);
                var bitbuffer = BitConverter.ToUInt32(bitField, 0);
                if (valueRead != bitbuffer)
                {
                    memoryHandler.WriteProcessMemory(CellDataPtr, ref bitbuffer);
                }
            }
            else
            {
                throw new Exception(LOC.Get("PARAM_Tools_Reloader_Unknown_Bitfield_Length"));
            }

            var advance = bits.Count / 8;
            bitFieldPos = 0;
            bits = null;
            return advance;
        }

        return 0;
    }

    public GameOffsetsEntry GetGameOffsets()
    {
        ProjectType game = Project.Descriptor.ProjectType;
        if (!GameOffsetsEntry.GameOffsetBank.ContainsKey(game))
        {
            try
            {
                GameOffsetsEntry.GameOffsetBank.Add(game, new GameOffsetsEntry(Project));
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Failed_Game_Offset_Creation"),
                    LogPriority.High, e);
                return null;
            }
        }

        return GameOffsetsEntry.GameOffsetBank[game];
    }

    public List<string> GetReloadableParams()
    {
        GameOffsetsEntry offs = GetGameOffsets();
        if (offs == null)
        {
            return new List<string>();
        }

        List<string> reloadableParams = new();

        foreach (var entry in offs.Bases)
        {
            var curParamList = entry.paramOffsets.Keys.ToList();
            foreach (var t in curParamList)
            {
                reloadableParams.Add(t);
            }
        }

        return reloadableParams;
    }

    /// <summary>
    /// Returns dictionary of Row ID keys corresponding with Queue of rows, for the purpose of handling duplicate row IDs.
    /// </summary>
    private Dictionary<int, Queue<Param.Row>> GetRowQueueDictionary(Param param)
    {
        Dictionary<int, Queue<Param.Row>> rows = new();

        foreach (var row in param.Rows)
        {
            rows.TryAdd(row.ID, new());
            rows[row.ID].Enqueue(row);
        }

        return rows;
    }

    public void ReloadCurrentParam()
    {
        var activeView = Project.Handler.ParamEditor.ViewHandler.ActiveView;

        var canHotReload = CanReloadMemoryParams(activeView.GetPrimaryBank());
        if (canHotReload)
        {
            if (activeView.Selection.GetActiveParam() != null)
            {
                ReloadMemoryParam(
                    activeView.GetPrimaryBank(),
                    activeView.Selection.GetActiveParam());
            }
            else
            {
                Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_No_Param_Selected"));
            }
        }
        else
        {
            Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Cannot_Reload"));
        }
    }
    public void ReloadAllParams()
    {
        var activeView = Project.Handler.ParamEditor.ViewHandler.ActiveView;

        var canHotReload = CanReloadMemoryParams(activeView.GetPrimaryBank());
        if (canHotReload)
        {
            var bank = activeView.GetPrimaryBank();

            // Only params with an offset entry: the rest (far model params, params outside the
            // mapped repositories) would each log a missing-offset error. Reloading one of them
            // individually still reports it.
            // Per-map params (DS2S) match by prefix; the ones of maps that are not loaded are skipped at write time.
            var offsets = GetGameOffsets();
            bool Reloadable(string name) => offsets != null && offsets.Bases.Any(b => b.TryGetParamOffset(name, out _, out _));

            ReloadMemoryParams(
                bank,
                bank.Params.Keys
                    .Where(e => !bank.FarModelParams.ContainsKey(e) && Reloadable(e)).ToArray());
        }
        else
        {
            Smithbox.LogError(this, LOC.Get("PARAM_Tools_Reloader_Cannot_Reload"));
        }
    }
}

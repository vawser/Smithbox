using LuaDecompilerCore;
using SoulsFormats;
using StudioCore.Editors.LuaEditor;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using LuaReader = LuaDecompilerCore.Utilities.BinaryReaderEx;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// A character action script (action/script/*.hks) as text, with where each string literal is, which function each
/// line is in, and where each function is defined. Compiled scripts (every vanilla ER, NR and DS3 one but two) are
/// decompiled with the vendored HksDecompiler; source text (modded scripts, DS3 enemycommon.hks) is read as it is.
/// See Claude/Documentation/Behavior.md (Havok behavior views).
/// </summary>
public class HavokScript
{
    public string Path { get; init; }

    /// <summary>The file name, e.g. c0000.hks</summary>
    public string Name { get; init; }

    /// <summary>Read from the project's copy (else the game's); set once saved to the project</summary>
    public bool FromProject { get; set; }

    /// <summary>Source text in the file (else decompiled bytecode)</summary>
    public bool IsText { get; private set; }

    /// <summary>The env/act IDs were named (HavokScriptAnnotations)</summary>
    public bool IsAnnotated { get; private set; }

    public volatile bool IsReady;
    public string Error { get; private set; }

    public string[] Lines { get; private set; } = Array.Empty<string>();

    /// <summary>The text as it is now (the lines joined)</summary>
    public string Text { get; private set; } = "";

    /// <summary>Counts text changes, so views showing the text know to read it again</summary>
    public int Revision { get; private set; }

    /// <summary>The text differs from the one read or last saved</summary>
    public bool IsDirty => IsReady && Error == null && Text != SavedText;

    /// <summary>
    /// The decompiler couldn't place part of the bytecode: the text is missing code the game runs, so saving it would
    /// drop that code
    /// </summary>
    public bool IsDecompileIncomplete { get; private set; }

    // The text as read or last saved; how the file was stored, so a save writes it back the same way
    private string SavedText = "";
    private DCX.Type Compression = DCX.Type.None;
    private bool UsesCrlf;

    /// <summary>The functions defined, in order, with their line (0-based)</summary>
    public List<(string Name, int Line)> Functions { get; } = new();

    private readonly Dictionary<string, List<int>> Literals = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> Definitions = new(StringComparer.Ordinal);
    private int[] LineFunction = Array.Empty<int>();

    private static readonly Regex LiteralRegex = new(@"""((?:[^""\\]|\\.)*)""|'((?:[^'\\]|\\.)*)'", RegexOptions.Compiled);
    private static readonly Regex DefinitionRegex = new(@"^(\s*)(?:local\s+)?function\s+([A-Za-z_][\w\.:]*)\s*\(|^(\s*)([A-Za-z_][\w\.]*)\s*=\s*function\s*\(", RegexOptions.Compiled);

    /// <summary>The lines (0-based) holding this string as a literal</summary>
    public IReadOnlyList<int> LinesOf(string literal)
        => Literals.TryGetValue(literal, out var lines) ? lines : Array.Empty<int>();

    public bool Names(string literal) => Literals.ContainsKey(literal);

    public IEnumerable<string> LiteralNames => Literals.Keys;

    /// <summary>The line (0-based) a function is defined on, or -1</summary>
    public int DefinitionOf(string function) => Definitions.TryGetValue(function, out var line) ? line : -1;

    /// <summary>The top-level function a line is in, or null</summary>
    public string FunctionAt(int line)
    {
        if (line < 0 || line >= LineFunction.Length || LineFunction[line] < 0)
            return null;

        return Functions[LineFunction[line]].Name;
    }

    /// <summary>Reads and indexes the script (off the UI thread)</summary>
    public void Load(byte[] data, HavokScriptAnnotations annotations = null)
    {
        try
        {
            if (DCX.Is(data))
            {
                data = DCX.Decompress(data, out var compression);
                Compression = compression;
            }

            string text;

            if (LuaDecompile.IsBytecode(data))
            {
                var lua = new LuaFile(new LuaReader(false, new MemoryStream(data)));
                var main = new LuaDecompilerCore.IR.Function(lua.MainFunction.FunctionId);
                var result = new LuaDecompiler(new DecompilationOptions { CatchPassExceptions = true })
                    .DecompileLuaFunction(new LuaDecompilerCore.LanguageDecompilers.HksDecompiler(), main, lua.MainFunction);

                if (result.DecompiledSource == null)
                    throw new InvalidOperationException(result.ErrorMessage ?? LOC.Get("HAVOK_Script_Decompile_Failed"));

                text = result.DecompiledSource.Replace("\r\n", "\n");
                IsDecompileIncomplete = LuaDecompile.IsIncomplete(text);

                if (annotations != null)
                {
                    var annotated = annotations.Apply(text);
                    IsAnnotated = !ReferenceEquals(annotated, text);
                    text = annotated;
                }
            }
            else
            {
                IsText = true;
                text = LuaLexer.ShiftJis.GetString(data);
                UsesCrlf = text.Contains("\r\n", StringComparison.Ordinal);
            }

            text = text.Replace("\r\n", "\n");
            Index(text.Split('\n'));
            Text = SavedText = text;
        }
        catch (Exception e)
        {
            Error = e.Message;
        }

        IsReady = true;
    }

    /// <summary>Replaces the text (from the Script window's edit box), indexing it again; nothing if it's unchanged</summary>
    public void Commit(string text)
    {
        if (!IsReady || Error != null)
            return;

        text = text.Replace("\r\n", "\n");

        if (text == Text)
            return;

        Index(text.Split('\n'));
        Text = text;
        Revision++;
    }

    /// <summary>Back to the text as read or last saved</summary>
    public void Revert() => Commit(SavedText);

    /// <summary>Why the text can't be saved, or null</summary>
    public string SaveProblem()
    {
        if (!IsReady)
            return LOC.Get("HAVOK_Script_Loading", Name);

        if (Error != null)
            return Error;

        // The edit kept the decompiler's warning: the text is still missing code
        if (IsDecompileIncomplete && LuaDecompile.IsIncomplete(Text))
            return LOC.Get("HAVOK_Script_Save_Incomplete", Name);

        if (LuaLexer.FindUnencodable(Text) is { } bad)
            return LOC.Get("HAVOK_Script_Save_Unencodable", Name, bad.Line, bad.Column, bad.Char);

        return null;
    }

    /// <summary>The file's bytes for the text: source text, stored as the file was (line endings, compression)</summary>
    public byte[] ToBytes()
    {
        var text = UsesCrlf ? Text.Replace("\n", "\r\n") : Text;
        var bytes = LuaLexer.ShiftJis.GetBytes(text);

        return Compression == DCX.Type.None ? bytes : DCX.Compress(bytes, Compression);
    }

    /// <summary>Written to the project: the text is now the saved one, and source text</summary>
    public void MarkSaved()
    {
        SavedText = Text;
        IsText = true;
        FromProject = true;
        Revision++;
    }

    private void Index(string[] lines)
    {
        Functions.Clear();
        Literals.Clear();
        Definitions.Clear();

        var lineFunction = new int[lines.Length];
        var current = -1;

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var definition = DefinitionRegex.Match(line);

            if (definition.Success)
            {
                var indent = definition.Groups[1].Success ? definition.Groups[1].Value : definition.Groups[3].Value;
                var name = definition.Groups[2].Success ? definition.Groups[2].Value : definition.Groups[4].Value;

                Functions.Add((name, i));
                Definitions.TryAdd(name, i);

                // The enclosing function of a line: the last one defined at the top level (the decompiler puts every
                // function there)
                if (indent.Length == 0)
                    current = Functions.Count - 1;
            }

            lineFunction[i] = current;

            if (line.IndexOf('"') < 0 && line.IndexOf('\'') < 0)
                continue;

            foreach (Match m in LiteralRegex.Matches(line))
            {
                var value = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;

                if (!Literals.TryGetValue(value, out var at))
                    Literals[value] = at = new List<int>(1);

                if (at.Count == 0 || at[^1] != i)
                    at.Add(i);
            }
        }

        LineFunction = lineFunction;
        Lines = lines;
    }
}

/// <summary>
/// One line of a script that names something: the script, the line (0-based), its function, and the line's text
/// </summary>
public record HavokScriptMention(HavokScript Script, int Line, string Function, string Text);

/// <summary>
/// The action scripts paired with behavior files, read and indexed in the background once per session (Reload reads
/// them again). A behavior file X.hkx pairs with X.hks (the shared c9997.hkx with c9997.hks) and with its character's
/// own scripts (cXXXX.hks, cXXXX_*.hks: the player's c0000.hks and c0000_talk.hks); BehaviorSurvey hkssurvey.
/// </summary>
public class HavokScriptIndex
{
    private readonly ProjectEntry Project;

    private readonly ConcurrentDictionary<string, HavokScript> Scripts = new(StringComparer.OrdinalIgnoreCase);

    // The pairing of the last behavior file asked for (the views ask several times a frame)
    private (FileDictionaryEntry Binder, string File, List<HavokScript> Scripts) LastPairing;

    /// <summary>Counts scripts finishing their load, so callers can rebuild what they work out from them</summary>
    public int Version => Volatile.Read(ref VersionCount);
    private int VersionCount;

    public HavokScriptIndex(ProjectEntry project)
    {
        Project = project;
    }

    /// <summary>
    /// Forget every script, so they're read again (after editing them outside Smithbox); a script with unsaved edits
    /// is kept as it is
    /// </summary>
    public void Reload()
    {
        foreach (var (path, script) in Scripts)
        {
            if (!script.IsDirty)
                Scripts.TryRemove(path, out _);
        }

        LastPairing = default;
        Interlocked.Increment(ref VersionCount);
    }

    /// <summary>A script's text was edited: callers rebuild what they work out from the scripts</summary>
    public void Changed() => Interlocked.Increment(ref VersionCount);

    /// <summary>The scripts with unsaved edits</summary>
    public List<HavokScript> Unsaved() => Scripts.Values.Where(s => s.IsDirty).OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// Writes the scripts' text to the project (as source text). A script that can't be saved is logged and left
    /// unsaved. Returns whether anything was written.
    /// </summary>
    public bool Save(IEnumerable<HavokScript> scripts)
    {
        var any = false;

        foreach (var script in scripts.Where(s => s.IsDirty).ToList())
        {
            var problem = script.SaveProblem();

            if (problem != null)
            {
                Smithbox.LogError(this, LOC.Get("HAVOK_Script_Save_Refused", script.Name, problem));
                continue;
            }

            try
            {
                Project.VFS.ProjectFS.WriteFile(script.Path, script.ToBytes());
                script.MarkSaved();
                any = true;

                Smithbox.Log(this, LOC.Get("HAVOK_Script_Saved", script.Name));
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("HAVOK_Script_Save_Failed", script.Name), e);
            }
        }

        if (any)
            Changed();

        return any;
    }

    /// <summary>
    /// The scripts paired with a behavior file, starting the load of any not read yet
    /// </summary>
    public List<HavokScript> ScriptsFor(FileDictionaryEntry binder, string behaviorPath)
    {
        var result = new List<HavokScript>();

        if (binder == null || behaviorPath == null)
            return result;

        if (ReferenceEquals(LastPairing.Binder, binder) && LastPairing.File == behaviorPath && LastPairing.Scripts != null)
            return LastPairing.Scripts;

        var character = binder.Filename ?? "";
        var behavior = System.IO.Path.GetFileName(behaviorPath.Replace('\\', '/')).Split('.')[0];

        foreach (var entry in Project.Locator.HavokScriptFiles.Entries)
        {
            var name = (entry.Filename ?? "").Split('.')[0];

            var paired = name.Equals(behavior, StringComparison.OrdinalIgnoreCase)
                || name.Equals(character, StringComparison.OrdinalIgnoreCase)
                || name.StartsWith(character + "_", StringComparison.OrdinalIgnoreCase);

            if (paired)
                result.Add(Get(entry));
        }

        // The character's own script first, then the shared one, then the rest (c0000_talk)
        result = result
            .OrderBy(s => System.IO.Path.GetFileNameWithoutExtension(s.Name).Equals(character, StringComparison.OrdinalIgnoreCase) ? 0
                : System.IO.Path.GetFileNameWithoutExtension(s.Name).Equals(behavior, StringComparison.OrdinalIgnoreCase) ? 1 : 2)
            .ThenBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        LastPairing = (binder, behaviorPath, result);
        return result;
    }

    private HavokScript Get(FileDictionaryEntry entry)
    {
        return Scripts.GetOrAdd(entry.Path, path =>
        {
            var script = new HavokScript
            {
                Path = path,
                Name = System.IO.Path.GetFileName(path.Replace('\\', '/')),
                FromProject = Project.VFS.ProjectFS.FileExists(path)
            };

            Task.Run(() =>
            {
                try
                {
                    var data = Project.VFS.FS.ReadFile(path);

                    if (data == null)
                        throw new FileNotFoundException(path);

                    var annotations = CFG.Current.BehaviorEditor.BehaviorEditor_Script_Annotate
                        ? HavokScriptAnnotations.For(Project.Descriptor.ProjectType)
                        : null;

                    script.Load(data.Value.ToArray(), annotations);
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("HAVOK_Script_Read_Failed", path), e);
                    script.IsReady = true;
                }

                Interlocked.Increment(ref VersionCount);
            });

            return script;
        });
    }

    /// <summary>
    /// Every line of the scripts that names the string as a literal
    /// </summary>
    public static List<HavokScriptMention> FindMentions(IEnumerable<HavokScript> scripts, string literal, int max = 200)
    {
        var result = new List<HavokScriptMention>();

        foreach (var script in scripts)
        {
            if (!script.IsReady)
                continue;

            foreach (var line in script.LinesOf(literal))
            {
                result.Add(new(script, line, script.FunctionAt(line), script.Lines[line].Trim()));

                if (result.Count >= max)
                    return result;
            }
        }

        return result;
    }

    /// <summary>Whether every script is read</summary>
    public static bool AllReady(IEnumerable<HavokScript> scripts) => scripts.All(s => s.IsReady);
}

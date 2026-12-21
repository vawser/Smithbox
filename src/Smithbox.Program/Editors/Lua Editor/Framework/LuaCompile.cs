using LuaCompiler.Compilers;
using System.Runtime.InteropServices;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// A script's text as Lua 5.0 bytecode, the form the games ship their scripts in (LuaCompiler, vendored in
/// src/DSLuaDecompiler, with the Lua 5.0.2 library: Windows x64 only).
/// </summary>
public static class LuaCompile
{
    /// <summary>Whether this system can compile: the Lua library is only built for Windows x64</summary>
    public static bool IsAvailable =>
        OperatingSystem.IsWindows() && RuntimeInformation.ProcessArchitecture == Architecture.X64;

    /// <summary>
    /// The text compiled, with its line numbers and local names; throws <see cref="LuaCompiler.CompileException"/>
    /// with Lua's own message if it can't be
    /// </summary>
    public static byte[] ToBytecode(string text, string entryName) =>
        new Lua50Compiler().CompileSource(EscapeTrailBytes(text), LuaLexer.ShiftJis, "@" + entryName);

    /// <summary>
    /// Some Shift-JIS characters (表, ソ, 能, ...) end with the byte of a backslash, which Lua reads as the start of an escape:
    /// it would drop the byte, or run past the end of the string. In quoted strings that byte is doubled, so the
    /// compiled string holds the character as written.
    /// </summary>
    private static string EscapeTrailBytes(string text)
    {
        System.Text.StringBuilder escaped = null;
        var copied = 0;
        var bytes = new byte[2];

        foreach (var token in LuaLexer.Tokenize(text, null))
        {
            // [[long strings]] have no escapes
            if (token.Kind != LuaTokenKind.String || text[token.Start] == '[')
                continue;

            for (var i = token.Start; i < token.Start + token.Length; i++)
            {
                if (text[i] <= 0x7F || LuaLexer.ShiftJis.GetBytes(text, i, 1, bytes, 0) != 2 || bytes[1] != (byte)'\\')
                    continue;

                escaped ??= new System.Text.StringBuilder(text.Length + 16);
                escaped.Append(text, copied, i + 1 - copied).Append('\\');
                copied = i + 1;
            }
        }

        return escaped == null ? text : escaped.Append(text, copied, text.Length - copied).ToString();
    }

    /// <summary>
    /// Whether bytecode can be opened again as complete text. The decompiler can't place some code (see
    /// <see cref="LuaDecompile.IsIncomplete"/>); a script saved in that form could no longer be edited.
    /// </summary>
    public static bool CanReopen(byte[] bytecode)
    {
        try
        {
            var text = LuaDecompile.ToText(bytecode, false);
            return !LuaDecompile.IsIncomplete(text) && LuaParser.Parse(text).IsValid;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

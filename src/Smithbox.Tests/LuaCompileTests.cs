using StudioCore.Editors.LuaEditor;

namespace SmithboxTests;

/// <summary>The Lua Editor's Compile on Save: text to Lua 5.0 bytecode and back (Windows x64 only)</summary>
public class LuaCompileTests
{
    [Fact]
    public void CompiledScriptReopens()
    {
        if (!LuaCompile.IsAvailable)
            return;

        var bytes = LuaCompile.ToBytecode("function Test_Activate(ai, goal)\n    goal:AddSubGoal(1, 2)\nend\nTEST_ID = 430000\n", "430000_battle.lua");

        Assert.True(LuaDecompile.IsBytecode(bytes));
        Assert.True(LuaCompile.CanReopen(bytes));
        Assert.Equal(["Test_Activate", "TEST_ID"], LuaDecompile.BytecodeGlobals(bytes));
        Assert.Contains("AddSubGoal(1, 2)", LuaDecompile.ToText(bytes, false));
    }

    // 表, ソ and 能 end with the byte of a backslash in Shift-JIS
    [Theory]
    [InlineData("表")]
    [InlineData("ソース能力")]
    [InlineData("前\\n後")]
    public void JapaneseStringsAreKept(string value)
    {
        if (!LuaCompile.IsAvailable)
            return;

        var bytes = LuaCompile.ToBytecode($"-- 表\nx = \"{value}\"\ny = [[表]]\n", "test.lua");
        var file = new LuaDecompilerCore.LuaFile(new LuaDecompilerCore.Utilities.BinaryReaderEx(false, new MemoryStream(bytes)));
        var strings = file.MainFunction.Constants.Select(c => c.StringValue).ToList();

        Assert.Contains(value.Replace("\\n", "\n"), strings);
        Assert.Contains("表", strings);
    }

    [Fact]
    public void ErrorGivesTheLine()
    {
        if (!LuaCompile.IsAvailable)
            return;

        var e = Assert.Throws<LuaCompiler.CompileException>(() => LuaCompile.ToBytecode("x = 1\ny = = 2\n", "bad.lua"));
        Assert.StartsWith("bad.lua:2:", e.Message);
    }
}

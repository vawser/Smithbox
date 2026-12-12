using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StudioCore.Editors.ParamEditor;

public class VarSearchEngine : SearchEngine<bool, string>
{
    public ParamEditorView CurrentView;
    public VarSearchEngine(ParamEditorView curView)
    {
        CurrentView = curView;

        Setup();
    }

    internal void Setup()
    {
        unpacker = dummy =>
        {
            return MassParamEdit.massEditVars.Keys.ToList();
        };

        filterList.Add("vars", newCmd(new[] { 
            LOC.Get("PARAM_VSE_Vars_Hint")},
            LOC.Get("PARAM_VSE_Vars_TT"), (args, lenient) =>
            {
                if (args[0].StartsWith('$'))
                {
                    args[0] = args[0].Substring(1);
                }

                Regex rx = lenient ? SearchRegex.Create(args[0], RegexOptions.IgnoreCase) : SearchRegex.Create($@"^{args[0]}$");
                return noContext(name => rx.IsMatch(name));
            }));
    }
}

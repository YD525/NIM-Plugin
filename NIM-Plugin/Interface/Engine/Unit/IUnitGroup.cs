using System.Collections.Generic;
using NIM_Plugin.Engine.Unit;

namespace NIM_Plugin.Interface.Engine.Unit
{
    public interface I_NeedConfirm
    {
        string Id { get; set; }
        string Result { get; set; }
    }
    public interface I_ConfirmPasser
    {
        List<I_BaseUnit> Units { get; }
        List<I_NeedConfirm> NeedConfirms { get; }

        bool Empty { get; set; }

        string GenContent(ref bool CanTrans, bool IsLink, bool ShowTranslated);
        bool TryPass(ref List<I_BaseUnit> NotPassUnits, ref List<I_BaseUnit> PassUnits, bool IsDeepL);

        I_ConfirmPasser AnalysisContent(string Content);
    }


}

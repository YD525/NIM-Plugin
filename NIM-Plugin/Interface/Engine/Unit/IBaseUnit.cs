
using NIM_Plugin.Interface.Events;

namespace NIM_Plugin.Engine.Unit
{
    public interface I_BaseUnitA
    {
        int FileUniqueKey { get; set; }
        double Score { get; set; }
        string Key { get; set; }
        string Type { get; set; }
        string Original { get; set; }
        string Translated { get; set; }
        string Emotion { get; set; }
        bool Head { get; set; }
        double TempSim { get; set; }
        bool IsFilled { get; set; }

        string GetRealOriginal();

        //UnitContext<I_BaseUnit> ApplyStateChange(string TranslatorID, UnitTranslationState State);

        void ReSet();

        I_BaseUnitA Clone();
        I_UnitEvent<I_BaseUnitA> ApplyStateChange(string TranslatorID, UnitTranslationState State);
    }
}

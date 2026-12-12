
using System;
using NIM_Plugin.Engine.Unit;

namespace NIM_Plugin.Interface.Events
{
    public enum UnitTranslationState
    {
        None = 0,
        Created = 1,
        Preparing = 3,
        Skipped = 5,
        GeneratePlaceholder = 6,
        Translating = 7,
        Completed = 8,
        Queued = 9,
        Failed = 10
    }

    public interface I_Signal
    {
        int Sign { get; set; }
        int Index { get; set; }
    }

    public interface I_UnitEvent<T>
    {
        T Data { get; set; }
        string Key { get; set; }
        I_Signal ControlSignal { get; set; }
    }

    public interface I_GroupEvents
    {
        void AddSign(string Key, I_Signal Item);
        bool CanDo(int Signal);
        bool CanDo(int Signal, ref int Index);
    }

    public interface I_EngineEventProvider<T>
    {

        Action<int, object> SetDataCall { get; set; }

        //strig I_BaseUnit UnitTranslationState I_UnitEvent<T>
        Func<string,object,string,object> SetBaseUnitStateChangedCallback { get; set; }

        Action<string, string> SetBookTranslateCallback { get; set; }
    }
}

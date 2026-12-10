using System;
using NIM_Plugin.Link;

namespace NIM_Plugin.Translate
{

    public interface I_P_String : IEquatable<I_P_String>
    {
        string String { get; }
        uint Type { get; }
        string RangeID { get; }

        bool Equals(object obj);

        int GetHashCode();
    }

    public interface I_LanguageProvider
    {
        string Name { get; }
        void Set(string Name);
    }
    
    public interface I_TranslatorProvider
    {
        string ID { get; }

        string GetFrom();
        bool SetFrom(string LanguageName);

        string GetTo();
        bool SetTo(string LanguageName);

        I_LinkProvider<string, I_P_String> GetLink();

        string CustomAIParam { get; set; }
    }
}

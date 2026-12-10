using System;
using NIM_Plugin.Link;

namespace NIM_Plugin.Translate
{
    public interface I_P_Language
    {
        string Code { get; set; }
        string Name { get; set; }

        bool IsSpaceDelimitedLanguage();
        bool IsNoSpaceLanguage();

        bool Equals(object Obj);
        int GetHashCode();
        string ToString();
    }
    public interface I_P_String : IEquatable<I_P_String>
    {
        string String { get; }
        uint Type { get; }
        string RangeID { get; }
    }

    public interface I_Translator
    {
        I_P_Language From {get; set;}
        I_P_Language To {get; set; }

        I_LinkProvider<string, I_P_String> GetLink();
    }
}

using NIM_Plugin.Link;

namespace NIM_Plugin.Translate
{  
    public interface I_LanguageProvider
    {
        string Name { get; }
        void Set(string Name);
    }
    public interface I_Translator
    {
        I_LanguageProvider From {get; set;}
        I_LanguageProvider To {get; set; }

        I_LinkProvider<string, string> GetLink();
    }
}

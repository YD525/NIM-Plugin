
using NIM_Plugin;
using NIM_Plugin.Core;
using ScriptVariantMap.ADO;

namespace ScriptVariantMap
{
    [PluginName("Script Variant Map")]
    [PluginAuthor("YD525")]
    [PluginDescription("Provides script variant mapping and text conversion support for different writing systems, currently supporting Simplified Chinese and Traditional Chinese.")]
    [OpenSourceUrl("https://github.com/YD525/NIM-Plugin/tree/main/ScriptVariantMap")]
    [PluginTags(PluginTag.Utility,PluginTag.Language)]
    [PluginVersion(1.0f)]
    [PluginEnabled(true)]
    public class VariantMapper : I_Plugin
    {
       
        public VariantMapper()
        {
            
        }

        public void Init(Engine_Method Method, ref object[] ParamsRef)
        {
            switch (Method)
            {
                case Engine_Method.InitDatabase:
                    {
                        ParamsRef = new object[1];
                        ParamsRef[0] = SQLiteHelper.Instance;
                    }
                break;
            }
        }

        public void HandleEvent(Engine_Method Method, ref object[] ParamsRef)
        { 
        
        }
    }
}

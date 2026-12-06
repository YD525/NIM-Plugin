using System.Collections.Generic;
using System;
using NIM_Plugin.Core;
using NIM_Plugin;
using NIM_LegacyNodePack.Nodes;

namespace NIM_LegacyNodePack
{
    [PluginName("Legacy Node Pack")]
    [PluginAuthor("YD525")]
    [PluginDescription("A node extension pack that integrates traditional machine translation services, giving users additional translation options beyond AI-based translation. Because NIM is optimized specifically for AI translation, using traditional services is not recommended, and their stability cannot be guaranteed.")]
    [OpenSourceUrl("https://github.com/YD525/NIM-Plugin/tree/main/NIM-LegacyNodePack")]
    [PluginTags(PluginTag.Node)]
    [PluginVersion(1.0f)]
    [PluginEnabled(false)]
    public class LegacyNodePack : I_Plugin
    {
        public void Init(Engine_Method Method, ref object[] ParamsRef)
        {
            if (Method == Engine_Method.LoadNodes)
            {
                ParamsRef = new object[3];

                ParamsRef[0] = new List<Type>();

                ParamsRef[1] = new List<Type>();

                ParamsRef[2] = new List<Type>()
                {
                     typeof(MicrosoftApi),
                     typeof(GoogleApi),
                     typeof(BaiDuApi),
                };
            }
        }

        public void HandleEvent(Engine_Method Method, ref object[] ParamsRef)
        { 
        
        }
    }
}

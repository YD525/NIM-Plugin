using System.Collections.Generic;
using System;
using NIM_Plugin;
using NIM_Plugin.Core;
using YDTest.ADO;
using YDTest.ModReader;
using YDTest.Lang;

namespace YDTest
{
    /// <summary>
    /// Plugin contract.
    /// <para>
    /// Every implementing class <strong>must</strong> be decorated with all five attributes below,
    /// otherwise <c>PluginHub</c> will not load it:
    /// </para>
    /// <code>
    [PluginName("YDTest")] //Enter your plugin name here.
    [PluginAuthor("YD525")] //Remember to use a different author name—definitely don’t use the one I’ve written here.
    [PluginDescription("Just to tell users how to build plugins.")] //Write your description here
    [OpenSourceUrl("https://github.com/YD525/NIM-Plugin/tree/main/YDTest")]// Open-source repository URL.
    [PluginTags(PluginTag.Utility, PluginTag.Language,PluginTag.ModReader)] //Tags
    [PluginVersion(1.0f)]// Two-part format: Major.Revision
    [PluginEnabled(false)]// Official plugins: set to true to run the plugin automatically after the main program starts. Third-party plugins: keep false.
    public class Class1:I_Plugin
    {

        public Class1()
        {
            //A plugin instance is created.
        }

        //Interfaces currently supported for construction.

        //I_Plugin is the entry point of the plug-in.

        //I_AI_Node,I_Local_AI_Node,I_Node If you wish to add a new platform, please implement one of the three interfaces, depending on the type of translation platform: use `I_Node` for traditional translation platforms, `I_Local_AI_Node` for local AI translation platforms, and `I_AI_Node` for online AI translation platforms. Note that you should pass the `Type` to the engine, rather than an instance.

        //I_Database If you wish to implement read/write operations for the NIM database, you must implement the necessary logic and pass the instance to the engine.

        //I_ModReader If you want NIM to support reading and writing a specific file type, implement this interface and pass the instance to the engine. Implementing a constructor and IDisposable is optional, so customize it as you see fit.

        //Please do not try to read or write the disk, enumerate directories, enumerate processes, or read the registry. The engine intercepts these calls, and your plugin will fail to load. If you need to persist data, we recommend saving your configuration to the database through SQLiteHelper. Always create a new table of your own, otherwise the engine may replace your table.
        //As you can see in the implementation of JsonReader.cs, the framework provides plugins with Mod_File instances rather than raw byte[] data. Each Mod_File provides methods such as Read(), GetFileUniqueKey(), and Save(), allowing plugins to access and process file contents through the framework. All file reading and saving must be performed through the provided Mod_File instances. Plugins must not implement their own file I/O operations.
        //Additionally, please keep `[PluginEnabled(false)]` set to `false`; do not change it to `true`.

        //For details on which specific methods are intercepted, please refer to: https://github.com/YD525/NIM-Plugin/blob/main/NIM-Plugin/DLL/FileSafetyScanner.cs
        //This is done solely for the sake of better consistency and security.

        //I’ve already told you~ ↑↑↑

        //In addition, everyone is welcome to develop the plug-in ,YD525 will be very happy.

        /// <summary>
        /// This method represents the initialization of events for any engine module; it may be called multiple times, as different modules can trigger the initialization process.
        /// </summary>
        /// <param name="Method">The method type after current initialization.</param>
        /// <param name="ParamsRef">Params is a pointer,Used to pass or return data.</param>
        public void Init(Engine_Method Method, ref object[] ParamsRef)
        {
            //This approach is fully implemented via the following parameters:

            //LoadNodes
            //This event indicates that the engine is loading nodes, allowing you to pass in your new nodes.

            //InitDatabase
            //This event indicates that the engine has successfully connected to the database, allowing you to access the engine's database read/write methods. You can then make use of the delegate you passed in when `OnBound()` is triggered.

            //LoadReaders
            //The engine is currently building the mod parser. You may submit your own parser; whether or not it is selected depends on the loading order of the respective plugins.

            switch (Method)
            {
                case Engine_Method.LoadNodes:
                    {
                        //ParamsRef = new object[3];

                        //ParamsRef[0] = new List<Type>()
                        //{
                        //    //Need to implement the I_Local_AI_Node interface
                        //    typeof(LocalAI)
                        //};

                        //ParamsRef[1] = new List<Type>()
                        //{
                        //    //Need to implement the I_AI_Node interface
                        //    typeof(ClaudeApi),
                        //    typeof(ChatGptApi),
                        //    typeof(GeminiApi),
                        //    typeof(NanoGptApi),
                        //    typeof(DeepSeekApi)
                        //};

                        //ParamsRef[2] = new List<Type>()
                        //{
                        //    //Need to implement I_Node interface
                        //    typeof(DeepLApi)
                        //};
                    }
                break;
                case Engine_Method.InitDatabase:
                    {
                        ParamsRef = new object[1];
                        ParamsRef[0] = SQLiteHelper.Instance;
                    }
                break;
                case Engine_Method.LoadReaders:
                    {
                        ParamsRef = new object[1];
                        ParamsRef[0] = JsonReader.Instance;
                    }
                break;
                case Engine_Method.LoadLanguages:
                    {
                        //Demo only. Do not use this Meow class in production. Just for showing how I_Language works. Meow~
                        ParamsRef = new object[1];

                        ParamsRef[0] = new List<Type>()
                        {
                            typeof(MeowHelper)
                        };
                    }
                    break;
            }
        }

        /// <summary>
        /// Called by the engine when an event occurs, so the plugin can handle it.
        /// </summary>
        /// <param name="MethodName">Name of the event method raised by the engine.</param>
        /// <param name="ParamsRef">Params is a pointer,Used to pass or return data.</param>
        public void HandleEvent(Engine_Method Method, ref object[] ParamsRef)
        {
            //My initial concept was for this method to take charge of the engine’s entire translation workflow, thereby facilitating interim adjustments by plugins and allowing for indirect control over the engine’s output.
            //This method hasn't been implemented yet, so I'll leave it as a placeholder for now. I’m still weighing the scheduling order for certain parts of the core engine—it’s a rather complex matter.
        }
    }
}

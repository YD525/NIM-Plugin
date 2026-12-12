using System;
using System.Threading.Tasks;
using System.Threading;
using NIM_Plugin.Link;
using NIM_Plugin.Engine.Unit;
using System.Collections.Generic;

namespace NIM_Plugin.Translate
{
    public delegate List<string> ResolveModLinksEvent(List<string> Keys, string CurrentKey);

    public enum P_ControlCode
    { 
        Start = 0,
        Pause,
        Resume,
        Cancel
    }

    /// <summary>
    /// Provides access to an engine request without requiring a specific request type.
    /// </summary>
    public class EngineRequestProvider
    {
        /// <summary>
        /// Gets or sets the underlying engine request instance.
        /// </summary>
        public object Request { get; set; }

        /// <summary>
        /// Initializes the provider with an engine request instance.
        /// </summary>
        /// <param name="Request">The request instance to provide.</param>
        public EngineRequestProvider(object Request)
        {
            this.Request = Request;
        }

        /// <summary>
        /// Gets the request as the specified type.
        /// </summary>
        /// <typeparam name="T">The expected request type.</typeparam>
        /// <returns>The request instance if it matches the specified type; otherwise, null.</returns>
        public T GetRequest<T>() where T : class
        {
            return Request as T;
        }
    }


    /// <summary>
    /// Provides unified access to an engine UnitGroup or a custom collection of translation units.
    /// </summary>
    public class UnitGroupProvider
    {
        private object _UnitGroup = null;
        private List<I_BaseUnit> _Units = new List<I_BaseUnit>();

        /// <summary>
        /// Initializes the provider with an engine's built-in UnitGroup instance.
        /// </summary>
        /// <param name="UnitGroup">The underlying UnitGroup instance.</param>
        public UnitGroupProvider(object UnitGroup)
        {
            this._UnitGroup = UnitGroup;
        }

        /// <summary>
        /// Initializes the provider with a custom collection of translation units.
        /// </summary>
        /// <param name="Units">The translation units provided by a custom Translator.</param>
        public UnitGroupProvider(List<I_BaseUnit> Units)
        {
            this._Units = Units;
        }

        /// <summary>
        /// Gets the underlying engine UnitGroup instance, if available.
        /// </summary>
        /// <returns>The built-in UnitGroup instance, or null if not provided.</returns>
        public object GetUnitGroup()
        {
            return _UnitGroup;
        }

        /// <summary>
        /// Gets the collection of translation units.
        /// </summary>
        /// <returns>The available translation units.</returns>
        public List<I_BaseUnit> GetUnits()
        {
            return _Units;
        }

        /// <summary>
        /// Gets the first translation unit.
        /// </summary>
        /// <returns>The first unit, or null if the collection is empty.</returns>
        public I_BaseUnit GetFirst()
        {
            if (_Units.Count > 0)
            {
                return _Units[0];
            }

            return null;
        }
    }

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

    public enum TranslatorState
    {
        Null = 0,
        Running = 1,
        Paused = 2,
        Cancelled = 3
    }

    public interface I_TranslatorProvider
    {
        string ID { get; }

        string Name { get; }
        string Description { get; }
        float Version { get; }
        string Author { get; }

        string GetFrom();
        bool SetFrom(string LanguageName);

        string GetTo();
        bool SetTo(string LanguageName,int TranslatedCount);

        void GetCount(out int TranslatedCount, out int TotalCount);

        I_LinkProvider<string, I_P_String> GetLink();

        void Init(string UniqueID, List<I_BaseUnit> BaseUnits);

        Task PrepareAsync(ResolveModLinksEvent GetLinkCall);

        string CustomAIParam { get; set; }

        Task<UnitGroupProvider> TranslateAsync(EngineRequestProvider parameters, CancellationToken cancellationToken);

        bool Batch_CheckControl(P_ControlCode ControlCode);
        bool Batch_Control(P_ControlCode ControlCode);

        TranslatorState GetTranslatorState();

        I_BaseUnit Batch_DequeueTranslated(out bool IsEnd);

        Task<bool> CancelAsync();
        void ClearLink();
        void UnifiedSymbols();
        void Close();
    }
}

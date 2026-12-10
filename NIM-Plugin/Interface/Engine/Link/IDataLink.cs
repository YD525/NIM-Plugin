using System;

namespace NIM_Plugin.Link
{
    public interface I_LinkProvider<TKey, TValue>
    {
        int Count { get; }

        TValue this[TKey Key] { get; set; }

        bool ContainsKey(TKey Key);
        bool IsUnique(TKey Key);

        void Add(TKey Key, TValue Value);
        void Remove(TKey Key);
        void Clear();

        void CheckLinks(Action<TKey, TValue, bool> LinkCheck);
        void Compact();
    }
}

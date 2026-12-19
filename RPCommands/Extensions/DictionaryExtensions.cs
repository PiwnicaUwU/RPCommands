using System.Collections.Generic;

namespace RPCommands.Extensions;

public static class DictionaryExtensions
{
    public static TValue? GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
    {
        if (!dictionary.TryGetValue(key, out TValue value))
        {
            return default(TValue);
        }
        return value;
    }

    public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
    {
        if (!dictionary.TryGetValue(key, out TValue value))
        {
            return defaultValue;
        }
        return value;
    }

    public static bool TryAdd<DictKey, DictValue, T>(this Dictionary<DictKey, DictValue> dictionary, DictKey key, T value)
    {
        if (value is DictValue)
        {
            if (dictionary.ContainsKey(key))
            {
                return false;
            }
            dictionary.Add(key, (DictValue)(object)value);
            return true;
        }
        return false;
    }

    public static void AddRange<DictKey, DictValue>(this Dictionary<DictKey, DictValue> dictionary, Dictionary<DictKey, DictValue> other)
    {
        foreach (KeyValuePair<DictKey, DictValue> kVP in other)
        {
            dictionary.Add(kVP.Key, kVP.Value);
        }
    }

    public static bool Remove<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out TValue value)
    {
        if (dictionary.TryGetValue(key, out value))
        {
            return dictionary.Remove(key);
        }
        value = default(TValue);
        return false;
    }

    public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> pair, out TKey key, out TValue value)
    {
        key = pair.Key;
        value = pair.Value;
    }
}

namespace Engine.Core.Utilities
{
    public static class CollectionUtilities
    {
        public static Dictionary<TKey, TValue> WithOverrides<TKey, TValue>(this IDictionary<TKey, TValue> defaultDict, IDictionary<TKey, TValue> overrideDict) where TKey : notnull
        {
            IEqualityComparer<TKey>? comparer = (defaultDict as Dictionary<TKey, TValue>)?.Comparer;
            Dictionary<TKey, TValue> result = new Dictionary<TKey, TValue>(defaultDict, comparer);

            foreach (KeyValuePair<TKey, TValue> kvp in overrideDict)
            {
                result[kvp.Key] = kvp.Value;
            }

            return result;
        }

        public static bool IsEqual<TKey, TValue>(this IDictionary<TKey, TValue> left, IDictionary<TKey, TValue> right)
        {
            return left.Count == right.Count && !left.Except(right).Any();
        }

        public static bool IsEqual<T>(this ICollection<T> left, ICollection<T> right)
        {
            return left.Count == right.Count && !left.Except(right).Any();
        }
    }
}

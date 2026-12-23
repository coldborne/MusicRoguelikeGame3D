using System.Collections.Generic;
using UnityEngine;

public static class EnumerableExtensions
{
    public static List<T> Shuffle<T>(this IEnumerable<T> source)
    {
        List<T> items = new List<T>(source);

        for (int index = items.Count - 1; index > 0; index--)
        {
            int randomIndex = Random.Range(0, index + 1);
            (items[index], items[randomIndex]) = (items[randomIndex], items[index]);
        }

        return items;
    }
}

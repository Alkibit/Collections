using System.Collections.Generic;
using UnityEngine;

namespace Alkibit.Collections
{
    public static class RandomizedArrayExtender
    {
        /// <summary>
        /// Returns a random item from the array.
        /// </summary>
        public static T GetRandomItem<T>(this T[] array)
        {
            return array[Random.Range(0, array.Length)];
        }

        /// <summary>
        /// Returns a random item from the list.
        /// </summary>
        public static T GetRandomItem<T>(this List<T> list)
        {
            return list[Random.Range(0, list.Count)];
        }
    }
}
using UnityEngine;
using System.Collections.Generic;

namespace Common
{
    public static class Rnd
    {
        public static T Choose<T>(List<T> list)
        {
            var randIdx = Random.Range(0, list.Count);
            return list[randIdx];
        }
    }
}
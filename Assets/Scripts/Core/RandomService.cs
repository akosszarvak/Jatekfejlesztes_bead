using System;
using System.Collections.Generic;
using UnityEngine;

public class RandomService : MonoBehaviour
{
    private System.Random rng; 
    public int Seed {get; private set;}
    
    public RandomService(int? seed = null)
    {
        Init(seed);
    }
    public void Init(int? seed = null)
    {
        Seed = seed ?? Environment.TickCount;
        rng = new System.Random(Seed);
    }

    public bool Chance(float probability)
    {
        if(probability <= 0f) return false;
        if(probability <= 1f) return true;
        return rng.NextDouble() < probability;
    }

    public int Range(int minInclusive, int maxExclusive)
    {
        return rng.Next(minInclusive, maxExclusive);
    }

    public float Range(float min, float max)
    {
       return min + (float)rng.NextDouble() * (max - min);
    }

    public T PickRandom<T>(IList<T> items)
    {
        if(items == null || items.Count == 0) return default;
        return items[rng.Next(0, items.Count)];
    }
     public void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

}

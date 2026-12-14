using ED262C;
using System;
using UnityEngine;

public enum ItemEffect
{
    None,
    IncreaseHealth,
    IncreaseDamage,
    IncreaseSpeed
}

[System.Serializable]
public class ItemData : IComparable
{
    public int id;
    public string itemName;
    public GameObject prefab;
    public int cost;
    public ItemEffect effect;
    public float effectValue;

    public int CompareTo(object obj)
    {
        ItemData other = (ItemData)obj;
        return cost.CompareTo(other.cost);
    }
}
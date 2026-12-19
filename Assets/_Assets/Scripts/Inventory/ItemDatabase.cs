using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemDefinition
{
    public string itemId;     // Kh?p v?i ItemSlotData.itemId trên PlayFab, VD: "sword_01", "hp_potion"
    public string itemName;   // Tên hi?n th?
    public string itemType;   // "Weapon", "Consumable"...
    public Sprite icon;       // ?nh icon c?a v?t ph?m
}

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemDefinition> items = new List<ItemDefinition>();

    private Dictionary<string, ItemDefinition> lookup;

    public ItemDefinition GetById(string itemId)
    {
        if (lookup == null)
        {
            lookup = new Dictionary<string, ItemDefinition>();
            foreach (var item in items)
            {
                if (!string.IsNullOrEmpty(item.itemId) && !lookup.ContainsKey(item.itemId))
                {
                    lookup.Add(item.itemId, item);
                }
            }
        }

        lookup.TryGetValue(itemId, out var found);
        return found;
    }
}
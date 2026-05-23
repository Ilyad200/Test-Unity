using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemInstance
{
    public string InstanceId { get; } = System.Guid.NewGuid().ToString();
    public ItemTemplate Template { get; }
    public int Quantity { get; set; } = 1;

    // Заполняется только если Template.type == Equipment
    public EquipmentData? Equipment { get; set; }

    // Заполняется только если Template.type == Consumable
    public ConsumableData? Consumable { get; set; }

    // Заполняется только если Template.type == Trophy
    public MaterialData? Material { get; set; }

    public ItemInstance(ItemTemplate template) => Template = template;
}

public struct EquipmentData
{
    public Dictionary<StatType, float> Stats;
    public float Durability;
    public float MaxDurability;
}

public struct ConsumableData
{
    public float HealAmount;
    public float EffectDuration;
    public int MaxStack;
}

public struct MaterialData
{
    public float Weight;
    public float SellPrice;
    public bool IsQuestItem;
    public string MaterialTag; // для крафта
}

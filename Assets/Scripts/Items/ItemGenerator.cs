using System.Collections.Generic;
using UnityEngine;

public static class ItemGenerator
{
    public static ItemInstance Generate(ItemTemplate template,
                                        MobDropContext? context = null,
                                        int playerLevel = 1,
                                        float luckMultiplier = 1f)
    {
        var instance = new ItemInstance(template);

        // Общие множители (настраиваются в балансе)
        float levelMult = 1f + (playerLevel * 0.07f);
        float finalMult = levelMult * luckMultiplier;

        switch (template.type)
        {
            case ItemType.Equipment:
                instance.Equipment = new EquipmentData
                {
                    MaxDurability = template.baseMaxDurability,
                    Durability = template.baseMaxDurability,
                    Stats = template.StatsAsDictionary()
                };
                break;

            case ItemType.Consumable:
                instance.Consumable = new ConsumableData
                {
                    HealAmount = template.baseEffectAmount * finalMult,
                    EffectDuration = template.effectDurationSeconds
                };
                instance.Quantity = template.maxStackSize;
                break;

            case ItemType.Material:
                instance.Material = new MaterialData
                {
                    SellPrice = template.baseSellPrice, // трофеи не зависят от уровня игрока
                    Weight = template.weight,
                    MaterialTag = template.craftMaterialTag,
                    IsQuestItem = template.isQuestItem
                };
                break;
        }

        return instance;
    }
}

public struct MobDropContext { public MobTier mobTier; public string mobId; }
public enum MobTier { Common, Uncommon, Rare, Epic, Legendary }

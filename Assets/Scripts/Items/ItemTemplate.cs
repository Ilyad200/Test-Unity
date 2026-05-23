using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemTemplate", menuName = "Game/ItemTemplate")]
public class ItemTemplate : ScriptableObject
{
    [Header("Основное")]
    public string templateId;

    public string displayName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;
    public ItemType type;

    [Header("Экипировка")]
    public EquipmentSlot slot;
    public float baseMaxDurability = 100f;
    public float Attack;
    public float Defence;
    public float Speed;
    public float Health;
    public float Durability;

    [Header("Расходники")]
    public float baseEffectAmount; // лечение, урон, мана и т.д.
    public float effectDurationSeconds;
    public int maxStackSize = 20;

    [Header("Материалы")]
    public float baseSellPrice;
    public float weight;
    public string craftMaterialTag; // "Bone", "Metal", "Common" и т.д.
    public bool isQuestItem;

    public Dictionary<StatType, float> StatsAsDictionary()
    {
        return new Dictionary<StatType, float>() {
            { StatType.Attack, Attack },
            { StatType.Defense, Defence },
            { StatType.Speed, Speed },
            { StatType.Health, Health },
            { StatType.Durability, Durability }
        };
    }
}

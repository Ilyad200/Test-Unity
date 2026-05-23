using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Item", fileName = "Item_")]
public class Item : ScriptableObject
{
    public Sprite icon;
    public string Id;      // Уникальный идентификатор (для поиска и стекинга)
    public string Name;    // Отображаемое имя
    public ItemType Type;
}

using System;
using UnityEngine;

public static class EventBroker
{
    public static event Action<IEquipment> OnItemEquip;
    public static void ItemEquip(IEquipment item) => OnItemEquip?.Invoke(item);
}

using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int _capacity = 100;
    public int Capacity => _capacity;

    private readonly List<InventorySlot> _slots = new();
    public List<InventorySlot> Slots => _slots;

    public event Action<int> OnSlotUpdated;

    private Dictionary<EquipmentSlot, IEquipment> _equipments = new() 
    {
        { EquipmentSlot.Helmet, null },
        { EquipmentSlot.Chestplate, null },
        { EquipmentSlot.Gauntlet, null },
        { EquipmentSlot.Legins, null },
        { EquipmentSlot.Boots, null },
        { EquipmentSlot.Accessory, null },
        { EquipmentSlot.RightArm, null },
        { EquipmentSlot.LeftArm, null }
    };

    public Dictionary<EquipmentSlot, IEquipment> Equipments => _equipments;

    private void Awake()
    {
        for (int i = 0; i < _capacity; i++)
            _slots.Add(new InventorySlot());

        //Debug.Log($"[Inventory] capacity: {_capacity}; slots count: {_slots.Count}");
    }
    private void OnEnable()
    {
        EventBroker.OnItemEquip += EquipItem;
    }
    private void OnDisable()
    {
        EventBroker.OnItemEquip -= EquipItem;
    }

    public bool AddItem(IItem newItem, int amount = 1)
    {
        if (newItem == null || amount <= 0) return false;

        
        if (newItem.IsStackable && newItem is not IEquipment)
        {
            // 1. Ищем существующий стек
            for (int i = 0; i < _slots.Count; i++)
            {
                if (!_slots[i].IsEmpty && _slots[i].Item.Id == newItem.Id)
                {
                    _slots[i].Quantity += amount;
                    OnSlotUpdated?.Invoke(i);
                    //Debug.Log($"[Инвентарь] Добавлено {amount}x {newItem.Name}. Всего: {_slots[i].Quantity}");
                    return true;
                }
            }
        }
        
        // 2. Ищем пустой слот
        for (int i = 0; i < _slots.Count; i++)
        {
            if (_slots[i].IsEmpty)
            {
                _slots[i].Item = newItem;
                _slots[i].Quantity = amount;
                OnSlotUpdated?.Invoke(i);
                //Debug.Log($"[Инвентарь] Добавлено {amount}x {newItem.Name}. Всего: {_slots[i].Quantity}");

                if (newItem is IEquipment equipment)
                {
                    //Debug.Log($"[Инвентарь] {equipment.Name} {(equipment.IsEquipped ? "is equiped" : "not equiped")}");
                }

                return true;
            }
        }

        //Debug.LogWarning("[Инвентарь] Нет свободного места!");
        return false;
    }

    public (IItem item, int quantity) GetSlotData(int index)
    {
        if (index < 0 || index >= _slots.Count) return (null, 0);
        var slot = _slots[index];
        return (slot.Item, slot.Quantity);
    }

    public void EquipItem(IEquipment equipment)
    {
        if (_equipments.TryGetValue(equipment.Slot, out IEquipment curEquipment))
        {
            if (curEquipment != null && curEquipment.InstanceId == equipment.InstanceId) return;
            curEquipment?.Unequip();
        }
        _equipments[equipment.Slot] = equipment;
        equipment.Equip();
        //if (curEquipment != null) Debug.Log($"[Inventory] {curEquipment.Name} is unequip");
        //Debug.Log($"[Inventory] {equipment.Name} is equip");
    }

    public void ClearInventory()
    {
        _slots.Clear();
        Debug.Log($"[Inventory] slots count befor: {_slots.Count}");
        for (int i = 0; i < _capacity; i++)
            _slots.Add(new InventorySlot());
        Debug.Log($"[Inventory] slots count after: {_slots.Count}");
    }
}

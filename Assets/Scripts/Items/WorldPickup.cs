using UnityEngine;
using static UnityEditor.Progress;

public class WorldPickup : MonoBehaviour
{
    [SerializeField] private Inventory inventoryRef; // Ссылка на инвентарь игрока
    private IItem _item;
    private int _quantity;

    public void Setup(IItem item, int quantity)
    {
        //_item = ItemGenerator.Generate(item);
        _item = item;
        _quantity = quantity;
    }

    public bool TryPickup(Inventory inventory)
    {
        if (_item == null || inventory == null) return false;

        if (inventory.AddItem(_item, _quantity))
        {
            Debug.Log($"Подобрано: {_item.Name} x{_quantity}");
            Destroy(gameObject);
            return true;
        }

        Debug.LogWarning("Ошибка подбора.");
        return false;
    }
}

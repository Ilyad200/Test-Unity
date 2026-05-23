using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Image border;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI quantityText;
    [SerializeField] private Button slotButton;

    private IItem _item;

    private bool _isSelected = false;

    public void Setup(IItem item, int quantity)
    {
        EventBroker.OnItemEquip -= ItemEquipHandler;

        _isSelected = false;
        border.color = Color.gray;

        if (item != null)
        {
            _item = item;
            iconImage.gameObject.SetActive(true);
            nameText.gameObject.SetActive(true);
            nameText.text = item.Name;
            quantityText.gameObject.SetActive(quantity > 1);
            quantityText.text = quantity.ToString();

            iconImage.sprite = item.Icon;

            Debug.Log("[InvetorySlotUI] Item: " + item);
            Debug.Log("[InvetorySlotUI] Item icon: " + (item.Icon == null ? "NULL" : item.Icon));
            // TODO: Здесь позже подгрузится реальная иконка
        }
        else
        {
            iconImage.gameObject.SetActive(false);
            quantityText.gameObject.SetActive(false);
            nameText.gameObject.SetActive(false);
        }

        slotButton.onClick.RemoveAllListeners();
        slotButton.onClick.AddListener(() => {
            _isSelected = !_isSelected;
            border.color = _isSelected ? Color.red : Color.gray;

            if (item is IEquipment equipment)
            {
                //Debug.Log($"[Slot UI] event is called");
                EventBroker.ItemEquip(equipment);
            }
        });

        if (item is IEquipment equipment)
        {
            EventBroker.OnItemEquip += ItemEquipHandler;
        }
    }
    private void ItemEquipHandler(IEquipment equipment)
    {
        if (_item is IEquipment equipmentItem)
        {
            border.color = equipmentItem.IsEquipped ? Color.orange : Color.black;
            //print($"[SLOTUI] {equipmentItem.InstanceId} {equipmentItem.Name} {(equipmentItem.IsEquipped ? "is equiped" : "not equiped")}");
        }
    }
}

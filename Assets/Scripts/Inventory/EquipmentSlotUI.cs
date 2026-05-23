using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private Image _border;
    [SerializeField] private Button _slotButton;
    [SerializeField] private EquipmentSlot _slot;

    private IItem _item;

    private void Awake()
    {
        GameManager.OnPlayerLiveStatusUpdate += ResetSlot;
    }

    private void OnEnable()
    {
        EventBroker.OnItemEquip += ItemEquipHandler;
    }
    private void OnDisable()
    {
        EventBroker.OnItemEquip -= ItemEquipHandler;
    }

    public void Setup(IEquipment item)
    {
        if (item != null)
        {
            _item = item;

            _iconImage.sprite = item.Icon;
        }
        else
        {
            _iconImage.sprite = null;
        }

        _slotButton.onClick.RemoveAllListeners();
        _slotButton.onClick.AddListener(() => {
        });
    }
    private void ItemEquipHandler(IEquipment equipment)
    {
        //Debug.Log($"[EquipmentSlot ({_slot})] event is hadled");
        if (equipment.Slot == _slot)
        {
            //Debug.Log($"[EquipmentSlot ({_slot})] slot is match");
            Setup(equipment);
        }
    }
    private void ResetSlot(bool isReset)
    {
        _iconImage.sprite = null;
    }
    private void OnDestroy()
    {
        GameManager.OnPlayerLiveStatusUpdate += ResetSlot;
    }
}

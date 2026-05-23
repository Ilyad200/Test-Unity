using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryWindowUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform slotsContainer;
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private GameObject windowPanel;

    public PlayerInputs _playerInputs;

    private List<InventorySlotUI> _uiSlots = new List<InventorySlotUI>();
    private bool _isOpen = false;

    private void OnEnable()
    {
        inventory.OnSlotUpdated += UpdateSingleSlot;
    }

    private void OnDisable()
    {
        inventory.OnSlotUpdated -= UpdateSingleSlot;
    }

    private void Awake()
    {
        _playerInputs = new PlayerInputs();

        _playerInputs.Player.Interact.performed += OpenOrClose;
        _playerInputs.Player.Enable();

        GameManager.OnPlayerLiveStatusUpdate += ChangeInventoryStatus;
    }

    private void Start()
    {
        // 1. Создаём слоты один раз (избегаем постоянного Destroy/Instantiate)
        for (int i = 0; i < inventory.Capacity; i++)
        {
            var slot = Instantiate(slotPrefab, slotsContainer);
            slot.gameObject.SetActive(false);
            _uiSlots.Add(slot);
        }

        // 2. Скрываем окно при старте
        windowPanel.SetActive(false);
    }

    void OpenOrClose(InputAction.CallbackContext context)
    {
        _isOpen = !_isOpen;
        GameManager.InventoryUpdate(_isOpen);
        windowPanel.SetActive(_isOpen);
        if (_isOpen) Refresh();
        Debug.Log("IsInvetoryOpen: " + (_isOpen ? "true" : "false"));
    }
    private void ChangeInventoryStatus(bool isClose)
    {
        if (isClose)
        {
            _isOpen = false;
            _playerInputs.Player.Disable();
            windowPanel.SetActive(false);
        }
        else _playerInputs.Player.Enable();
    }

    // Вызывается вручную или позже через события
    public void Refresh()
    {
        var items = inventory.Slots;

        for (int i = 0; i < _uiSlots.Count; i++)
        {
            _uiSlots[i].Setup(items[i].Item, items[i].Quantity);
            //_uiSlots[i].gameObject.SetActive(true);
            _uiSlots[i].gameObject.SetActive(items[i].Item != null);
        }
    }
    private void UpdateSingleSlot(int index)
    {
        if (index < 0 || index >= _uiSlots.Count) return;
        if (!_isOpen) return; // Не тратим ресурсы, если окно закрыто

        var (item, qty) = inventory.GetSlotData(index);

        _uiSlots[index].Setup(item, qty);
        _uiSlots[index].gameObject.SetActive(item != null); // Вкл/Выкл в зависимости от наличия предмета
    }

    private void OnDestroy()
    {
        GameManager.OnPlayerLiveStatusUpdate += ChangeInventoryStatus;
    }
}

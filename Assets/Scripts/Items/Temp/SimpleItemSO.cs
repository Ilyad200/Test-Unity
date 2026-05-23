using UnityEngine;

[CreateAssetMenu(fileName = "SimpleItem", menuName = "Game/TestItem")]
public class SimpleItemSO : ScriptableObject
{
    //protected string _instanceId = GetInstanceID();
    [SerializeField] protected string _id;
    [SerializeField] protected string _name;
    [SerializeField] protected string _description;
    [SerializeField] protected Sprite _icon;
    [SerializeField] protected bool _isStackable;

    public string Id => _id;
    public string InstanceId => $"{name}_{GetEntityId()}";
    public string Name => _name;
    public string Description => _description;
    public Sprite Icon => _icon;
    public bool IsStackable => _isStackable;
}

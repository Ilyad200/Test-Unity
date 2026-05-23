using UnityEngine;

public interface IDropEntry
{
    public IItem Item { get; }
    public float DropChance { get; }
    public int MinQuantity { get; }
    public int MaxQuantity { get; }
}

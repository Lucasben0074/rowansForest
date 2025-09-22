using UnityEngine;

public enum ItemType
{
    Default,
    Potion
}
public abstract class ItemObject : ScriptableObject
{
    public GameObject prefab;
    public ItemType type;
    [TextArea(15, 15)]
    public string description;
}

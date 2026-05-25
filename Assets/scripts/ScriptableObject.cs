using UnityEngine;


[CreateAssetMenu(fileName = "ScriptableObjects", menuName = "Item/New Item New")]


public class ScriptableItem : ScriptableObject
{
    public string itemName;
    public string itemDescription;
    public int itemSellPrice;
    public Sprite itemSprite;
}


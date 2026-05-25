using UnityEngine;


[CreateAssetMenu(fileName = "ScriptableObjects", menuName = "Item/ScriptableObject")]


public class ScriptableItem : ScriptableObject
{
    public string itemName;
    public Sprite itemSprite;
}


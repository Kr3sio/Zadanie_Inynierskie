using UnityEngine;

public enum ItemType
{
    Consumable, // Mikstury, bomby (można dodać na hotbar)
    Key,        // Klucze do skrzyń/drzwi
    Note,       // Notatki do przeczytania
    Loot        // Złom, składniki, znajdźki
}

[CreateAssetMenu(fileName = "NowyPrzedmiot", menuName = "Ekwipunek/Przedmiot")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public ItemType itemType;
    public bool isStackable = true;
    public int maxStack = 99;

    [TextArea(3, 6)]
    public string description; 

    
    public bool CanEquipToHotbar => itemType == ItemType.Consumable;
}
using System.Collections.Generic;
using UnityEngine;

public class HotbarManager : MonoBehaviour
{
    [Header("Bar Setting")]
    public int currentCapacity = 4;
    private const int MaxCapasity = 8;

    public List<ItemData> hotbarItems = new List<ItemData>(new ItemData[MaxCapasity]);

    public delegate void OnHotbarUpdated();
    public OnHotbarUpdated onHotbarUpdated;

    private void Start()
    {
        while (hotbarItems.Count < MaxCapasity)
        {
            hotbarItems.Add(null);
        }
    }

    public void UgradeHotbar(int newCapacity)
    {
        if (newCapacity > MaxCapasity) newCapacity = MaxCapasity;
        if(newCapacity > currentCapacity)
        {
            currentCapacity = newCapacity;
            Debug.Log($"Pasek ulepszony! Nowa pojemność: {currentCapacity} miejsc");
            onHotbarUpdated?.Invoke();
        }
    }

    public bool SetItemInSlot(int slotIndex, ItemData item)
    {
        if(slotIndex < 0 || slotIndex >= currentCapacity)
        {
            Debug.LogWarning("Slot jest zajęty!");
            return false;
        }

        hotbarItems[slotIndex] = item;
        onHotbarUpdated?.Invoke();
        return true;
    }

    public void UseSlot(int index)
    {
        if (index < 0 || index >= currentCapacity) return;

        ItemData item = hotbarItems[index];

        if (item != null)
        {
            Debug.Log($"Użyto itemu numer {index + 1} - {item.itemName}");
            //logika
        }
        else
        {
            Debug.Log($"Slot {index + 1} jest pusty.");
        }
    }
}

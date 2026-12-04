using UnityEngine;
using System;
using System.Collections.Generic;


[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int amount;
    public bool IsEmpty => item == null || amount <= 0;

    public void Clear()
    {
        item = null;
        amount = 0;
    }

    
}

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Capacity")]
    public int currentCapacity = 8;
    public const int MaxCapasity = 32;

    public List<InventorySlot> slots = new List<InventorySlot>();

    public event Action OnInventoryUpdated;

    void Awake()
    {
        for (int i = 0; i < MaxCapasity; i++)
        {
            slots.Add(new InventorySlot());
        }

    }

    public void UpgradeInventory(int additionalSlots)
    {
        currentCapacity = Mathf.Clamp(currentCapacity + additionalSlots, 1, MaxCapasity);
        OnInventoryUpdated?.Invoke();
    }

    public bool AddItem(ItemData itemToAdd, int amount = 1)
    {
        if (itemToAdd.isStackable)
        {
            for(int i = 0; i < currentCapacity; i++)
            {
                if (slots[i].item == itemToAdd && slots[i].amount < itemToAdd.maxStack)
                {
                    int spaceLeft = itemToAdd.maxStack - slots[i].amount;
                    int toAdd = Mathf.Min(spaceLeft, amount);
                    slots[i].amount += toAdd;
                    amount -= toAdd;

                    if (amount <= 0)
                    {
                        OnInventoryUpdated?.Invoke();
                        return true;
                    }
                }
            }
        }

        for(int i = 0; i < currentCapacity; i++)
        {
            if (slots[i].IsEmpty)
            {
                slots[i].item = itemToAdd;
                slots[i].amount = amount;
                OnInventoryUpdated?.Invoke();
                return true;
            }
        }
        Debug.Log("Brak miejsca w ekwipunku!");
        return false;
    }

    public bool HasItem(ItemData requiredItem, int requiredAmount = 1)
    {
        int total = 0;
        for(int i = 0; i < currentCapacity; i++)
        {
            if (slots[i].item == requiredItem) total += slots[i].amount;
        }
        return total>= requiredAmount;
    }
}

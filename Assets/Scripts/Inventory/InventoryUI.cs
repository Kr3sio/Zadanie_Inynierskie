using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public InventoryManager inventoryManager;
    
    [Header("Lista wszystkich slotów UI w oknie ekwipunku (od 0 do 31)")]
    public List<InventorySlotUI> slotUIs;

    void OnEnable()
    {
        if (inventoryManager == null)
        {
            inventoryManager = FindObjectOfType<InventoryManager>();
        }

        if (inventoryManager != null)
        {
            inventoryManager.OnInventoryUpdated -= UpdateInventoryUI;
            inventoryManager.OnInventoryUpdated += UpdateInventoryUI;
        }

        UpdateInventoryUI();
    }

    void OnDisable()
    {
        if (inventoryManager != null)
        {
            inventoryManager.OnInventoryUpdated -= UpdateInventoryUI;
        }
    }

    public void UpdateInventoryUI()
    {
        if (inventoryManager == null) return;

        for (int i = 0; i < slotUIs.Count; i++)
        {
            if (slotUIs[i] == null) continue;

            // Sprawdzamy czy slot mieści się w aktualnej pojemności ekwipunku
            bool isUnlocked = i < inventoryManager.currentCapacity;

            // Pobieramy dane slotu z managera (zabezpieczenie przed wyjściem poza zakres)
            InventorySlot slotData = null;
            if (i < inventoryManager.slots.Count)
            {
                slotData = inventoryManager.slots[i];
            }

            // Wywołujemy istniejącą metodę w Twoim InventorySlotUI
            slotUIs[i].UpdateSlotUI(slotData, isUnlocked);
        }
    }
}
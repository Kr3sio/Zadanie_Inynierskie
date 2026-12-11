using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HotbarUI : MonoBehaviour
{
    [Header("Menedżer")]
    public HotbarManager hotbarManager;

    [Header("Ustawienie trybu paska")]
    public bool hideLockedSlots = false;

    [Header("Elementy UI Slotów (od 0 do 7)")]
    public List<GameObject> slotUIObjects;
    public List<Image> slotIcons;
    public List<TextMeshProUGUI> slotAmounts; // Opcjonalnie: tekst ilości na hotbarze
    public List<GameObject> lockOverlays;

    private void OnEnable()
    {
        FindManager();
        SubscribeToManager();
        UpdateUI();
    }

    private void OnDisable()
    {
        UnsubscribeFromManager();
    }

    private void Start()
    {
        FindManager();
        SubscribeToManager();
        UpdateUI();
    }

    private void FindManager()
    {
        if (hotbarManager == null)
        {
            hotbarManager = FindObjectOfType<HotbarManager>();
        }
    }

    private void SubscribeToManager()
    {
        if (hotbarManager != null)
        {
            hotbarManager.onHotbarUpdated -= UpdateUI;
            hotbarManager.onHotbarUpdated += UpdateUI;
        }
    }

    private void UnsubscribeFromManager()
    {
        if (hotbarManager != null)
        {
            hotbarManager.onHotbarUpdated -= UpdateUI;
        }
    }

    public void UpdateUI()
    {
        if (hotbarManager == null || slotUIObjects == null) return;

        hotbarManager.EnsureSlotsInitialized();

        for (int i = 0; i < slotUIObjects.Count; i++)
        {
            if (slotUIObjects[i] == null) continue;

            bool isUnlocked = i < hotbarManager.currentCapacity;

            if (hideLockedSlots)
            {
                slotUIObjects[i].SetActive(isUnlocked);
            }
            else
            {
                slotUIObjects[i].SetActive(true);
                if (lockOverlays != null && i < lockOverlays.Count && lockOverlays[i] != null)
                {
                    lockOverlays[i].SetActive(!isUnlocked);
                }
            }

            bool hasValidSlot = i < hotbarManager.hotbarSlots.Count;
            InventorySlot slot = hasValidSlot ? hotbarManager.hotbarSlots[i] : null;

            if (slotIcons != null && i < slotIcons.Count && slotIcons[i] != null)
            {
                if (isUnlocked && slot != null && !slot.IsEmpty && slot.item != null && slot.item.icon != null)
                {
                    slotIcons[i].sprite = slot.item.icon;
                    slotIcons[i].enabled = true;

                    if (slotAmounts != null && i < slotAmounts.Count && slotAmounts[i] != null)
                    {
                        slotAmounts[i].text = (slot.item.isStackable && slot.amount > 1) ? slot.amount.ToString() : "";
                    }
                }
                else
                {
                    slotIcons[i].sprite = null;
                    slotIcons[i].enabled = false;
                    if (slotAmounts != null && i < slotAmounts.Count && slotAmounts[i] != null)
                    {
                        slotAmounts[i].text = "";
                    }
                }
            }
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotbarUI : MonoBehaviour
{
    [Header("Menedżer")]
    public HotbarManager hotbarManager;
    
    [Header("Ustawienie trybu paska")]
    public bool hideLockedSlots = false;

    [Header("Elementy UI Slotów (od 0 do 7)")]
    public List<GameObject> slotUIObjects; // Całe sloty
    public List<Image> slotIcons;          // Ikony przedmiotów
    public List<GameObject> lockOverlays;// Sam element kłódki/blokady

    void OnEnable()
    {
        FindManager();
        UpdateUI();
    }

    void Start()
    {
        FindManager();
        UpdateUI();
    }

    void FindManager()
    {
        if (hotbarManager == null)
        {
            hotbarManager = FindObjectOfType<HotbarManager>();
        }
    }

    public void UpdateUI()
{
    if (hotbarManager == null || slotUIObjects == null) return;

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
            
            // BEZPOŚREDNIE STEROWANIE KŁÓDKĄ:
            // Jeśli slot jest zablokowany (!isUnlocked), kłódka/czarne tło WŁĄCZA SE (true).
            // Jeśli slot jest odblokowany (isUnlocked), kłódka/czarne tło WYŁĄCZA SIĘ (false).
            if (lockOverlays != null && i < lockOverlays.Count && lockOverlays[i] != null)
            {
                lockOverlays[i].SetActive(!isUnlocked);
            }
        }

        // Obsługa ikon przedmiotów
        if (slotIcons != null && i < slotIcons.Count && slotIcons[i] != null)
        {
            if (isUnlocked && i < hotbarManager.hotbarItems.Count && hotbarManager.hotbarItems[i] != null && hotbarManager.hotbarItems[i].icon != null)
            {
                slotIcons[i].sprite = hotbarManager.hotbarItems[i].icon;
                slotIcons[i].enabled = true;
            }
            else
            {
                slotIcons[i].sprite = null;
                slotIcons[i].enabled = false;
            }
        }
    }

    }
}
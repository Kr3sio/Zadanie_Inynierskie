using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotbarUI : MonoBehaviour
{
    [Header("Menedżer")]
    public HotbarManager hotbarManager;

    [Header("Ustawienie trybu paska")]
    [Tooltip("Zaznacz TRUE dla HUDu w grze (ukrywa zablokowane sloty). Odznacz FALSE dla menu ekwipunku (pokazuje kłódki).")]
    public bool hideLockedSlots = false;

    [Header("Elementy UI Slotów (od 0 do 7)")]
    public List<GameObject> slotUIObjects; // Całe obiekty slotów (GameObjects)
    public List<Image> slotIcons;          // Komponenty Image ikon w slotach
    public List<GameObject> lockOverlays;// Grafika kłódki (może mieć puste pola None)

    void OnEnable()
    {
        if (hotbarManager == null)
        {
            hotbarManager = FindObjectOfType<HotbarManager>();
        }

        if (hotbarManager != null)
        {
            hotbarManager.onHotbarUpdated -= UpdateUI; // Bezpieczne odpięcie, żeby nie duplikować
            hotbarManager.onHotbarUpdated += UpdateUI;
        }
        UpdateUI();
    }

    void OnDisable()
    {
        if (hotbarManager != null)
        {
            hotbarManager.onHotbarUpdated -= UpdateUI;
        }
    }

    void Start()
    {
        if (hotbarManager == null)
        {
            hotbarManager = FindObjectOfType<HotbarManager>();
        }
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (hotbarManager == null || slotUIObjects == null) return;

        for (int i = 0; i < slotUIObjects.Count; i++)
        {
            // Pomijamy puste sloty w liście, zamiast wyrzucać błąd
            if (slotUIObjects[i] == null) continue;

            if (i >= hotbarManager.hotbarItems.Count) break;

            bool isUnlocked = i < hotbarManager.currentCapacity;

            if (hideLockedSlots)
            {
                // TRYB HUD: Całkowicie ukrywamy sloty, które nie są jeszcze odblokowane
                slotUIObjects[i].SetActive(isUnlocked);
            }
            else
            {
                // TRYB EKWIPUNEK: Pokazujemy wszystkie 8 slotów
                slotUIObjects[i].SetActive(true);

                // Włączamy kłódkę tylko jeśli obiekt kłódki jest przypisany
                if (lockOverlays != null && i < lockOverlays.Count && lockOverlays[i] != null)
                {
                    lockOverlays[i].SetActive(!isUnlocked);
                }
            }

            // Jeśli slot jest odblokowany, aktualizujemy ikonę
            if (isUnlocked)
            {
                ItemData item = hotbarManager.hotbarItems[i];
                if (slotIcons != null && i < slotIcons.Count && slotIcons[i] != null)
                {
                    if (item != null && item.icon != null)
                    {
                        slotIcons[i].sprite = item.icon;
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
}
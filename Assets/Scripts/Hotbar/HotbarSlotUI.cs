using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarSlotUI : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    public int slotIndex;
    public HotbarManager hotbarManager;

    [Header("UI Elementy Slotu Hotbara")]
    public Image iconImage;

    private Transform originalParent;
    private Canvas mainCanvas;
    private CanvasGroup canvasGroup;

    private static HotbarSlotUI draggedHotbarSlotUI;

    private void Awake()
    {
        mainCanvas = GetComponentInParent<Canvas>();
        if (iconImage != null)
        {
            canvasGroup = iconImage.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = iconImage.gameObject.AddComponent<CanvasGroup>();
        }
        if (hotbarManager == null)
        {
            hotbarManager = FindObjectOfType<HotbarManager>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (hotbarManager == null || slotIndex >= hotbarManager.currentCapacity) return;

        InventorySlot slot = hotbarManager.hotbarSlots[slotIndex];
        if (slot == null || slot.IsEmpty || iconImage == null) return;

        draggedHotbarSlotUI = this;
        originalParent = iconImage.transform.parent;

        if (mainCanvas != null)
        {
            // Przenosimy ikonę na główny Canvas, aby była widoczna nad wszystkimi oknami podczas przeciągania
            iconImage.transform.SetParent(mainCanvas.transform);
        }

        if (canvasGroup != null) canvasGroup.blocksRaycasts = false;
    }

    // TUTAJ JEST KLUCZOWY ELEMENT ODPOWIEDZIALNY ZA PODĄŻANIE ZA MYSZKĄ
    public void OnDrag(PointerEventData eventData)
    {
        if (iconImage != null)
        {
            iconImage.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (iconImage != null)
        {
            if (originalParent != null)
            {
                iconImage.transform.SetParent(originalParent);
                iconImage.transform.localPosition = Vector3.zero; // Wracamy na pierwotne miejsce w slocie
            }

            if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
        }

        draggedHotbarSlotUI = null;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (hotbarManager == null || slotIndex >= hotbarManager.currentCapacity) return;

        InventorySlot targetHotbarSlot = hotbarManager.hotbarSlots[slotIndex];

        // 1. Przypadek: Przeciągamy z InventorySlotUI (Ekwipunek -> Hotbar)
        InventorySlotUI draggedInventorySlotUI = eventData.pointerDrag?.GetComponent<InventorySlotUI>();
        if (draggedInventorySlotUI != null)
        {
            InventorySlot sourceInventorySlot = draggedInventorySlotUI.assignedSlot;
            if (sourceInventorySlot == null || sourceInventorySlot.IsEmpty) return;

            if (!sourceInventorySlot.item.CanEquipToHotbar) return;

            ItemData itemToMove = sourceInventorySlot.item;

            if (targetHotbarSlot.IsEmpty)
            {
                targetHotbarSlot.item = itemToMove;
                targetHotbarSlot.amount = 1;

                sourceInventorySlot.amount--;
                if (sourceInventorySlot.amount <= 0)
                {
                    sourceInventorySlot.Clear();
                }
            }
            else
            {
                ItemData oldHotbarItem = targetHotbarSlot.item;
                int oldHotbarAmount = targetHotbarSlot.amount;

                if (sourceInventorySlot.amount > 1)
                {
                    sourceInventorySlot.amount--;

                    targetHotbarSlot.item = itemToMove;
                    targetHotbarSlot.amount = 1;

                    InventoryManager inventoryManager = FindObjectOfType<InventoryManager>();
                    if (inventoryManager != null)
                    {
                        inventoryManager.AddItem(oldHotbarItem, oldHotbarAmount);
                    }
                }
                else
                {
                    targetHotbarSlot.item = itemToMove;
                    targetHotbarSlot.amount = 1;

                    sourceInventorySlot.item = oldHotbarItem;
                    sourceInventorySlot.amount = oldHotbarAmount;
                }
            }

            RefreshAllUI();
            return;
        }

        // 2. Przypadek: Przeciągamy między slotami Hotbara (Hotbar -> Hotbar)
        HotbarSlotUI sourceHotbarSlotUI = eventData.pointerDrag?.GetComponent<HotbarSlotUI>();
        if (sourceHotbarSlotUI == null)
        {
            sourceHotbarSlotUI = draggedHotbarSlotUI;
        }

        if (sourceHotbarSlotUI != null && sourceHotbarSlotUI != this)
        {
            int sourceIndex = sourceHotbarSlotUI.slotIndex;
            if (sourceIndex >= hotbarManager.hotbarSlots.Count) return;

            InventorySlot sourceHotbarSlot = hotbarManager.hotbarSlots[sourceIndex];

            ItemData tempItem = targetHotbarSlot.item;
            int tempAmount = targetHotbarSlot.amount;

            targetHotbarSlot.item = sourceHotbarSlot.item;
            targetHotbarSlot.amount = sourceHotbarSlot.amount;

            sourceHotbarSlot.item = tempItem;
            sourceHotbarSlot.amount = tempAmount;

            RefreshAllUI();
        }
    }

    private void RefreshAllUI()
    {
        FindObjectOfType<InventoryUI>()?.UpdateInventoryUI();
        FindObjectOfType<HotbarUI>()?.UpdateUI();
    }
}
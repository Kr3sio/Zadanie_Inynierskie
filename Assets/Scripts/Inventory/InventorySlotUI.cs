using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    [Header("slot UI elements")]
    public Image iconImage;
    public TextMeshProUGUI amountText;
    public GameObject lockedOverlay;

    [HideInInspector] public InventorySlot assignedSlot;

    private Transform originalParent;
    private Canvas mainCanvas;
    private CanvasGroup canvasGroup;

    private static InventorySlotUI draggedSlotUI;

    private void Awake()
    {
        mainCanvas = GetComponentInParent<Canvas>();
        if (iconImage != null)
        {
            canvasGroup = iconImage.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = iconImage.gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void UpdateSlotUI(InventorySlot slot, bool isUnlocked)
    {
        assignedSlot = slot;
        if(lockedOverlay!=null) lockedOverlay.SetActive(!isUnlocked);

        if(isUnlocked && slot!= null && !slot.IsEmpty)
        {
            iconImage.sprite = slot.item.icon;
            iconImage.enabled = true;
            amountText.text = (slot.item.isStackable && slot.amount > 1) ? slot.amount.ToString() : "";
        }
        else
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
            amountText.text = "";
        }
    }



    public void OnBeginDrag(PointerEventData eventData)
    {
        if (assignedSlot == null || assignedSlot.IsEmpty) return;

        draggedSlotUI = this;
        originalParent = iconImage.transform.parent;
        iconImage.transform.SetParent(mainCanvas.transform);
        if (canvasGroup != null) canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvasGroup != null && iconImage != null)
        {
            iconImage.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (iconImage == null) return;

        iconImage.transform.SetParent(originalParent);
        iconImage.transform.localPosition = Vector3.zero;
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
        draggedSlotUI = null;
    }

    public void OnDrop(PointerEventData eventData)
    {
        // ZABEZPIECZENIE: Jeśli slot docelowy ma włączoną nakładkę blokady, przerywamy działanie
        if (lockedOverlay != null && lockedOverlay.activeSelf) return;

        InventorySlot targetSlot = this.assignedSlot;
        if (targetSlot == null) return;

        // 1. Przeciąganie z innego slotu ekwipunku
        InventorySlotUI draggedInventorySlotUI = eventData.pointerDrag?.GetComponent<InventorySlotUI>();
        if (draggedInventorySlotUI != null && draggedInventorySlotUI != this)
        {
            InventorySlot sourceSlot = draggedInventorySlotUI.assignedSlot;
            if (sourceSlot == null || sourceSlot.IsEmpty) return;

            ProcessDropLogic(sourceSlot, targetSlot);
            RefreshAllUI();
            return;
        }

        // 2. Przeciąganie z hotbara do ekwipunku
        HotbarSlotUI draggedHotbarSlotUI = eventData.pointerDrag?.GetComponent<HotbarSlotUI>();
        if (draggedHotbarSlotUI != null)
        {
            HotbarManager hotbarManager = FindObjectOfType<HotbarManager>();
            if (hotbarManager == null) return;

            InventorySlot sourceSlot = hotbarManager.hotbarSlots[draggedHotbarSlotUI.slotIndex];
            if (sourceSlot == null || sourceSlot.IsEmpty) return;

            if (!targetSlot.IsEmpty && targetSlot.item != null && !targetSlot.item.CanEquipToHotbar)
                return;

            ProcessDropLogic(sourceSlot, targetSlot);

            // Hotbar trzyma maks. 1 sztukę — jeśli po zamianie wpadł stos, nadmiar wraca do ekwipunku
            if (!sourceSlot.IsEmpty && sourceSlot.item != null && sourceSlot.amount > 1)
            {
                int extraAmount = sourceSlot.amount - 1;
                sourceSlot.amount = 1;

                InventoryManager inventoryManager = FindObjectOfType<InventoryManager>();
                if (inventoryManager != null)
                {
                    inventoryManager.AddItem(sourceSlot.item, extraAmount);
                }
            }

            RefreshAllUI();
        }
    }

    // Pomocnicza metoda do logiki wymiany / stakowania, żeby nie duplikować kodu
    private void ProcessDropLogic(InventorySlot sourceSlot, InventorySlot targetSlot)
    {

        if (sourceSlot == null || targetSlot == null || sourceSlot == targetSlot || sourceSlot.IsEmpty)
            return;

        if (targetSlot.IsEmpty)
        {
            targetSlot.item = sourceSlot.item;
            targetSlot.amount = sourceSlot.amount;
            sourceSlot.Clear();
            return;
        }
        
        if (targetSlot.item == sourceSlot.item && targetSlot.item.isStackable)
        {
            int spaceLeft = targetSlot.item.maxStack - targetSlot.amount;
            int toAdd = Mathf.Min(spaceLeft, sourceSlot.amount);

            targetSlot.amount += toAdd;
            sourceSlot.amount -= toAdd;

            if (sourceSlot.amount <= 0) sourceSlot.Clear();

            return;
        }
        
            ItemData tempItem = targetSlot.item;
            int tempAmount = targetSlot.amount;

            targetSlot.item = sourceSlot.item;
            targetSlot.amount = sourceSlot.amount;

            sourceSlot.item = tempItem;
            sourceSlot.amount = tempAmount;
        
    }

    private void RefreshAllUI()
    {
        FindObjectOfType<InventoryUI>()?.UpdateInventoryUI();
        FindObjectOfType<HotbarUI>()?.UpdateUI();
    }


}

using UnityEngine;
using UnityEngine.EventSystems;

public class HotbarSlotUI : MonoBehaviour
{
    public int slotIndex;
    public HotbarManager hotbarManager;


    public void OnDrop(PointerEventData eventData)
    {
        InventorySlotUI draggedSlotUI = eventData.pointerDrag?.GetComponent<InventorySlotUI>();
        if (draggedSlotUI != null && draggedSlotUI.assignedSlot != null && !draggedSlotUI.assignedSlot.IsEmpty)
        {
            ItemData item = draggedSlotUI.assignedSlot.item;
            if (item.CanEquipToHotbar)
            {
                hotbarManager.SetItemInSlot(slotIndex, item);
            }
        }
    }
}

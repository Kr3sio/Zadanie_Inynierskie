using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [Header("slot UI elements")]
    public Image iconImage;
    public TextMeshProUGUI amountText;
    public GameObject lockedOverlay;

    [HideInInspector] public InventorySlot assignedSlot;

    private Transform originalParent;
    private Canvas mainCanvas;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        mainCanvas = GetComponentInParent<Canvas>();
        canvasGroup = iconImage.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = iconImage.gameObject.AddComponent<CanvasGroup>();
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
            iconImage.enabled = false;
            amountText.text = "";
        }
    }



    public void OnBeginDrag(PointerEventData eventData)
    {
        if (assignedSlot == null || assignedSlot.IsEmpty || !assignedSlot.item.CanEquipToHotbar) return;
        originalParent = iconImage.transform.parent;
        iconImage.transform.SetParent(mainCanvas.transform);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!canvasGroup)
        {
            iconImage.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        iconImage.transform.SetParent(originalParent);
        iconImage.transform.localPosition = Vector3.zero;
        canvasGroup.blocksRaycasts = true;
    }

   
}

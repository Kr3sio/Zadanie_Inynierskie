using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LightTransport;

public class HotbarManager : MonoBehaviour
{
    [SerializeField] private Player player;

    [Header("Bar Setting")]
    public int currentCapacity = 4;
    private const int MaxCapasity = 8;

    // Hotbar przechowuje pełne sloty (przedmiot + ilość), zupełnie jak ekwipunek
    public List<InventorySlot> hotbarSlots = new List<InventorySlot>();

    public delegate void OnHotbarUpdated();
    public OnHotbarUpdated onHotbarUpdated;

    private void Awake()
    {
        EnsureSlotsInitialized();
    }

    public void EnsureSlotsInitialized()
    {
        if (hotbarSlots == null)
        {
            hotbarSlots = new List<InventorySlot>();
        }

        while (hotbarSlots.Count < MaxCapasity)
        {
            hotbarSlots.Add(new InventorySlot());
        }
    }

    public void UgradeHotbar(int newCapacity)
    {
        if (newCapacity > MaxCapasity) newCapacity = MaxCapasity;
        if (newCapacity > currentCapacity)
        {
            currentCapacity = newCapacity;
            Debug.Log($"Pasek ulepszony! Nowa pojemność: {currentCapacity} miejsc");
            onHotbarUpdated?.Invoke();
        }
    }

    private Vector2 GetPlayerFacingDirection()
    {
        if (player == null) return Vector2.down;

        if (player.lastNonZeroMovement.sqrMagnitude > 0.001f)
        {
            return player.lastNonZeroMovement.normalized;
        }

        if (player.facingDir != 0)
        {
            return new Vector2(player.facingDir, 0f).normalized;
        }

        return Vector2.down;
    }

    public void UseSlot(int index)
    {
        if (index < 0 || index >= currentCapacity) return;
        EnsureSlotsInitialized();

        InventorySlot slot = hotbarSlots[index];
        Vector2 facing = GetPlayerFacingDirection();
        var context = new ItemUseContext(player, facing);
        if (!slot.IsEmpty)
        {
            Debug.Log($"Użyto itemu numer {index + 1} - {slot.item.itemName} (Ilość: {slot.amount})");

            if (slot.item.effect.TryExecute(context))
            {
                slot.amount--;
                if (slot.amount <= 0) slot.Clear();
                onHotbarUpdated?.Invoke();
            }

            
        }
        else
        {
            Debug.Log($"Slot {index + 1} jest pusty.");
        }
    }
}
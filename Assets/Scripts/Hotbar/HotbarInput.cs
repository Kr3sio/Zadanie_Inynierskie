using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarInput : MonoBehaviour
{
    private HotbarManager hotbarManager;
    void Start()
    {
        hotbarManager = GetComponent<HotbarManager>();
    }

    public void OnHotbar1(InputAction.CallbackContext context)
    {
        if (context.performed) hotbarManager.UseSlot(0);
    }

    public void OnHotbar2(InputAction.CallbackContext context)
    {
        if (context.performed) hotbarManager.UseSlot(1);
    }

    public void OnHotbar3(InputAction.CallbackContext context)
    {
        if (context.performed) hotbarManager.UseSlot(2);
    }

    public void OnHotbar4(InputAction.CallbackContext context)
    {
        if (context.performed) hotbarManager.UseSlot(3);
    }

    public void OnHotbar5(InputAction.CallbackContext context)
    {
        if (context.performed && hotbarManager.currentCapacity >= 5) hotbarManager.UseSlot(4);
    }

    public void OnHotbar6(InputAction.CallbackContext context)
    {
        if (context.performed && hotbarManager.currentCapacity >= 6) hotbarManager.UseSlot(5);
    }

    public void OnHotbar7(InputAction.CallbackContext context)
    {
        if (context.performed && hotbarManager.currentCapacity >= 7) hotbarManager.UseSlot(6);
    }

    public void OnHotbar8(InputAction.CallbackContext context)
    {
        if (context.performed && hotbarManager.currentCapacity >= 8) hotbarManager.UseSlot(7);
    }
}

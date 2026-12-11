using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(HotbarManager))]
public class HotbarInput : MonoBehaviour
{
    private HotbarManager hotbarManager;
    void Awake()
    {
        hotbarManager = GetComponent<HotbarManager>();
    }

    private void TryUse(int index)
    {
        if (hotbarManager == null) hotbarManager = GetComponent<HotbarManager>();
        if (hotbarManager == null) return;
        if (Time.timeScale == 0f) return;
        if (index < 0 || index >= hotbarManager.currentCapacity) return;

        hotbarManager.UseSlot(index);
    }

    public void OnHotbar1(InputValue value) { if (value.isPressed) TryUse(0); }
   

    public void OnHotbar2(InputValue value) { if (value.isPressed) TryUse(1); }


    public void OnHotbar3(InputValue value) { if (value.isPressed) TryUse(2); }


    public void OnHotbar4(InputValue value) { if (value.isPressed) TryUse(3); }

    public void OnHotbar5(InputValue value) { if (value.isPressed) TryUse(4); }


    public void OnHotbar6(InputValue value) { if (value.isPressed) TryUse(5); }


    public void OnHotbar7(InputValue value) { if (value.isPressed) TryUse(6); }


    public void OnHotbar8(InputValue value) { if (value.isPressed) TryUse(7); }

}

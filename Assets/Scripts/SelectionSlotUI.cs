using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SelectionSlotUI : MonoBehaviour
{
    [Header("Komponenty w ItemTemplate")]
    [SerializeField] private TextMeshProUGUI nameText; 
    [SerializeField] private Image iconImage;           
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void Setup(Sprite icon, string itemName, Action onClickAction)
    {
        if (iconImage != null) iconImage.sprite = icon;
        if (nameText != null) nameText.text = itemName;

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClickAction?.Invoke());
        }
    }
}
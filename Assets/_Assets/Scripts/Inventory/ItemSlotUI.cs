using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private Text quantityText;
    [SerializeField] private GameObject equippedBadge; // D?u "E" ho?c khung ?ang m?c n?u có

    private ItemSlotData slotData;
    private Action<ItemSlotData> onClicked;

    public void Setup(ItemSlotData data, Sprite icon, Action<ItemSlotData> clickCallback)
    {
        slotData = data;
        onClicked = clickCallback;

        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
        }

        if (quantityText != null)
        {
            // Th??ng ?? s? l??ng > 1 m?i hi?n s?, ?? trang b? = 1 có th? ?n s?
            quantityText.text = data.quantity > 1 ? data.quantity.ToString() : "";
        }
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClicked?.Invoke(slotData));
        }
    }
}
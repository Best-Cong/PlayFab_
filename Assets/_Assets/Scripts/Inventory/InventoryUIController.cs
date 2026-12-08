using System.Collections.Generic;
using UnityEngine;

public class InventoryUIController : MonoBehaviour
{
    [SerializeField] private ItemDatabase itemDatabase;
    [SerializeField] private Transform slotContainer;     // Ví dụ: Content của Grid Layout Group
    [SerializeField] private ItemSlotUI slotPrefab;      // 1 Prefab duy nhất chứa Button + Image

    private readonly List<GameObject> spawnedSlots = new List<GameObject>();
    private void OnEnable()
    {
        RefreshUI(PlayFabInventory.Instance.inventory.items);
    }
    public void RefreshUI(List<ItemSlotData> items)
    {
        // Xóa ô cũ trước khi vẽ lại
        foreach (var obj in spawnedSlots)
        {
            Destroy(obj);
        }
        spawnedSlots.Clear();

        if (items == null || slotPrefab == null || slotContainer == null) return;

        foreach (var slot in items)
        {
            ItemSlotUI ui = Instantiate(slotPrefab, slotContainer);
            spawnedSlots.Add(ui.gameObject);

            Sprite sprite = itemDatabase != null ? itemDatabase.GetById(slot.itemId)?.icon : null;
            ui.Setup(slot, sprite, OnSlotClicked);
        }
    }

    private void OnSlotClicked(ItemSlotData clickedItem)
    {
        Debug.Log($"Bấm vào item: {clickedItem.itemId}, số lượng: {clickedItem.quantity}");
        // Tại đây bạn có thể gọi dùng bình máu hoặc mặc/tháo trang bị
    }
}
using System;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class ItemSlotData
{
    public string itemId;     // Mã vật phẩm: "sword_01", "hp_potion"
    public string itemType;   // Loại: "Weapon", "Consumable", "Material"
    public int quantity;      // Số lượng
}

[Serializable]
public class InventorySaveData
{
    public List<ItemSlotData> items = new List<ItemSlotData>();
}

public class PlayFabInventory : MonoBehaviour
{
    public static PlayFabInventory Instance { get; private set; }
    [SerializeField] private Button saveBT;
    [SerializeField] private Button loadBT;

    [Header("Dữ liệu túi đồ hiện tại")]
    public InventorySaveData inventory = new InventorySaveData();

    private const string INVENTORY_KEY = "PlayerInventory";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ nguyên túi đồ khi chuyển sang Scene game chính
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (saveBT != null)
        {
            saveBT.onClick.RemoveAllListeners();
            saveBT.onClick.AddListener(SaveInventory);
        }
        if (loadBT != null)
        {
            loadBT.onClick.RemoveAllListeners();
            loadBT.onClick.AddListener(() => LoadInventory());
        }
    }
    // 1. Tải túi đồ từ PlayFab (Gọi ngay sau khi Login thành công)
    public void LoadInventory(Action onLoaded = null)
    {
        var request = new GetUserDataRequest
        {
            Keys = new List<string> { INVENTORY_KEY }
        };

        PlayFabClientAPI.GetUserData(request,
            result =>
            {
                if (result.Data != null && result.Data.TryGetValue(INVENTORY_KEY, out var record) && !string.IsNullOrEmpty(record.Value))
                {
                    inventory = JsonUtility.FromJson<InventorySaveData>(record.Value) ?? new InventorySaveData();
                    Debug.Log($"[Inventory] Đã tải {inventory.items.Count} loại vật phẩm.");
                }
                else
                {
                    inventory = new InventorySaveData();
                    Debug.Log("[Inventory] Tài khoản mới, khởi tạo túi đồ trống.");
                }

                onLoaded?.Invoke();
            },
            error => Debug.LogError($"[Inventory] Lỗi tải đồ: {error.GenerateErrorReport()}")
        );
    }

    // 2. Lưu túi đồ lên PlayFab
    public void SaveInventory()
    {
        string json = JsonUtility.ToJson(inventory);

        var request = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                { INVENTORY_KEY, json }
            }
        };

        PlayFabClientAPI.UpdateUserData(request,
            result => Debug.Log("[Inventory] Đã lưu túi đồ lên PlayFab!"),
            error => Debug.LogError($"[Inventory] Lỗi lưu đồ: {error.GenerateErrorReport()}")
        );
    }

    // 3. Thêm / Trừ vật phẩm và tự động lưu
    public void AddItem(string itemId, string itemType, int amount, bool autoSave = true)
    {
        var existing = inventory.items.Find(x => x.itemId == itemId);

        if (existing != null)
        {
            existing.quantity += amount;
            if (existing.quantity <= 0)
            {
                inventory.items.Remove(existing);
            }
        }
        else if (amount > 0)
        {
            inventory.items.Add(new ItemSlotData
            {
                itemId = itemId,
                itemType = itemType,
                quantity = amount
            });
        }

        if (autoSave)
        {
            SaveInventory();
        }
    }
}
using FishNet;
using FishNet.Connection;
using FishNet.Transporting;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.ServerModels;
using System.Collections.Generic;
using UnityEngine;

public class ServerPlayFabSaveManager : MonoBehaviour
{
    public static ServerPlayFabSaveManager Instance { get; private set; }

    private class PlayerSaveSession
    {
        public string playFabId;
        public string statsJson;
        public string inventoryJson;
        public bool isDirty;
        public float nextSaveTime;
    }

    // Key: FishNet conn.ClientId
    private readonly Dictionary<int, PlayerSaveSession> sessions = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnRemoteConnectionState += OnRemoteConnectionState;
    }

    private void OnDisable()
    {
        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.OnRemoteConnectionState -= OnRemoteConnectionState;
    }

    // 1. Đăng ký người chơi vào bộ quản lý của Server sau khi xác thực SessionTicket thành công
    public void RegisterPlayer(int clientId, string playFabId, string initialStatsJson, string initialInventoryJson)
    {
        sessions[clientId] = new PlayerSaveSession
        {
            playFabId = playFabId,
            statsJson = initialStatsJson,
            inventoryJson = initialInventoryJson,
            isDirty = false,
            nextSaveTime = Time.time + 60f
        };
    }

    // 2. Các hệ thống gameplay trên Server (Shop, Quái, Nhiệm vụ) gọi hàm này khi dữ liệu thay đổi
    public void UpdatePlayerSnapshot(int clientId, string statsJson, string inventoryJson, bool saveImmediately)
    {
        if (!sessions.TryGetValue(clientId, out var session)) return;

        session.statsJson = statsJson;
        session.inventoryJson = inventoryJson;
        session.isDirty = true;

        if (saveImmediately)
        {
            // Gom giao dịch liên tiếp trong 1.5s rồi lưu ngay (tránh mất đồ khi mua/cường hóa)
            session.nextSaveTime = Mathf.Min(session.nextSaveTime, Time.time + 1.5f);
        }
    }

    private void Update()
    {
        if (!InstanceFinder.IsServerStarted || sessions.Count == 0) return;

        float now = Time.time;
        foreach (var kvp in sessions)
        {
            var session = kvp.Value;
            if (session.isDirty && now >= session.nextSaveTime)
            {
                FlushSessionToPlayFab(session);
            }
        }
    }

    // 3. Tự động lưu lần cuối khi Client thoát / rớt mạng
    private void OnRemoteConnectionState(NetworkConnection conn, RemoteConnectionStateArgs args)
    {
        if (args.ConnectionState == RemoteConnectionState.Stopped)
        {
            if (sessions.TryGetValue(conn.ClientId, out var session))
            {
                if (session.isDirty)
                {
                    FlushSessionToPlayFab(session);
                }
                sessions.Remove(conn.ClientId);
            }
        }
    }

    // 4. Lưu toàn bộ người chơi đang online nếu Host/Server tắt chủ động
    private void OnApplicationQuit()
    {
        if (!InstanceFinder.IsServerStarted) return;

        foreach (var kvp in sessions)
        {
            if (kvp.Value.isDirty)
            {
                FlushSessionToPlayFab(kvp.Value);
            }
        }
    }

    private void FlushSessionToPlayFab(PlayerSaveSession session)
    {
        session.isDirty = false;
        session.nextSaveTime = Time.time + 60f;

        // Chụp bản sao cục bộ trước khi gửi request bất đồng bộ
        string targetId = session.playFabId;
        string stats = session.statsJson;
        string inv = session.inventoryJson;

        var request = new PlayFab.ServerModels.UpdateUserDataRequest
        {
            PlayFabId = targetId,
            Data = new Dictionary<string, string>
            {
                { "PlayerStats", stats },
                { "InventoryData", inv }
            }
        };

        PlayFabServerAPI.UpdateUserData(
            request,
            result => Debug.Log($"[ServerSave] Đã lưu PlayFab cho {targetId}"),
            error =>
            {
                Debug.LogError($"[ServerSave] Lỗi lưu {targetId}: {error.GenerateErrorReport()}");
                // Đánh dấu lưu lại nếu session còn tồn tại
                session.isDirty = true;
                session.nextSaveTime = Time.time + 5f;
            }
        );
    }
}
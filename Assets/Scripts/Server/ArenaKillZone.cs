using UnityEngine;
using Mirror;

public class ArenaKillZone : NetworkBehaviour
{
    [Header("Отладка")]
    public bool showDebug = true;

    // Ссылка на логику карты
    private LobbyGameLoop parentLoop;

    void Start()
    {
        // Ищем скрипт управления в родительском объекте (MapInstance)
        parentLoop = GetComponentInParent<LobbyGameLoop>();

        if (parentLoop == null)
        {
            Debug.LogError($"❌ ОШИБКА: ArenaKillZone не нашла LobbyGameLoop в родителях! Проверь иерархию префаба карты.");
        }
    }

    // Используем OnTriggerEnter (для Trigger коллайдера)
    void OnTriggerEnter(Collider other)
    {
        // Логика смерти должна работать ТОЛЬКО на сервере
        if (!NetworkServer.active) return;

        // Ищем контроллер боя на упавшем объекте
        PlayerBattleController player = other.GetComponent<PlayerBattleController>();

        if (player != null)
        {
            if (showDebug) Debug.Log($"💀 Игрок {other.name} попал в зону смерти!");

            if (parentLoop != null)
            {
                // Телепортируем игрока на точку ожидания ЭТОЙ карты
                player.RpcSetLobbyMode(parentLoop.waitingSpawnPoint.position);

                if (showDebug) Debug.Log($"✅ Игрок возвращен в лобби.");
            }
            else
            {
                Debug.LogError("❌ Некуда возвращать игрока: parentLoop не найден!");
            }
        }
    }
}
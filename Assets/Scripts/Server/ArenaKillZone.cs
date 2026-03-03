using UnityEngine;
using Mirror;

public class ArenaKillZone : NetworkBehaviour
{
    // Ссылка на контроллер этого лобби (находится в родителе префаба)
    private LobbyGameLoop parentLoop;

    void Start()
    {
        // Ищем скрипт в родительском объекте (MapInstance)
        parentLoop = GetComponentInParent<LobbyGameLoop>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!NetworkServer.active) return; // Только сервер

        var player = other.GetComponent<PlayerBattleController>();
        if (player != null && parentLoop != null)
        {
            // Возвращаем игрока на точку ожидания именно ЭТОЙ карты
            player.RpcSetLobbyMode(parentLoop.waitingSpawnPoint.position);
        }
    }

}
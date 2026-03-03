using UnityEngine;
using Mirror;

public class MyNetworkManager : NetworkManager
{
    public LobbySystem lobbySystem;

    public override void Awake()
    {
        base.Awake();
        lobbySystem = GetComponent<LobbySystem>();
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        // 1. По умолчанию спавним в нулях
        Vector3 spawnPos = Vector3.zero;
        int lobbyId = 0;

        // 2. Если есть система лобби, спрашиваем координаты у неё
        if (lobbySystem != null)
        {
            // Получаем ID свободного лобби
            lobbyId = lobbySystem.GetAvailableLobbyId();

            // Убеждаемся, что карта для этого лобби существует
            // (Если нет — LobbySystem её создаст и вернет нам позицию спавна)
            spawnPos = lobbySystem.EnsureMapAndGetSpawnPoint(lobbyId);
        }

        // 3. Создаем игрока СРАЗУ в нужном месте
        GameObject player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);

        // 4. Добавляем в сеть
        NetworkServer.AddPlayerForConnection(conn, player);

        // 5. Регистрируем игрока в логике лобби
        if (lobbySystem != null)
        {
            lobbySystem.OnPlayerConnected(conn, player, lobbyId);
        }
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        if (lobbySystem != null)
        {
            lobbySystem.OnPlayerDisconnected(conn);
        }
        base.OnServerDisconnect(conn);
    }
}
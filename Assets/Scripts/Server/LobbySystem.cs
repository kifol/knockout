using UnityEngine;
using Mirror;
using System.Collections.Generic;

public class LobbySystem : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject mapPrefab;
    public int maxPlayersPerLobby = 8;
    public Vector3 lobbyDistance = new Vector3(5000, 0, 0);

    public Dictionary<int, LobbyGameLoop> activeLobbies = new Dictionary<int, LobbyGameLoop>();

    // --- МЕТОД 1: Найти ID свободного лобби ---
    public int GetAvailableLobbyId()
    {
        int id = 0;
        while (true)
        {
            if (activeLobbies.ContainsKey(id))
            {
                if (activeLobbies[id].playersInLobby.Count < maxPlayersPerLobby)
                    return id;
            }
            else
            {
                return id; // Лобби еще нет, значит оно свободно
            }
            id++;
        }
    }

    // --- МЕТОД 2: Создать карту (если надо) и вернуть точку спавна ---
    public Vector3 EnsureMapAndGetSpawnPoint(int lobbyId)
    {
        // Если карты нет — создаем
        if (!activeLobbies.ContainsKey(lobbyId))
        {
            SpawnLobbyMap(lobbyId);
        }

        // Берем точку ожидания из скрипта карты
        if (activeLobbies.ContainsKey(lobbyId))
        {
            LobbyGameLoop loop = activeLobbies[lobbyId];
            if (loop.waitingSpawnPoint != null)
            {
                return loop.waitingSpawnPoint.position;
            }
        }

        // Если что-то пошло не так, возвращаем расчетную позицию
        return lobbyId * lobbyDistance;
    }

    // --- МЕТОД 3: Регистрация игрока после спавна ---
    public void OnPlayerConnected(NetworkConnectionToClient conn, GameObject playerObj, int lobbyId)
    {
        LobbyGameLoop gameLoop = activeLobbies[lobbyId];
        PlayerBattleController battleController = playerObj.GetComponent<PlayerBattleController>();

        if (battleController != null && gameLoop != null)
        {
            // Добавляем в список
            gameLoop.AddPlayer(battleController);

            // Записываем ID (для Interest Management)
            PlayerLobbyInfo info = playerObj.GetComponent<PlayerLobbyInfo>();
            if (info != null) info.lobbyId = lobbyId;
        }

        Debug.Log($"Игрок {conn.connectionId} успешно зашел в Лобби {lobbyId}");
    }

    public void OnPlayerDisconnected(NetworkConnectionToClient conn)
    {
        if (conn.identity != null)
        {
            PlayerBattleController battleController = conn.identity.GetComponent<PlayerBattleController>();
            if (battleController != null && battleController.currentLobby != null)
            {
                battleController.currentLobby.RemovePlayer(battleController);
            }
        }
    }

    void SpawnLobbyMap(int id)
    {
        Vector3 position = id * lobbyDistance;
        GameObject map = Instantiate(mapPrefab, position, Quaternion.identity);
        NetworkServer.Spawn(map);

        LobbyGameLoop loop = map.GetComponent<LobbyGameLoop>();
        if (loop != null) activeLobbies.Add(id, loop);
    }
}
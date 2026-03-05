using UnityEngine;
using Mirror;
using System.Collections;
using System.Collections.Generic;

public enum GameState
{
    Lobby,      // Игроки ждут
    BattleAim,  // 5 секунд на выбор направления
    BattleMove  // Время, когда игроки катятся по льду
}

public class LobbyGameLoop : NetworkBehaviour
{
    [Header("Настройки Раунда")]
    public float lobbyTime = 20f;
    public float aimTime = 5f;
    public float moveTime = 5f;

    [Header("Ссылки внутри префаба")]
    // Важно: перетаскивай сюда объекты, которые находятся ВНУТРИ этого же префаба
    public Transform waitingSpawnPoint; // Точка ожидания
    public Transform arenaCenter;       // Центр льда
    public float arenaRadius = 10f;

    [SyncVar] public GameState currentState = GameState.Lobby;
    [SyncVar] public float timer;

    // Список игроков ТОЛЬКО в этой комнате
    public List<PlayerBattleController> playersInLobby = new List<PlayerBattleController>();

    public override void OnStartServer()
    {
        // Запускаем цикл игры сразу, как только карта появилась
        StartCoroutine(GameLoop());
    }

    // Добавить игрока в этот матч
    public void AddPlayer(PlayerBattleController player)
    {
        // 1. Добавляем в локальный список
        playersInLobby.Add(player);

        // 2. --- ВАЖНОЕ ДОБАВЛЕНИЕ ---
        // Сообщаем игроку: "Я твой менеджер!"
        player.currentLobby = this;

        // 3. Отправляем на точку спавна
        player.RpcSetLobbyMode(waitingSpawnPoint.position);

    }

    // Убрать игрока
    public void RemovePlayer(PlayerBattleController player)
    {
        if (playersInLobby.Contains(player))
            playersInLobby.Remove(player);
    }

    IEnumerator GameLoop()
    {
        while (true)
        {
            // 1. ЛОББИ
            currentState = GameState.Lobby;
            timer = lobbyTime;
            ResetAllToWaiting(); // Вернуть всех на базу

            while (timer > 0)
            {
                yield return new WaitForSeconds(1f);
                timer--; // <-- Уменьшается ли таймер здесь?
            }


            // 2. ТЕЛЕПОРТ НА АРЕНУ
            TeleportToArena();

            // БОЙ
            for (int i = 0; i < 3; i++)
            {
                // ФАЗА 1: ПРИЦЕЛИВАНИЕ
                currentState = GameState.BattleAim;
                timer = aimTime;

                // Говорим всем: "Приготовьтесь!"
                foreach (var p in playersInLobby) if (p) p.RpcStartAiming();

                while (timer > 0) { yield return new WaitForSeconds(1f); timer--; }

                // ФАЗА 2: ПОЛЕТ
                currentState = GameState.BattleMove;
                timer = moveTime;

                // Говорим всем: "Полетели!"
                foreach (var p in playersInLobby) if (p) p.RpcLaunch();// RpcLaunch();

                while (timer > 0) { yield return new WaitForSeconds(1f); timer--; }
            }
        }
    }

    void ResetAllToWaiting()
    {
        foreach (var p in playersInLobby)
        {
            if (p != null) p.RpcSetLobbyMode(waitingSpawnPoint.position);
        }
    }

    void TeleportToArena()
    {
        foreach (var p in playersInLobby)
        {
            if (p != null)
            {
                Vector2 rnd = Random.insideUnitCircle * arenaRadius;
                // Спавним относительно центра арены ЭТОЙ карты
                Vector3 pos = arenaCenter.position + new Vector3(rnd.x, 2f, rnd.y);
                p.ServerTeleport(pos);
            }
        }
    }

}
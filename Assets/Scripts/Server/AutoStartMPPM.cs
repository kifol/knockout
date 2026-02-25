using Mirror;
using System.Linq; // <--- ВАЖНО: Добавили эту библиотеку для работы .Contains()
 // Убедись, что этот пакет установлен
using UnityEngine;

public class AutoStartMPPM : MonoBehaviour
{
    // Задержка, чтобы Mirror успел проинициализироваться
    public float delay = 0.5f;

    void Start()
    {
#if UNITY_EDITOR
        Invoke(nameof(DecideMode), delay);
#endif
    }

    void DecideMode()
    {
        // Получаем теги текущего окна редактора
        //var tags = Unity.Multiplayer.PlayMode.CurrentPlayer.Tags;

        // Проверяем, есть ли среди тегов "MainEditor"
        // (Теперь .Contains работает благодаря System.Linq)
        if (Unity.Multiplayer.PlayMode.CurrentPlayer.IsMainEditor)
        {
            if (!NetworkServer.active)
            {
                Debug.Log("👑 Я Главный Редактор: Запускаю СЕРВЕР...");
                // Запускаем как Server Only (так как WebGL клиент не может быть хостом)
                NetworkManager.singleton.StartServer();
            }
        }
        else
        {
            // Если тега MainEditor нет — значит мы в виртуальном окне (Клон)
            if (!NetworkClient.active)
            {
                Debug.Log("🎮 Я Виртуальный Игрок: Подключаюсь к серверу...");
                NetworkManager.singleton.networkAddress = "localhost";
                NetworkManager.singleton.StartClient();
            }
        }
    }
}
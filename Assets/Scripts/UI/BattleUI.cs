using UnityEngine;
using TMPro;

public class BattleUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI stateText;
    public LobbyGameLoop gameManager; // Перетащи в инспекторе, если он на сцене

    void Update()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<LobbyGameLoop>();
        if (gameManager == null) return;

        timerText.text = Mathf.Ceil(gameManager.timer).ToString();

        switch (gameManager.currentState)
        {
            case GameState.Lobby:
                stateText.text = "ОЖИДАНИЕ БОЯ";
                break;
            case GameState.BattleAim:
                stateText.text = "ВЫБИРАЙ СИЛУ!";
                break;
            case GameState.BattleMove:
                stateText.text = "БОЙ!";
                break;
        }
    }
}
using Mirror;

public class PlayerLobbyInfo : NetworkBehaviour
{
    // SyncVar не обязателен, если клиенту не нужно знать номер комнаты,
    // но пригодится для отладки
    [SyncVar]
    public int lobbyId = 0;
}
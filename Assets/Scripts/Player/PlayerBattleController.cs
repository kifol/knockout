using UnityEngine;
using Mirror;
using UnityEngine.InputSystem;
using YG;

public class PlayerBattleController : NetworkBehaviour
{
    [Header("Настройки")]
    public float maxSpeed = 30f;
    public float friction = 1.5f;
    public float rotationSpeed = 150f;

    [Header("Физика удара")]
    public float hitTransferPower = 0.8f; // Сколько силы передается жертве (0.8 = 80%)
    public float hitBounceSelf = 0.5f;    // Насколько сильно отскакиваю я сам
    public float hitCooldown = 0.2f;      // Задержка между ударами (чтобы не спамить сеть)

    [Header("Ссылки")]
    [SyncVar]
    public LobbyGameLoop currentLobby;
    public CapsuleCollider barrierCollider;

    private CharacterController cc;
    private PlayerMovement movementScript;

    // Состояние
    private bool isAiming = false;
    private bool isSliding = false;
    private float aimPower = 1f;
    [SyncVar] private Vector3 syncAimDir;

    private Vector3 slideVelocity;
    private float lastHitTime; // Таймер для кулдауна ударов

    [Header("UI")]
    public GameObject hudPrefab; // Сюда перетащи префаб PlayerHUD
    private PlayerHUD myHUD;     // Ссылка на созданный интерфейс
    private bool isEliminated = false;


    void Start()
    {
        cc = GetComponent<CharacterController>();
        movementScript = GetComponent<PlayerMovement>();
        SetupColliders();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        SetupColliders();
    }

    void SetupColliders()
    {
        if (isLocalPlayer)
        {
            if (cc) cc.enabled = true;
            if (barrierCollider) barrierCollider.enabled = false;
        }
        else
        {
            if (cc) cc.enabled = false;
            if (barrierCollider) barrierCollider.enabled = true;
            if (movementScript) movementScript.enabled = false;
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        if (isSliding) HandleSliding();

        // Обновляем текст статуса каждый кадр (или можно через события, но так проще)
        UpdateStatusUI();

        if (isAiming) HandleAiming();
    }

    // --- ФИЗИКА СКОЛЬЖЕНИЯ ---
    void HandleSliding()
    {
        if (slideVelocity.magnitude > 0.1f)
        {
            cc.Move(slideVelocity * Time.deltaTime);
            cc.Move(Vector3.down * 10f * Time.deltaTime); // Гравитация
            slideVelocity = Vector3.Lerp(slideVelocity, Vector3.zero, friction * Time.deltaTime);
        }
        else
        {
            slideVelocity = Vector3.zero;
        }
    }

    public override void OnStartLocalPlayer()
    {
        // Создаем UI только для себя
        if (hudPrefab != null)
        {
            GameObject uiObj = Instantiate(hudPrefab);
            myHUD = uiObj.GetComponent<PlayerHUD>();

            // Сразу скрываем, пока не начался режим прицеливания
            myHUD.SetVisible(false);
        }

        // ... остальной код (загрузка скина и т.д.) ...
    }

    // Важно: Удаляем UI, если игрок уничтожен
    void OnDestroy()
    {
        if (myHUD != null) Destroy(myHUD.gameObject);

        // ... удаление из лобби ...
    }



    // --- ГЛАВНАЯ ЛОГИКА СТОЛКНОВЕНИЙ ---
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Проверяем, что мы скользим, удар сильный и прошло время с прошлого удара
        if (isSliding && slideVelocity.magnitude > 2f && Time.time > lastHitTime + hitCooldown)
        {
            // Проверяем, врезались ли мы в ДРУГОГО ИГРОКА
            // (Ищем NetworkIdentity на том, в кого врезались)
            NetworkIdentity victimIdentity = hit.gameObject.GetComponent<NetworkIdentity>();

            if (victimIdentity != null)
            {
                // ЭТО ИГРОК!
                lastHitTime = Time.time;
                HandlePlayerCollision(hit, victimIdentity);

                // --- ДОБАВЛЕНО: МГНОВЕННЫЙ ВИЗУАЛЬНЫЙ ЭФФЕКТ ---
                // Мы не можем использовать CharacterController, так как он выключен у врага.
                // Поэтому двигаем его Transform напрямую.

                // Рассчитываем вектор небольшого визуального отскока
                Vector3 visualPush = slideVelocity.normalized * 0.2f; // 0.2 метра достаточно для эффекта удара

                // Просто прибавляем к позиции
                hit.gameObject.transform.position += visualPush;

            }
            // Иначе это СТЕНА
            else if (Mathf.Abs(hit.normal.y) < 0.5f) // Если это не пол
            {
                // От стены просто отскакиваем
                slideVelocity = Vector3.Reflect(slideVelocity, hit.normal) * 0.8f;
            }
        }
    }

    void HandlePlayerCollision(ControllerColliderHit hit, NetworkIdentity victim)
    {
        // 1. Рассчитываем вектор удара
        // Вектор от меня к жертве (направление толчка)
        Vector3 pushDirection = slideVelocity.normalized;

        // Сила моего удара
        float myImpactSpeed = slideVelocity.magnitude;

        // 2. ВЛИЯНИЕ НА ЖЕРТВУ (СЕТЬ)
        // Какую скорость мы передадим жертве?
        Vector3 forceToVictim = pushDirection * (myImpactSpeed * hitTransferPower);

        // Отправляем команду на сервер: "Пни этого игрока!"
        CmdPushPlayer(victim, forceToVictim);

        // 3. ВЛИЯНИЕ НА МЕНЯ (ЛОКАЛЬНО)
        // Я должен потерять скорость (передача энергии) и немного отскочить

        // Остаток моей скорости после передачи энергии
        float remainingSpeed = myImpactSpeed * (1f - hitTransferPower);

        // Отражаем остаток скорости от нормали удара (чтобы не пролететь сквозь)
        // hit.normal смотрит ОТ жертвы НА меня
        Vector3 bounceDirection = Vector3.Reflect(pushDirection, hit.normal);

        // Применяем новую скорость
        slideVelocity = bounceDirection * remainingSpeed * hitBounceSelf;

        Debug.Log($"УДАР! Передал {forceToVictim.magnitude} силы, осталось {slideVelocity.magnitude}");
    }

    // --- СЕТЕВАЯ МАГИЯ ---

    // Добавь channel = Channels.Unreliable
    [Command(channel = Channels.Unreliable)]
    void CmdPushPlayer(NetworkIdentity victim, Vector3 force)
    {
        // Сервер получил просьбу пнуть игрока.
        // Теперь сервер должен найти этого игрока и сказать ЕГО клиенту применить силу.

        // TargetRpc работает только если вызвать его на объекте жертвы
        // Нам нужно найти компонент PlayerBattleController на жертве
        PlayerBattleController victimScript = victim.GetComponent<PlayerBattleController>();

        if (victimScript != null)
        {
            // Отправляем личное сообщение жертве
            victimScript.TargetAddForce(victim.connectionToClient, force);
        }
    }

    // Здесь тоже Unreliable
    [TargetRpc(channel = Channels.Unreliable)]
    public void TargetAddForce(NetworkConnection target, Vector3 force)
    {
        // ЭТОТ КОД ВЫПОЛНЯЕТСЯ НА КОМПЬЮТЕРЕ ЖЕРТВЫ
        // Жертва была спокойна, и тут ей прилетает пинок из сети

        Debug.Log("МЕНЯ ПНУЛИ!");

        // Если жертва стояла - она начнет двигаться.
        // Если двигалась - вектор удара сложится с её движением (реалистичная физика!)
        slideVelocity += force;

        // Включаем флаг скольжения, если он был выключен (на всякий случай)
        isSliding = true;
    }

    // --- ОСТАЛЬНЫЕ МЕТОДЫ (Aiming, RPCs...) ---

    void HandleAiming()
    {
        float inputX = 0;
        float inputY = 0;

        // 1. ПОЛУЧАЕМ ВВОД (МОБИЛКА)
        if (YG2.envir.isMobile && MobileInputController.Instance != null)
        {
            inputX = MobileInputController.Instance.moveInput.x;
            inputY = MobileInputController.Instance.moveInput.y;
        }
        // 2. ПОЛУЧАЕМ ВВОД (ПК - NEW INPUT SYSTEM)
        else if (Keyboard.current != null)
        {
            // Вращение (A/D или Стрелки)
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputX = -1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputX = 1;

            // Сила (Q/E или Стрелки)
            if (Keyboard.current.eKey.isPressed || Keyboard.current.upArrowKey.isPressed) inputY = 1;
            if (Keyboard.current.qKey.isPressed || Keyboard.current.downArrowKey.isPressed) inputY = -1;
        }

        // 3. ПРИМЕНЯЕМ ВРАЩЕНИЕ
        float rot = inputX * rotationSpeed * Time.deltaTime;
        transform.Rotate(0, rot, 0);

        // 4. ПРИМЕНЯЕМ СИЛУ (Двигаем ползунок)
        // inputY = 1 (увеличить), -1 (уменьшить)
        float powerChange = inputY * 5f * Time.deltaTime;
        aimPower = Mathf.Clamp(aimPower + powerChange, 1f, 10f);

        // --- ОБНОВЛЕНИЕ UI ---
        // Если у нас создан HUD, передаем туда новое значение
        if (myHUD != null)
        {
            myHUD.UpdatePower(aimPower); // Обновляем ползунок

            // Если ползунок скрыт (баг старта), принудительно показываем
            myHUD.SetVisible(true);
        }

        // 5. ОТПРАВЛЯЕМ НА СЕРВЕР
        if (isLocalPlayer)
        {
            CmdUpdateAim(transform.forward, aimPower);
        }


    }

    [Command]
    void CmdUpdateAim(Vector3 dir, float power)
    {
        syncAimDir = dir;
        aimPower = power;
    }

    [ClientRpc]
    public void RpcStartAiming()
    {
        isSliding = false;
        slideVelocity = Vector3.zero;
        if (movementScript) movementScript.enabled = false;

        SetupColliders(); // Обновляем состояние

        if (isLocalPlayer) isAiming = true;

        if (isLocalPlayer && myHUD != null)
        {
            myHUD.SetVisible(true); // ПОКАЗЫВАЕМ ПОЛЗУНОК
            myHUD.UpdatePower(aimPower); // Сразу ставим текущее значение
        }

    }

    [ClientRpc]
    public void RpcLaunch()
    {
        if (!isLocalPlayer) return;

        isAiming = false;
        isSliding = true;

        if (movementScript) movementScript.enabled = false;
        if (cc) cc.enabled = true;
        if (barrierCollider) barrierCollider.enabled = false;

        float speed = (aimPower / 10f) * maxSpeed;
        Vector3 dir = syncAimDir == Vector3.zero ? transform.forward : syncAimDir;

        slideVelocity = dir * speed;

        if (isLocalPlayer && myHUD != null)
        {
            myHUD.SetVisible(false); // СКРЫВАЕМ ПОЛЗУНОК
        }

    }

    [Server] public void ServerTeleport(Vector3 pos) { RpcTeleport(pos); }

    [ClientRpc]
    public void RpcTeleport(Vector3 pos)
    {
        if (cc) cc.enabled = false;
        transform.position = pos;
        SetupColliders();
    }

    [ClientRpc]
    public void RpcSetLobbyMode(Vector3 pos)
    {
        isAiming = false;
        isSliding = false;
        if (cc) cc.enabled = false;
        transform.position = pos;
        SetupColliders();

        if (isLocalPlayer)
        {
            if (movementScript) movementScript.enabled = true;
            if (cc) cc.enabled = true;
        }

        if (isLocalPlayer && myHUD != null)
        {
            myHUD.SetVisible(false); // Убеждаемся, что в лобби его нет
        }

        // --- НОВАЯ ЛОГИКА СТАТУСА ---
        if (currentLobby != null)
        {
            // Если меня вернули на спавн, А игра всё еще идет (BattleAim или BattleMove)
            // Значит, я упал и умер.
            if (currentLobby.currentState != GameState.Lobby)
            {
                isEliminated = true;
            }
            // Если сейчас состояние Lobby, значит isEliminated сбросится само в Update
        }


    }

    // --- НОВЫЙ МЕТОД: Логика текста ---
    void UpdateStatusUI()
    {
        // 1. Проверка на наличие ссылок
        if (myHUD == null) return;

        if (currentLobby == null)
        {
            myHUD.UpdateStatusText("ЗАГРУЗКА...");
            return;
        }

        // 2. САМЫЙ ГЛАВНЫЙ ПРИОРИТЕТ: ЛОББИ
        // Если сервер говорит, что сейчас перерыв — мы показываем таймер, даже если игрок "мертв"
        if (currentLobby.currentState == GameState.Lobby)
        {
            // Сбрасываем флаг проигрыша (так как скоро новая игра)
            isEliminated = false;

            // Красиво форматируем время (без дробей)
            int time = Mathf.CeilToInt(currentLobby.timer);
            myHUD.UpdateStatusText($"ОЖИДАНИЕ: {time}");

            // Прячем ползунок силы в лобби
            if (myHUD.powerSlider) myHUD.powerSlider.gameObject.SetActive(false);

            return; // ВАЖНО: Выходим из метода, чтобы код ниже не сработал
        }

        // 3. Если игра началась, проверяем: "Я проиграл?"
        if (isEliminated)
        {
            myHUD.UpdateStatusText("ВЫ УПАЛИ!");
            if (myHUD.powerSlider) myHUD.powerSlider.gameObject.SetActive(false);
            return; // Выходим
        }

        // 4. Если я жив и игра идет
        if (currentLobby.currentState == GameState.BattleAim)
        {
            int time = Mathf.CeilToInt(currentLobby.timer);
            myHUD.UpdateStatusText($"ПРИЦЕЛ: {time}");
            if (myHUD.powerSlider) myHUD.powerSlider.gameObject.SetActive(true);
        }
        else if (currentLobby.currentState == GameState.BattleMove)
        {
            int time = Mathf.CeilToInt(currentLobby.timer);
            myHUD.UpdateStatusText($"БОЙ: {time}");
            if (myHUD.powerSlider) myHUD.powerSlider.gameObject.SetActive(false);
        }

    }
}
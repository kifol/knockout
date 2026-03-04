using UnityEngine;
using Mirror;
using UnityEngine.InputSystem;
using YG;

public class PlayerBattleController : NetworkBehaviour
{
    [Header("Настройки")]
    public float maxSpeed = 30f;
    public float friction = 1.5f;
    public float bounceForce = 0.8f; // 1 = упругий отскок, 0.5 = теряет скорость
    public float rotationSpeed = 150f;

    [Header("Ссылки")]
    public LobbyGameLoop currentLobby;

    // Сюда перетащи Capsule Collider в инспекторе!
    public CapsuleCollider barrierCollider;

    private CharacterController cc;
    private PlayerMovement movementScript;

    // Состояние
    private bool isAiming = false;
    private bool isSliding = false;
    private float aimPower = 1f;
    [SyncVar] private Vector3 syncAimDir;

    private Vector3 slideVelocity;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        movementScript = GetComponent<PlayerMovement>();

        // --- ГЛАВНАЯ МАГИЯ СТОЛКНОВЕНИЙ ---
        SetupColliders();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        SetupColliders();
    }

    // Этот метод решает, кто твердый, а кто двигается
    void SetupColliders()
    {
        if (isLocalPlayer)
        {
            // Я - Игрок. Мне нужно двигаться.
            if (cc) cc.enabled = true;

            // Мой барьер мне не нужен (он будет мешать моему контроллеру)
            if (barrierCollider) barrierCollider.enabled = false;
        }
        else
        {
            // Это враг. Выключаем ему мозги (CC), чтобы не лагал NetworkTransform.
            if (cc) cc.enabled = false;

            // Но включаем ему ТЕЛО (Барьер), чтобы я мог в него врезаться!
            if (barrierCollider) barrierCollider.enabled = true;

            // Выключаем скрипты движения врагу
            if (movementScript) movementScript.enabled = false;
        }
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        if (isSliding) HandleSliding();
        if (isAiming) HandleAiming();
    }

    // --- ФИЗИКА ОТСКОКА ---
    // Этот метод вызывается Unity автоматически, когда CharacterController во что-то врезается
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Проверяем, что мы сейчас скользим и удар достаточно сильный
        if (isSliding && slideVelocity.magnitude > 0.5f)
        {
            // hit.normal - это вектор "отражения" от стены/игрока
            // Проверяем, что мы врезались в стену или игрока (а не в пол)
            // Если нормаль почти горизонтальная (y близко к 0), значит это стена/игрок
            if (Mathf.Abs(hit.normal.y) < 0.5f)
            {
                // Математика бильярда: Отражаем вектор скорости
                slideVelocity = Vector3.Reflect(slideVelocity, hit.normal);

                // Теряем немного энергии при ударе (bounciness)
                slideVelocity *= bounceForce;

                Debug.Log($"БЕМС! Врезались в {hit.gameObject.name}");
            }
        }
    }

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

    void HandleAiming()
    {
        float inputX = 0; float inputY = 0;

        if (YG2.envir.isMobile && MobileInputController.Instance != null)
        {
            inputX = MobileInputController.Instance.moveInput.x;
            inputY = MobileInputController.Instance.moveInput.y;
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputX = -1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputX = 1;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) inputY = 1;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) inputY = -1;
        }

        transform.Rotate(0, inputX * rotationSpeed * Time.deltaTime, 0);
        aimPower = Mathf.Clamp(aimPower + (inputY * 5f * Time.deltaTime), 1f, 10f);

        if (isLocalPlayer) CmdUpdateAim(transform.forward, aimPower);
    }

    [Command]
    void CmdUpdateAim(Vector3 dir, float power)
    {
        syncAimDir = dir;
        aimPower = power;
    }

    // --- RPC ---

    [ClientRpc]
    public void RpcStartAiming()
    {
        isSliding = false;
        slideVelocity = Vector3.zero;

        if (movementScript) movementScript.enabled = false;

        // Обновляем состояние коллайдеров
        SetupColliders();

        if (isLocalPlayer) isAiming = true;
    }

    [ClientRpc]
    public void RpcLaunch()
    {
        if (!isLocalPlayer) return;

        isAiming = false;
        isSliding = true;

        if (movementScript) movementScript.enabled = false;
        if (cc) cc.enabled = true;

        // Если barrierCollider включен на мне - выключаем, он мешает CC
        if (barrierCollider) barrierCollider.enabled = false;

        float speed = (aimPower / 10f) * maxSpeed;
        Vector3 dir = syncAimDir == Vector3.zero ? transform.forward : syncAimDir;

        slideVelocity = dir * speed;
    }

    // --- Телепорты ---
    [Server] public void ServerTeleport(Vector3 pos) { RpcTeleport(pos); }

    [ClientRpc]
    public void RpcTeleport(Vector3 pos)
    {
        if (cc) cc.enabled = false;
        transform.position = pos;

        // Возвращаем настройки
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
        }
    }
}
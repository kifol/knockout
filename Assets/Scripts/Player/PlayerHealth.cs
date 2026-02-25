using System.Collections;
using UnityEngine;
using Mirror; // 1. Подключаем Mirror

public class PlayerHealth : NetworkBehaviour // 2. Наследуемся от NetworkBehaviour
{
    [Header("Звуки")]
    public AudioClip deathSound;
    private AudioSource audioSource;

    [Header("Настройки спавна")]
    // В Mirror лучше использовать NetworkStartPosition, но оставим твой вариант для простоты.
    // Если spawnPoint пустой, будем искать точки спавна Mirror.
    public Transform spawnPoint;
    public float respawnDelay = 3f;

    private CharacterController charController;
    private PlayerMovement movementScript;
    private Animator animator;
    private BodyPartBaker bodyBaker;
    private ThirdPersonCamera cameraScript;

    // [SyncVar] позволяет серверу сообщать всем, жив игрок или нет (опционально, но полезно)
    [SyncVar]
    private bool isDead = false;

    // private UIManager uiManager; // Раскомментируй, если используешь

    void Start()
    {
        charController = GetComponent<CharacterController>();
        movementScript = GetComponent<PlayerMovement>();
        animator = GetComponentInChildren<Animator>();
        bodyBaker = GetComponent<BodyPartBaker>();
        audioSource = GetComponent<AudioSource>();

        // Камеру и UI ищем только если это НАШ игрок
        if (isLocalPlayer)
        {
            if (Camera.main != null)
            {
                cameraScript = Camera.main.GetComponent<ThirdPersonCamera>();
            }
            // uiManager = FindFirstObjectByType<UIManager>();
        }
    }

    // --- ПУБЛИЧНЫЙ МЕТОД ДЛЯ ВЫЗОВА СМЕРТИ ---
    // Его можно вызывать откуда угодно (из KillZone, например).
    // Он сам разберется, кто его вызвал — сервер или клиент.
    public void Kill()
    {
        if (isDead) return;

        if (isServer)
        {
            // Если мы уже на сервере - просто умираем
            ServerDie();
        }
        else if (isLocalPlayer)
        {
            // Если мы клиент и упали в лаву - просим сервер убить нас
            CmdRequestDeath();
        }
    }

    // Команда: Клиент просит сервер "Убей меня"
    [Command]
    void CmdRequestDeath()
    {
        ServerDie();
    }

    // ЛОГИКА СЕРВЕРА
    [Server]
    void ServerDie()
    {
        if (isDead) return;
        isDead = true;

        // Сообщаем ВСЕМ клиентам (включая себя), что нужно проиграть эффекты
        RpcOnDeath();

        // Запускаем таймер возрождения на сервере
        StartCoroutine(RespawnRoutine());
    }

    // ЭФФЕКТЫ НА КЛИЕНТАХ
    [ClientRpc]
    void RpcOnDeath()
    {
        // 1. Звук (слышат все)
        if (AudioManager.Instance != null && AudioManager.Instance.isSfxOn)
        {
            if (audioSource != null && deathSound != null) audioSource.PlayOneShot(deathSound);
        }

        // 2. Взрыв (видят все)
        if (bodyBaker != null) bodyBaker.Explode();

        // 3. Отключаем модельку (видят все)
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (var r in allRenderers) r.enabled = false;

        // 4. Отключаем коллайдер/движение, чтобы труп не толкался
        if (charController != null) charController.enabled = false;
        if (movementScript != null) movementScript.enabled = false;
        if (animator != null) animator.enabled = false;

        // 5. Специфика ЛОКАЛЬНОГО игрока (Только для меня)
        if (isLocalPlayer)
        {
            // if (uiManager != null) uiManager.ShowDeathScreen();
            if (cameraScript != null) cameraScript.isPlayerDead = true;
        }
    }

    // ТАЙМЕР НА СЕРВЕРЕ
    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);
        ServerRespawn();
    }

    // ВОЗРОЖДЕНИЕ НА СЕРВЕРЕ
    [Server]
    void ServerRespawn()
    {
        // 1. Выбираем точку спавна
        Vector3 startPos = Vector3.zero;
        Quaternion startRot = Quaternion.identity;

        // Если есть ручная точка
        if (spawnPoint != null)
        {
            startPos = spawnPoint.position;
            startRot = spawnPoint.rotation;
        }
        // Если нет, используем систему спавнов Mirror (NetworkManager)
        else if (NetworkManager.singleton != null)
        {
            Transform startPoint = NetworkManager.singleton.GetStartPosition();
            if (startPoint != null)
            {
                startPos = startPoint.position;
                startRot = startPoint.rotation;
            }
        }

        // 2. Телепортация (НЮАНС CHARACTER CONTROLLER)
        // Чтобы CharacterController не переписал позицию обратно, его надо выключить, перенести и включить
        // Но так как он выключен у нас в RpcOnDeath, здесь мы просто меняем позицию.
        // Важно: RpcRespawn включит его обратно.
        transform.position = startPos;
        transform.rotation = startRot;

        isDead = false;

        // Сообщаем всем, что игрок воскрес
        RpcRespawn();
    }

    [ClientRpc]
    void RpcRespawn()
    {
        // 1. Включаем рендеры
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (var r in allRenderers) r.enabled = true;

        // 2. Включаем логику
        if (charController != null) charController.enabled = true;
        if (movementScript != null)
        {
            movementScript.enabled = true;
            // Сбрасываем скорость падения, чтобы не приземлился с ударом
            // (Нужно добавить публичный метод сброса в PlayerMovement, если его нет)
        }

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("Idle", 0, 0f);
        }

        // 3. Локальные штуки
        if (isLocalPlayer)
        {
            // if (uiManager != null) uiManager.HideDeathScreen();
            if (cameraScript != null) cameraScript.isPlayerDead = false;
        }
    }
}
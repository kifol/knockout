using UnityEngine;
using Mirror;

public class PlayerBattleController : NetworkBehaviour
{
    [Header("��������� ���")]
    public float maxForce = 20f;

    // ������
    private Rigidbody rb;
    private CharacterController cc;
    private PlayerMovement movementScript;

    // --- ����������� ����� ---
    // ������ GameManager ������ ������ �� ���� ������� �����
    public LobbyGameLoop currentLobby;

    // ���������� ������������
    private Vector3 aimDirection;
    private float aimPower = 1f;

    private CapsuleCollider capsuleCollider;

    [SyncVar]
    private Vector3 syncAimDir;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cc = GetComponent<CharacterController>();
        movementScript = GetComponent<PlayerMovement>();
        capsuleCollider = GetComponent<CapsuleCollider>(); // <--- Находим коллайдер

        // Изначально мы в лобби? Тогда выключаем физический коллайдер
        if (capsuleCollider != null) capsuleCollider.enabled = false;

    }

    void Update()
    {
        if (!isLocalPlayer) return;

        // ���� ������ �� ����� ������ - �������, �� ���� "��������"
        if (currentLobby == null) return;

        // ���������� � ��������� ����� currentLobby
        if (currentLobby.currentState == GameState.BattleAim)
        {
            HandleAiming();
        }
    }

    // --- 1. РЕЖИМ ЛОББИ (Ходим ногами) ---
    public void SetLobbyMode(Vector3 respawnPos)
    {
        // Сначала выключаем физику
        if (rb != null) rb.isKinematic = true;
        if (capsuleCollider != null) capsuleCollider.enabled = false; // <--- Выкл коллайдер

        // Телепортируем (обязательно выключаем CC перед телепортом)
        if (cc != null) cc.enabled = false;
        transform.position = respawnPos;
        transform.rotation = Quaternion.identity;

        // Включаем управление лобби
        if (movementScript != null) movementScript.enabled = true;
        if (cc != null) cc.enabled = true; // <--- Вкл CC, он держит нас на полу
    }

    // --- 2. РЕЖИМ АРЕНЫ (Физика) ---
    public void SetPhysicsState(bool enableMove)
    {
        // 1. Всегда выключаем обычную ходьбу в бою
        if (movementScript != null) movementScript.enabled = false;

        // 2. Всегда выключаем CharacterController (он мешает физике)
        if (cc != null) cc.enabled = false;

        // 3. Включаем КОЛЛАЙДЕР (чтобы не провалиться сквозь пол!)
        if (capsuleCollider != null) capsuleCollider.enabled = true;

        if (enableMove)
        {
            // --- ФАЗА ПОЛЕТА ---
            if (rb != null)
            {
                rb.isKinematic = false; // Включаем гравитацию и физику
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            }
        }
        else
        {
            // --- ФАЗА ПРИЦЕЛИВАНИЯ ---
            if (rb != null)
            {
                rb.isKinematic = true; // Замораживаем физику, чтобы не падать и не двигаться
                rb.linearVelocity = Vector3.zero; // Сбрасываем скорость
            }
        }
    }



    void HandleAiming()
    {
        float rotate = Input.GetAxis("Horizontal") * 100f * Time.deltaTime;
        transform.Rotate(0, rotate, 0);
        aimDirection = transform.forward;

        float powerInput = Input.GetAxis("Vertical") * 5f * Time.deltaTime;
        aimPower = Mathf.Clamp(aimPower + powerInput, 1f, 10f);

        if (isLocalPlayer)
        {
            CmdUpdateAim(aimDirection, aimPower);
        }
    }

    [Command]
    void CmdUpdateAim(Vector3 dir, float power)
    {
        syncAimDir = dir;
        aimPower = power;
    }

    public void ApplyLaunchForce()
    {
        if (isLocalPlayer)
        {
            float finalForce = (aimPower / 10f) * maxForce;
            if (rb != null) rb.AddForce(syncAimDir * finalForce, ForceMode.Impulse);
        }
    }

    // --- RPC ������ (���������� �� LobbyGameLoop) ---

    [ClientRpc]
    public void RpcSetLobbyMode(Vector3 pos)
    {
        SetLobbyMode(pos);
    }

    [ClientRpc]
    public void RpcSetPhysicsState(bool enableMove)
    {
        SetPhysicsState(enableMove);

    }

    [ClientRpc]
    public void RpcApplyLaunchForce()
    {
        ApplyLaunchForce();
    }

    // --- ������ ������������ ---

    // 1. ���� ����� �������� LobbyGameLoop �� �������
    [Server]
    public void ServerTeleport(Vector3 pos)
    {
        // ������ ������� ���� ��������: "����������� ����� ������ ����"
        RpcTeleport(pos);
    }

    // 2. ���� ����� ����������� �� ��������
    [ClientRpc]
    public void RpcTeleport(Vector3 pos)
    {
        // ��������� ������, ����� ��� �� ������ ������������
        if (cc != null) cc.enabled = false;
        if (rb != null) rb.isKinematic = true;

        // ����������
        transform.position = pos;
        transform.rotation = Quaternion.identity;

        // ����������: �� �� �������� CC ������� �����, 
        // ������ ��� ������ ����� ��������� �� ����� ���������� ���� ������������ (��� ��������� ������).
    }

}
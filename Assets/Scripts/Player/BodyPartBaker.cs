using UnityEngine;

public class BodyPartBaker : MonoBehaviour
{
    [Header("Настройки разлета")]
    public float explosionForce = 500f;
    public float debrisLifetime = 5f;

    public void Explode()
    {
        // 1. Сначала находим SkinnedMeshRenderer для создания копий (debris)
        SkinnedMeshRenderer[] skins = GetComponentsInChildren<SkinnedMeshRenderer>();

        foreach (var skin in skins)
        {
            if (!skin.gameObject.activeSelf) continue;

            // --- Логика создания копии (как и было) ---
            Mesh snapshotMesh = new Mesh();
            skin.BakeMesh(snapshotMesh);

            GameObject debris = new GameObject(skin.name + "_Debris");
            debris.transform.position = skin.transform.position;
            debris.transform.rotation = skin.transform.rotation;
            debris.transform.localScale = skin.transform.localScale;

            MeshFilter mf = debris.AddComponent<MeshFilter>();
            mf.mesh = snapshotMesh;

            MeshRenderer mr = debris.AddComponent<MeshRenderer>();
            mr.materials = skin.materials;

            MeshCollider mc = debris.AddComponent<MeshCollider>();
            mc.sharedMesh = snapshotMesh;
            mc.convex = true;

            Rigidbody rb = debris.AddComponent<Rigidbody>();
            rb.mass = 10f;
            rb.AddExplosionForce(explosionForce, transform.position, 2f);

            Destroy(debris, debrisLifetime);
            // -----------------------------------------
        }

        // 2. ГЛАВНОЕ ИЗМЕНЕНИЕ: Принудительно скрываем ВСЁ визуальное
        // Мы ищем компонент Renderer (он родитель и для Skinned, и для обычных MeshRenderer)
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>();
        foreach (var r in allRenderers)
        {
            r.enabled = false; // Выключаем видимость
        }
    }
}
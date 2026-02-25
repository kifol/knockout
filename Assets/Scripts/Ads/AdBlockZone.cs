using UnityEngine;

public class AdBlockZone : MonoBehaviour
{
    // Когда игрок ЗАХОДИТ в зону
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AdsManager.Instance != null)
            {
                AdsManager.Instance.isAdBlocked = true;
                // Debug.Log("Реклама заблокирована (Опасная зона)");
            }
        }
    }

    // Когда игрок ВЫХОДИТ из зоны
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (AdsManager.Instance != null)
            {
                AdsManager.Instance.isAdBlocked = false;
                // Debug.Log("Реклама разрешена");
            }
        }
    }
}
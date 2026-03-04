using UnityEngine;

public class TestKick : MonoBehaviour
{
    public float force = 50f;

    void Update()
    {
        // Нажми K на клавиатуре во время игры
        if (Input.GetKeyDown(KeyCode.K))
        {
            var rb = GetComponent<Rigidbody>();
            var cc = GetComponent<CharacterController>();

            if (cc) cc.enabled = false; // Вырубаем врага
            rb.isKinematic = false;     // Врубаем физику
            rb.linearDamping = 0;             // Убираем тормоза (Unity 6)
                                              // rb.drag = 0;             // (Unity 5/2022)

            // ПИННОК
            rb.AddForce(transform.forward * force, ForceMode.Impulse);

            Debug.Log("ПИННОК ТЕСТОВЫЙ!");
        }
    }
}
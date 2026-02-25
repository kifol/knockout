using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform cameraTransform;

    void Start()
    {
        // Находим главную камеру один раз при старте
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    // LateUpdate вызывается после всех движений, чтобы текст не дрожал
    void LateUpdate()
    {
        if (cameraTransform == null) return;

        // Способ 1: Смотреть прямо в линзу камеры (текст может наклоняться)
        // transform.LookAt(cameraTransform);
        // transform.Rotate(0, 180, 0); // Разворот, так как текст обычно смотрит "спиной"

        // Способ 2 (Лучший для UI): Быть всегда параллельным экрану
        // Мы говорим: "Повернись туда же, куда смотрит камера"
        transform.rotation = cameraTransform.rotation;
    }
}
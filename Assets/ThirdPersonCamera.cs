using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Цель следования")]
    public Transform target;          // Наша подлодка

    [Header("Настройки обзора")]
    public float mouseSensitivity = 3f;  // Чувствительность мыши
    public float distance = 7f;          // Дистанция от камеры до подлодки
    public float heightOffset = 1.2f;    // На сколько камера приподнята над центром лодки

    [Header("Ограничения углов")]
    public Vector2 pitchClamp = new Vector2(-30f, 60f); // Ограничение взгляда вверх/вниз

    private float currentYaw = 0f;
    private float currentPitch = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (target != null)
        {
            currentYaw = target.eulerAngles.y;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Считываем движения мыши напрямую
        currentYaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        currentPitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        currentPitch = Mathf.Clamp(currentPitch, pitchClamp.x, pitchClamp.y);

        // Строим чистое вращение вокруг цели, не зависящее от крена самой лодки
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);

        // Точка фокуса камеры
        Vector3 targetCenter = target.position + Vector3.up * heightOffset;

        // Позиционируем камеру на сфере вокруг подлодки
        transform.position = targetCenter - (rotation * Vector3.forward * distance);
        transform.LookAt(targetCenter);
    }
}
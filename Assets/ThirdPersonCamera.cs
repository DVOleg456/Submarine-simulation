using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Цель")]
    public Transform target;          // За чем следить (подлодка)

    [Header("Настройки положения")]
    public Vector3 offset = new Vector3(0f, 2f, -5f);  // Смещение камеры относительно цели
                                                       // X=0 - по центру
                                                       // Y=2 - чуть выше
                                                       // Z=-5 - сзади

    [Header("Настройки плавности")]
    public float positionSmoothSpeed = 5f;    // Плавность движения камеры
    public float rotationSmoothSpeed = 5f;    // Плавность поворота камеры

    [Header("Настройки мыши (опционально)")]
    public bool enableMouseLook = false;      // Включает обзор мышью
    public float mouseSensitivity = 3f;       // Чувствительность мыши
    public Vector2 pitchClamp = new Vector2(-30f, 60f);  // Ограничения наклона вверх/вниз

    private float currentYaw;     // Текущий поворот по горизонтали (накапливается)
    private float currentPitch;   // Текущий наклон по вертикали (накапливается)

    void Start()
    {
        // Запоминаем начальное положение мыши
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Если цель не назначена вручную, пытаемся найти игрока
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                Debug.LogError("ThirdPersonCamera: Не назначена цель! Перетащи Submarine в поле Target в Inspector.");
            }
        }
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        HandleMouseInput();
        MoveCamera();
    }

    void HandleMouseInput()
    {
        if (!enableMouseLook)
            return;

        // Получаем движение мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Накапливаем поворот и наклон
        currentYaw += mouseX;
        currentPitch -= mouseY;
        currentPitch = Mathf.Clamp(currentPitch, pitchClamp.x, pitchClamp.y);
    }

    void MoveCamera()
    {
        // Вычисляем желаемое положение камеры
        Vector3 desiredPosition;

        if (enableMouseLook)
        {
            // С обзором мышью: камера вращается вокруг цели
            Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
            desiredPosition = target.position + rotation * offset;
        }
        else
        {
            // Без мыши: камера жёстко держится сзади подлодки
            desiredPosition = target.position + target.forward * offset.z + target.up * offset.y + target.right * offset.x;
        }

        // Плавно двигаем камеру к желаемой позиции
        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionSmoothSpeed * Time.deltaTime);

        // Камера всегда смотрит на подлодку
        Vector3 lookTarget = target.position + target.forward * 2f; // Смотрим чуть вперёд лодки
        Quaternion lookRotation = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSmoothSpeed * Time.deltaTime);
    }
}
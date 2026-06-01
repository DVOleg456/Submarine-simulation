using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class fizikaSubmarine : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform cameraTransform;        // Ссылка на Main Camera

    [Header("Настройки двигателя")]
    public float forwardThrust = 7000f;      // Сила хода вперед/назад (W/S)
    public float verticalThrust = 4000f;     // Сила погружения/всплытия (Ctrl/Пробел)

    [Header("Управление и Наведение")]
    public float rotationSpeed = 4f;         // Скорость разворота за камерой

    [Tooltip("Если модель смотрит не туда, подбери угол по оси X или Y (например, 90 или -90)")]
    public Vector3 modelRotationOffset = new Vector3(90f, 0f, 0f); // Смещение осей кодом

    [Header("Настройки воды")]
    public float waterDensity = 1000f;
    public float waterLevelY = 5f;
    public float submersionHeight = 1.5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;

        // Автопоиск камеры, если забыли перетащить
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void FixedUpdate()
    {
        if (cameraTransform == null) return;

        HandleAutomaticSteering();
        HandleMovement();
        HandleBuoyancy();
        HandleCustomDrag();
    }

    void HandleAutomaticSteering()
    {
        // Направление, куда смотрит камера
        Vector3 targetDirection = cameraTransform.forward;

        // Вычисляем базовый поворот к камере
        Quaternion baseLookRotation = Quaternion.LookRotation(targetDirection, Vector3.up);

        // Корректируем перевернутые оси твоей модели прямо в коде через offset
        Quaternion correctedRotation = baseLookRotation * Quaternion.Euler(modelRotationOffset);

        // Плавно поворачиваем физическое тело подлодки
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, correctedRotation, rotationSpeed * Time.fixedDeltaTime));
    }

    void HandleMovement()
    {
        float moveInput = Input.GetAxis("Vertical"); // W = 1, S = -1

        // МАКСИМАЛЬНЫЙ АВТОМАТИЗМ: сила прикладывается по вектору камеры!
        // Теперь вообще не важно, куда смотрят внутренние стрелки подлодки.
        Vector3 thrustDirection = cameraTransform.forward;

        rb.AddForce(thrustDirection * moveInput * forwardThrust, ForceMode.Force);

        // Дополнительный ручной подъем/спуск (Пробел / Левый Ctrl), если нужно резко изменить глубину
        float verticalInput = 0f;
        if (Input.GetKey(KeyCode.Space)) verticalInput = 1f;
        if (Input.GetKey(KeyCode.LeftControl)) verticalInput = -1f;
        rb.AddForce(Vector3.up * verticalInput * verticalThrust, ForceMode.Force);
    }

    void HandleCustomDrag()
    {
        // ИСПРАВЛЕНИЕ ДВИЖЕНИЯ "ПО ЛИНИИ" В МИРОВОМ ПРОСТРАНСТВЕ:
        // Вычисляем вектор движения относительно камеры, а не кривых осей куба
        Vector3 forwardDir = cameraTransform.forward;

        // Проекция текущей скорости на направление взгляда
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, forwardDir);
        Vector3 forwardVelocity = forwardDir * forwardSpeed;

        // Боковая скорость (тот самый скользкий дрейф утюга)
        Vector3 lateralVelocity = rb.linearVelocity - forwardVelocity;

        // Намертво гасим боковой занос (умножаем на 0.02, убирая 98% сноса)
        // Оставляем только чистый ход вперед с легким приятным накатом (0.98)
        rb.linearVelocity = forwardVelocity * 0.98f + lateralVelocity * 0.02f;

        // Гасим случайное физическое вращение от столкновений
        rb.angularVelocity *= 0.5f;
    }

    void HandleBuoyancy()
    {
        float objectBottom = transform.position.y - submersionHeight / 2f;
        float objectTop = transform.position.y + submersionHeight / 2f;
        float submergedDepth = 0f;

        if (objectTop > waterLevelY && objectBottom < waterLevelY)
        {
            submergedDepth = waterLevelY - objectBottom;
        }
        else if (objectTop <= waterLevelY)
        {
            submergedDepth = submersionHeight;
        }

        if (submergedDepth > 0f)
        {
            float submergedRatio = submergedDepth / submersionHeight;
            float buoyancyForce = waterDensity * Physics.gravity.magnitude * submergedRatio;
            rb.AddForce(Vector3.up * buoyancyForce, ForceMode.Force);
        }
    }
}
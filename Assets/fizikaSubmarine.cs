using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class fizikaSubmarine : MonoBehaviour
{
    [Header("Настройки двигателей")]
    public float forwardThrust = 5000f;      // Сила вперёд
    public float strafeThrust = 3000f;       // Сила вбок
    public float verticalThrust = 4000f;     // Сила вверх/вниз

    [Header("Настройки вращения")]
    public float yawTorque = 2000f;          // Поворот (рысканье)
    public float pitchTorque = 1500f;        // Наклон (тангаж)
    public float rollTorque = 1500f;         // Крен

    [Header("Настройки воды")]
    public float waterDensity = 1000f;       // Плотность воды (не меняй)
    public float waterLevelY = 5f;           // Y-координата ПОВЕРХНОСТИ воды
    public float submersionHeight = 1.5f;    // На какой глубине полная плавучесть

    private Rigidbody rb;
    private float originalDrag;
    private float originalAngularDrag;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalDrag = rb.linearDamping;
        originalAngularDrag = rb.angularDamping;
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleBuoyancy();
        HandleCustomDrag();
    }

    void HandleMovement()
    {
        // === ПОСТУПАТЕЛЬНОЕ ДВИЖЕНИЕ ===
        // Вперёд-назад (W/S или стрелки вверх/вниз)
        float moveForward = Input.GetAxis("Vertical");
        rb.AddRelativeForce(Vector3.forward * moveForward * forwardThrust);

        // Вбок (A/D или стрелки влево/вправо)
        float moveStrafe = Input.GetAxis("Horizontal");
        rb.AddRelativeForce(Vector3.right * moveStrafe * strafeThrust);

        // Вверх-вниз (Q/E)
        float moveVertical = 0f;
        if (Input.GetKey(KeyCode.Q)) moveVertical = -1f;    // Q = вниз
        if (Input.GetKey(KeyCode.E)) moveVertical = 1f;     // E = вверх
        rb.AddRelativeForce(Vector3.up * moveVertical * verticalThrust);

        // === ВРАЩЕНИЕ (на клавишах) ===
        // Рысканье — клавиши Z и C (или стрелки влево-вправо с Ctrl)
        float yawInput = 0f;
        if (Input.GetKey(KeyCode.Z)) yawInput = -1f;
        if (Input.GetKey(KeyCode.C)) yawInput = 1f;
        rb.AddRelativeTorque(Vector3.up * yawInput * yawTorque);

        // Тангаж — клавиши R и F
        float pitchInput = 0f;
        if (Input.GetKey(KeyCode.R)) pitchInput = 1f;
        if (Input.GetKey(KeyCode.F)) pitchInput = -1f;
        rb.AddRelativeTorque(Vector3.right * pitchInput * pitchTorque);

        // Крен (клавиши A/D + Shift)
        float rollInput = 0f;
        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.LeftShift)) rollInput = -1f;
        if (Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.LeftShift)) rollInput = 1f;
        rb.AddRelativeTorque(Vector3.forward * rollInput * rollTorque);
    }

    void HandleBuoyancy()
    {
        // Определяем, насколько лодка погружена
        float objectBottom = transform.position.y - submersionHeight / 2f;
        float objectTop = transform.position.y + submersionHeight / 2f;

        float submergedDepth = 0f;

        if (objectTop > waterLevelY && objectBottom < waterLevelY)
        {
            // Частичное погружение
            submergedDepth = waterLevelY - objectBottom;
        }
        else if (objectTop <= waterLevelY)
        {
            // Полное погружение
            submergedDepth = submersionHeight;
        }

        if (submergedDepth > 0f)
        {
            float submergedRatio = submergedDepth / submersionHeight;
            float buoyancyForce = waterDensity * Physics.gravity.magnitude * submergedRatio;
            rb.AddForce(Vector3.up * buoyancyForce, ForceMode.Force);
        }
    }

    void HandleCustomDrag()
    {
        // Берём локальную скорость подлодки
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);

        // Боковое сопротивление (сильнее, чтобы не дрейфовала)
        localVelocity.x *= 0.95f;  // гасим боковую скорость
        localVelocity.z *= 0.99f;  // гасим продольную почти незаметно (в нос лодка обтекаемая)
        localVelocity.y *= 0.97f;  // вертикальное сопротивление

        // Применяем обратно
        Vector3 newVelocity = transform.TransformDirection(localVelocity);
        rb.linearVelocity = newVelocity;

        // Угловое сопротивление
        rb.angularVelocity *= 0.95f;
    }
}
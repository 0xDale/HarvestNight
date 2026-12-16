using UnityEngine;
using UnityEngine.InputSystem;

// Движение персонажа сверху вниз на 8 направлений.
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;

    // Улучшение "Swift Boots".
    public void UpgradeSpeed(float amount)
    {
        moveSpeed += amount;
    }

    private InputSystem_Actions input;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    // Эти два поля нужны аниматору в лабе 7.
    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    public bool IsMoving { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;      // вид сверху, падать некуда
        rb.freezeRotation = true;  // чтобы спрайт не крутился от ударов

        // Физика идёт 50 раз в секунду, а кадров рисуется больше.
        // Без этого спрайт дёргается между шагами физики.
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Player.Enable();
    }

    private void OnDisable()
    {
        input.Player.Disable();
    }

    private void OnDestroy()
    {
        input.Dispose();
    }

    private void Update()
    {
        // Читаем WASD или стрелки.
        moveInput = input.Player.Move.ReadValue<Vector2>();

        // По диагонали вектор длиннее единицы, иначе бежали бы быстрее.
        if (moveInput.magnitude > 1f)
        {
            moveInput = moveInput.normalized;
        }

        IsMoving = moveInput != Vector2.zero;

        // Запоминаем последнее направление, чтобы стоя смотреть туда же.
        if (IsMoving)
        {
            FacingDirection = moveInput;
        }
    }

    private void FixedUpdate()
    {
        // Двигаем через физику, чтобы стены могли остановить.
        rb.linearVelocity = moveInput * moveSpeed;
    }
}

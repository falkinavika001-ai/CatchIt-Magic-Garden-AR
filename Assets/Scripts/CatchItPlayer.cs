
using UnityEngine;
using UnityEngine.InputSystem;

public class CatchItPlayer : MonoBehaviour
{
    [Header("Настройки корзины")]
    public float moveSpeed = 7f;
    public float minX = -3.8f;
    public float maxX = 3.8f;

    private CatchItGameManager manager;
    private bool canPlay = true;
    private Vector3 startPosition;
    private Camera mainCamera;

    private void Awake()
    {
        startPosition = transform.position;
        mainCamera = Camera.main;
    }

    private void Start()
    {
        manager = FindAnyObjectByType<CatchItGameManager>();

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!canPlay)
            return;

        HandleKeyboardMovement();
        HandleTouchMovement();
    }

    // ==========================================
    // УПРАВЛЕНИЕ КЛАВИАТУРОЙ
    // ==========================================

    private void HandleKeyboardMovement()
    {
        if (Keyboard.current == null)
            return;

        float direction = 0f;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            direction -= 1f;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            direction += 1f;
        }

        if (Mathf.Abs(direction) < 0.01f)
            return;

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(
            position.x + direction * moveSpeed * Time.deltaTime,
            minX,
            maxX
        );

        transform.position = position;
    }

    // ==========================================
    // УПРАВЛЕНИЕ КАСАНИЕМ ЭКРАНА
    // ==========================================

    private void HandleTouchMovement()
    {
        if (Touchscreen.current == null || mainCamera == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (!touch.press.isPressed)
            return;

        Vector2 screenPosition = touch.position.ReadValue();

        float depth = Vector3.Dot(
            transform.position - mainCamera.transform.position,
            mainCamera.transform.forward
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                screenPosition.x,
                screenPosition.y,
                depth
            )
        );

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(
            worldPosition.x,
            minX,
            maxX
        );

        transform.position = position;
    }

    // ==========================================
    // ОБРАБОТКА СТОЛКНОВЕНИЙ
    // ==========================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canPlay)
            return;

        CatchItFallingItem item =
            other.GetComponent<CatchItFallingItem>();

        if (item == null)
            return;

        if (manager == null)
        {
            manager = FindAnyObjectByType<CatchItGameManager>();
        }

        if (manager != null)
        {
            manager.CatchItem(
                item.Points,
                item.IsBad
            );
        }

        Destroy(item.gameObject);
    }

    // ==========================================
    // СБРОС ПОЛОЖЕНИЯ КОРЗИНЫ
    // ==========================================

    public void ResetPlayer()
    {
        transform.position = startPosition;
        canPlay = true;
    }

    public void SetCanPlay(bool value)
    {
        canPlay = value;
    }
}


using UnityEngine;
using UnityEngine.InputSystem;

public class ARBasketController : MonoBehaviour
{
    [Header("Настройки корзины")]
    [SerializeField] private float moveLimit = 0.55f;
    [SerializeField] private float basketY = -0.72f;
    [SerializeField] private float basketScaleX = 1.25f;
    [SerializeField] private float basketScaleY = 0.9f;

    [Header("Камера")]
    [SerializeField] private Camera arCamera;

    private Transform basketTransform;
    private Transform gameplayArea;

    public Transform BasketTransform => basketTransform;

    private void Awake()
    {
        gameplayArea = transform;

        if (arCamera == null)
            arCamera = Camera.main;

        CreateBasket();
    }

    private void Update()
    {
        MoveBasket();
    }

    private void CreateBasket()
    {
        GameObject basket = new GameObject("PlayerBasket");

        basket.transform.SetParent(gameplayArea, false);

        basket.transform.localPosition =
            new Vector3(0f, basketY, 0.01f);

        basket.transform.localRotation = Quaternion.identity;

        basket.transform.localScale =
            new Vector3(basketScaleX, basketScaleY, 1f);

        basketTransform = basket.transform;

        SpriteRenderer renderer =
            basket.AddComponent<SpriteRenderer>();

        renderer.sprite = CreateBasketSprite();
        renderer.sortingOrder = 20;
    }

    private Sprite CreateBasketSprite()
    {
        const int width = 160;
        const int height = 120;

        Texture2D texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Color transparent = Color.clear;
        Color brown = new Color(0.43f, 0.19f, 0.07f);
        Color lightBrown = new Color(0.78f, 0.42f, 0.15f);
        Color darkBrown = new Color(0.28f, 0.11f, 0.04f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixel = transparent;

                float t = Mathf.Clamp01(y / 85f);

                float left = Mathf.Lerp(38f, 15f, t);
                float right = Mathf.Lerp(122f, 145f, t);

                bool body =
                    y >= 18 && y <= 85 &&
                    x >= left && x <= right;

                if (body)
                {
                    pixel = (y / 12) % 2 == 0
                        ? lightBrown
                        : brown;

                    if (x % 23 < 5)
                        pixel = darkBrown;
                }

                // Верхний ободок.
                if (y >= 80 && y <= 91 &&
                    x >= 10 && x <= 150)
                {
                    pixel = lightBrown;
                }

                // Нижняя окантовка.
                if (y >= 15 && y <= 22 &&
                    x >= 35 && x <= 125)
                {
                    pixel = darkBrown;
                }

                // Ручка корзины.
                float dx = (x - 80f) / 49f;
                float dy = (y - 88f) / 34f;

                float distance = dx * dx + dy * dy;

                if (distance >= 0.78f &&
                    distance <= 1.08f &&
                    y >= 88)
                {
                    pixel = brown;
                }

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            100f
        );

        return sprite;
    }

    private void MoveBasket()
    {
        if (basketTransform == null || arCamera == null)
            return;

        Vector2 screenPosition;

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            screenPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();
        }
        else if (Mouse.current != null &&
                 Mouse.current.leftButton.isPressed)
        {
            screenPosition =
                Mouse.current.position.ReadValue();
        }
        else
        {
            return;
        }

        Plane plane = new Plane(
            gameplayArea.forward,
            gameplayArea.position
        );

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        if (!plane.Raycast(ray, out float distance))
            return;

        Vector3 worldPosition = ray.GetPoint(distance);

        Vector3 localPosition =
            gameplayArea.InverseTransformPoint(worldPosition);

        Vector3 basketPosition = basketTransform.localPosition;

        basketPosition.x = Mathf.Clamp(
            localPosition.x,
            -moveLimit,
            moveLimit
        );

        basketTransform.localPosition = basketPosition;
    }

    private void OnDestroy()
    {
        if (basketTransform != null)
        {
            SpriteRenderer renderer =
                basketTransform.GetComponent<SpriteRenderer>();

            if (renderer != null && renderer.sprite != null)
            {
                Texture2D texture =
                    renderer.sprite.texture;

                Destroy(renderer.sprite);

                if (texture != null)
                    Destroy(texture);
            }
        }
    }
}

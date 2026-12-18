
using UnityEngine;
using UnityEngine.UI;

public class CatchItGameManager : MonoBehaviour
{
    [Header("Игрок")]
    public CatchItPlayer player;

    [Header("Предметы")]
    public GameObject fallingItemPrefab;

    [Header("Интерфейс")]
    public Text scoreText;
    public Text livesText;
    public Text timerText;

    [Header("Стартовая панель")]
    public GameObject startPanel;
    public Text panelTitle;
    public Button startButton;
    public Text startButtonText;

    [Header("Настройки игры")]
    public float gameDuration = 100f;
    public float spawnInterval = 1f;
    public float itemFallSpeed = 3f;
    public float spawnY = 5.5f;
    public float spawnLimitX = 3.8f;

    // Шесть спрайтов: пять обычных типов и золотое яблоко.
    private Sprite[] fruitSprites = new Sprite[6];

    private int score;
    private int lives = 5;

    private float timeLeft;
    private float spawnTimer;
    private float elapsedTime;

    private bool gameStarted;
    private bool gameFinished;

    private void Start()
    {
        CreateAllFruitSprites();

        timeLeft = gameDuration;

        gameStarted = false;
        gameFinished = false;

        // Подключение кнопки начала игры.
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(StartGame);
            startButton.onClick.AddListener(StartGame);
            startButton.interactable = true;
        }
        else
        {
            Debug.LogError("Не назначена кнопка начала игры!");
        }

        if (startButtonText != null)
            startButtonText.text = "НАЧАТЬ ИГРУ";

        if (panelTitle != null)
            panelTitle.text = "CATCH IT: MAGIC GARDEN\n\nЛови фрукты и набирай очки!";

        if (startPanel != null)
            startPanel.SetActive(true);

        if (player != null)
            player.SetCanPlay(false);
        else
            Debug.LogError("Не назначена корзина игрока в CatchItGameManager!");

        UpdateUI();

        Debug.Log("Шесть видов фруктов успешно созданы для одного игрока!");
    }

    private void Update()
    {
        if (!gameStarted || gameFinished)
            return;

        elapsedTime += Time.deltaTime;
        timeLeft -= Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnItem();
        }

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            FinishGame();
        }

        UpdateUI();
    }

    // ==========================================
    // НАЧАЛО ИГРЫ
    // ==========================================

    public void StartGame()
    {
        score = 0;
        lives = 5;

        timeLeft = gameDuration;
        elapsedTime = 0f;
        spawnTimer = 0f;

        gameStarted = true;
        gameFinished = false;

        if (startPanel != null)
            startPanel.SetActive(false);

        if (player != null)
        {
            player.ResetPlayer();
            player.SetCanPlay(true);
        }
        else
        {
            Debug.LogError("Не назначена корзина игрока в CatchItGameManager!");
        }

        UpdateUI();

        Debug.Log("Игра началась!");
    }

    // ==========================================
    // СОЗДАНИЕ ПАДАЮЩИХ ФРУКТОВ
    // ==========================================

    private void SpawnItem()
    {
        if (fallingItemPrefab == null)
        {
            Debug.LogError("Не назначен Falling Item Prefab!");
            return;
        }

        float x = Random.Range(-spawnLimitX, spawnLimitX);

        Vector3 position = new Vector3(
            x,
            spawnY,
            0f
        );

        GameObject itemObject = Instantiate(
            fallingItemPrefab,
            position,
            Quaternion.identity
        );

        // Золотое яблоко появляется редко — примерно в 5% случаев.
        // Типы 0–4 — обычные предметы, тип 5 — золотое яблоко.
        int fruitType;

        if (Random.Range(0, 100) < 5)
            fruitType = 5;
        else
            fruitType = Random.Range(0, 5);

        SpriteRenderer renderer =
            itemObject.GetComponent<SpriteRenderer>();

        if (renderer != null)
        {
            renderer.sprite = fruitSprites[fruitType];
        }

        CatchItFallingItem item =
            itemObject.GetComponent<CatchItFallingItem>();

        if (item != null)
        {
            float currentSpeed =
                itemFallSpeed + elapsedTime * 0.012f;

            item.Setup(fruitType, currentSpeed);
        }
        else
        {
            Debug.LogError(
                "На Falling Item Prefab отсутствует CatchItFallingItem!"
            );
        }

        itemObject.SetActive(true);
    }

    // ==========================================
    // ОБРАБОТКА ПОЙМАННЫХ ФРУКТОВ
    // ==========================================

    public void CatchItem(int points, bool isBad)
    {
        if (!gameStarted || gameFinished)
            return;

        if (isBad)
        {
            lives = Mathf.Max(0, lives - 1);

            if (lives <= 0)
                FinishGame();
        }
        else
        {
            score += points;
        }

        UpdateUI();
    }

    // ==========================================
    // ОБНОВЛЕНИЕ ИНТЕРФЕЙСА
    // ==========================================

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "СЧЁТ: " + score;

        if (livesText != null)
            livesText.text = "ЖИЗНИ: " + lives;

        if (timerText != null)
            timerText.text = "ВРЕМЯ: " + Mathf.CeilToInt(timeLeft);
    }

    // ==========================================
    // ЗАВЕРШЕНИЕ ИГРЫ
    // ==========================================

    private void FinishGame()
    {
        if (gameFinished)
            return;

        gameFinished = true;
        gameStarted = false;

        if (player != null)
            player.SetCanPlay(false);

        if (startPanel != null)
            startPanel.SetActive(true);

        if (panelTitle != null)
        {
            panelTitle.text = "ИГРА ОКОНЧЕНА!\n\nТВОЙ СЧЁТ: " + score;
        }

        if (startButtonText != null)
            startButtonText.text = "ИГРАТЬ СНОВА";

        if (startButton != null)
            startButton.interactable = true;
    }

    // ==========================================
    // СОЗДАНИЕ ШЕСТИ СПРАЙТОВ
    // ==========================================

    private void CreateAllFruitSprites()
    {
        for (int i = 0; i < fruitSprites.Length; i++)
        {
            fruitSprites[i] = CreateFruitSprite(i);
        }
    }

    private Sprite CreateFruitSprite(int type)
    {
        const int size = 192;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                float x = (px - size * 0.5f) / (size * 0.5f);
                float y = (py - size * 0.5f) / (size * 0.5f);

                Color color = GetFruitPixel(x, y, type);

                texture.SetPixel(px, py, color);
            }
        }

        texture.Apply();

        // PPU = 200 вместо 100:
        // размер фруктов уменьшается в два раза.
        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            200f
        );
    }

    // ==========================================
    // ЦВЕТ И ВНЕШНИЙ ВИД ФРУКТОВ
    // ==========================================

    private Color GetFruitPixel(float x, float y, int type)
    {
        Color transparent = new Color(0, 0, 0, 0);

        Color baseColor;
        Color darkColor;
        Color lightColor;

        float shape;

        switch (type)
        {
            // ЯБЛОКО
            case 0:
                baseColor = new Color(0.88f, 0.045f, 0.055f);
                darkColor = new Color(0.35f, 0.015f, 0.035f);
                lightColor = new Color(1f, 0.38f, 0.28f);

                shape = AppleShape(x, y);
                break;

            // ГРУША
            case 1:
                baseColor = new Color(0.48f, 0.78f, 0.13f);
                darkColor = new Color(0.19f, 0.36f, 0.055f);
                lightColor = new Color(0.85f, 0.96f, 0.38f);

                shape = PearShape(x, y);
                break;

            // БАНАН
            case 2:
                baseColor = new Color(1f, 0.76f, 0.06f);
                darkColor = new Color(0.63f, 0.29f, 0.015f);
                lightColor = new Color(1f, 0.96f, 0.43f);

                shape = BananaShape(x, y);
                break;

            // АПЕЛЬСИН
            case 3:
                baseColor = new Color(1f, 0.39f, 0.025f);
                darkColor = new Color(0.65f, 0.16f, 0.01f);
                lightColor = new Color(1f, 0.68f, 0.16f);

                shape = OrangeShape(x, y);
                break;

            // ГНИЛОЕ ЯБЛОКО
            case 4:
                baseColor = new Color(0.48f, 0.53f, 0.16f);
                darkColor = new Color(0.19f, 0.22f, 0.055f);
                lightColor = new Color(0.77f, 0.69f, 0.25f);

                shape = AppleShape(x, y);
                break;

            // ЗОЛОТОЕ ЯБЛОКО
            case 5:
                baseColor = new Color(1.00f, 0.68f, 0.05f);
                darkColor = new Color(0.72f, 0.34f, 0.015f);
                lightColor = new Color(1.00f, 0.94f, 0.38f);

                shape = AppleShape(x, y);
                break;

            default:
                return transparent;
        }

        // Рисование самого фрукта.
        if (shape <= 1f)
        {
            float edge = Mathf.Clamp01((1f - shape) * 12f);

            float light = Mathf.Clamp01(
                0.68f + 0.24f * (-x * 0.7f + y * 0.7f)
            );

            Color color = Color.Lerp(
                darkColor,
                baseColor,
                light
            );

            // Основное светлое отражение.
            float shine = Mathf.Exp(
                -(
                    (x + 0.32f) * (x + 0.32f) * 9f +
                    (y - 0.28f) * (y - 0.28f) * 13f
                )
            );

            color = Color.Lerp(
                color,
                lightColor,
                shine * 0.8f
            );

            // Затемнение краёв.
            color = Color.Lerp(
                darkColor,
                color,
                edge
            );

            // Яркий блик.
            float highlight = Mathf.Exp(
                -(
                    (x + 0.32f) * (x + 0.32f) * 85f +
                    (y - 0.34f) * (y - 0.34f) * 125f
                )
            );

            color = Color.Lerp(
                color,
                Color.white,
                highlight * 0.85f
            );

            // Текстура апельсиновой кожуры.
            if (type == 3)
            {
                float texture = Mathf.Sin(x * 95f) *
                                Mathf.Sin(y * 83f);

                color *= 0.96f + texture * 0.025f;
            }

            // Пятна гнили.
            if (type == 4)
            {
                color = AddRottenSpot(
                    color, x, y, -0.38f, -0.20f, 0.12f
                );

                color = AddRottenSpot(
                    color, x, y, 0.34f, 0.12f, 0.14f
                );

                color = AddRottenSpot(
                    color, x, y, 0.05f, -0.48f, 0.09f
                );

                color = AddRottenSpot(
                    color, x, y, -0.08f, 0.38f, 0.07f
                );
            }

            // Коричневые кончики банана.
            if (type == 2 && Mathf.Abs(x) > 0.78f)
            {
                color = Color.Lerp(
                    color,
                    darkColor,
                    0.7f
                );
            }

            // Дополнительные яркие золотистые блики.
            if (type == 5)
            {
                float sparkle1 = Mathf.Exp(
                    -((x - 0.35f) * (x - 0.35f) * 180f +
                      (y + 0.05f) * (y + 0.05f) * 180f)
                );

                float sparkle2 = Mathf.Exp(
                    -((x + 0.12f) * (x + 0.12f) * 240f +
                      (y - 0.20f) * (y - 0.20f) * 240f)
                );

                color = Color.Lerp(
                    color,
                    new Color(1f, 1f, 0.72f),
                    Mathf.Clamp01((sparkle1 + sparkle2) * 0.75f)
                );
            }

            // Сглаживание прозрачного края.
            color.a = Mathf.SmoothStep(
                0f,
                1f,
                edge
            );

            return color;
        }

        // Листья и стебли.
        Color decoration = GetDecorations(x, y, type);

        if (decoration.a > 0f)
            return decoration;

        // Полупрозрачное золотистое свечение вокруг золотого яблока.
        if (type == 5)
        {
            float distance = Mathf.Sqrt(x * x + y * y);
            float glow = Mathf.Clamp01((1.35f - distance) / 0.42f);

            if (glow > 0f)
                return new Color(1f, 0.72f, 0.08f, glow * 0.30f);
        }

        return transparent;
    }

    // ==========================================
    // ФОРМА ЯБЛОКА
    // ==========================================

    private float AppleShape(float x, float y)
    {
        float body =
            (x * x) / 0.53f +
            ((y + 0.02f) * (y + 0.02f)) / 0.65f;

        float leftLobe =
            ((x + 0.23f) * (x + 0.23f)) / 0.18f +
            ((y - 0.37f) * (y - 0.37f)) / 0.13f;

        float rightLobe =
            ((x - 0.23f) * (x - 0.23f)) / 0.18f +
            ((y - 0.37f) * (y - 0.37f)) / 0.13f;

        float shape = Mathf.Min(
            body,
            Mathf.Min(leftLobe, rightLobe)
        );

        // Небольшая впадина сверху.
        if (y > 0.43f && Mathf.Abs(x) < 0.10f)
        {
            float notch =
                (x * x) / 0.012f +
                ((y - 0.48f) * (y - 0.48f)) / 0.008f;

            if (notch < 1f)
                return 10f;
        }

        return shape;
    }

    // ==========================================
    // ФОРМА ГРУШИ
    // ==========================================

    private float PearShape(float x, float y)
    {
        float width = 0.28f +
            0.34f * Mathf.Clamp01((0.55f - y) / 1.2f);

        return
            (x * x) / (width * width) +
            (y * y) / 0.78f;
    }

    // ==========================================
    // ФОРМА БАНАНА
    // ==========================================

    private float BananaShape(float x, float y)
    {
        // Изогнутая центральная линия.
        float centerY = 0.12f + 0.42f * x * x;

        // Сужение к концам.
        float endFactor = Mathf.Sqrt(
            Mathf.Max(
                0f,
                1f - (x * x) / 0.78f
            )
        );

        float width = 0.25f * endFactor;

        float distance = Mathf.Abs(y - centerY);

        if (Mathf.Abs(x) > 0.88f || distance > width)
            return 10f;

        return distance / Mathf.Max(width, 0.001f);
    }

    // ==========================================
    // ФОРМА АПЕЛЬСИНА
    // ==========================================

    private float OrangeShape(float x, float y)
    {
        float radius =
            0.68f +
            0.025f * Mathf.Sin(x * 18f) *
            Mathf.Sin(y * 16f);

        return
            (x * x) / radius +
            (y * y) / radius;
    }

    // ==========================================
    // ЛИСТЬЯ И СТЕБЛИ
    // ==========================================

    private Color GetDecorations(float x, float y, int type)
    {
        Color transparent = new Color(0, 0, 0, 0);

        // Для банана отдельные листья не нужны.
        if (type == 2)
            return transparent;

        // Стебель.
        float stemDistance = DistanceToSegment(
            x, y,
            -0.025f, 0.68f,
            0.025f, 0.94f
        );

        if (stemDistance < 0.035f)
        {
            return new Color(
                0.30f, 0.13f, 0.035f, 1f
            );
        }

        // Лист.
        float leafX = x - 0.25f;
        float leafY = y - 0.83f;

        float leaf =
            (leafX * leafX) / 0.09f +
            (leafY * leafY) / 0.012f;

        if (leaf <= 1f)
        {
            Color green = new Color(
                0.12f, 0.48f, 0.09f, 1f
            );

            if (leaf < 0.45f)
            {
                green = new Color(
                    0.32f, 0.75f, 0.16f, 1f
                );
            }

            return green;
        }

        return transparent;
    }

    private float DistanceToSegment(
        float px, float py,
        float ax, float ay,
        float bx, float by
    )
    {
        float dx = bx - ax;
        float dy = by - ay;

        float length = dx * dx + dy * dy;

        float t = Mathf.Clamp01(
            ((px - ax) * dx + (py - ay) * dy) / length
        );

        float closestX = ax + t * dx;
        float closestY = ay + t * dy;

        float diffX = px - closestX;
        float diffY = py - closestY;

        return Mathf.Sqrt(
            diffX * diffX + diffY * diffY
        );
    }

    // ==========================================
    // ПЯТНА ГНИЛИ
    // ==========================================

    private Color AddRottenSpot(
        Color original,
        float x,
        float y,
        float spotX,
        float spotY,
        float radius
    )
    {
        float dx = x - spotX;
        float dy = y - spotY;

        float distance = Mathf.Sqrt(
            dx * dx + dy * dy
        );

        if (distance < radius)
        {
            float amount = 1f - distance / radius;

            Color rotten = new Color(
                0.19f, 0.12f, 0.035f
            );

            return Color.Lerp(
                original,
                rotten,
                amount * 0.95f
            );
        }

        return original;
    }

    // ==========================================
    // УДАЛЕНИЕ ОБРАБОТЧИКА КНОПКИ
    // ==========================================

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
    }
}

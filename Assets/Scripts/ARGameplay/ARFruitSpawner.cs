
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ARFruitSpawner : MonoBehaviour
{
    [Header("Появление фруктов")]
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnHeight = 0.8f;
    [SerializeField] private float spawnLimitX = 0.65f;

    [Header("Падение фруктов")]
    [SerializeField] private float fallSpeed = 0.7f;
    [SerializeField] private float speedIncrease = 0.03f;

    [Header("Сбор фруктов")]
    [SerializeField] private float catchDistanceX = 0.52f;
    [SerializeField] private float catchDistanceY = 0.24f;

    [Header("Игровые настройки")]
    [SerializeField] private int startLives = 5;
    [SerializeField] private float gameDuration = 120f;

    [Header("Размер фруктов")]
    [SerializeField] private float fruitScale = 0.40f;

    private Transform gameplayArea;
    private Transform basket;

    private Canvas hudCanvas;

    private TMP_Text scoreText;
    private TMP_Text livesText;
    private TMP_Text timerText;
    private TMP_Text resultText;

    private float spawnTimer;
    private float elapsedTime;
    private float remainingTime;

    private int score;
    private int lives;

    private bool gameActive;
    private bool gameFinished;

    private readonly List<FruitData> fruits =
        new List<FruitData>();

    private readonly List<Sprite> generatedSprites =
        new List<Sprite>();

    private readonly Sprite[] fruitSprites =
        new Sprite[6];

    private class FruitData
    {
        public GameObject gameObject;
        public int points;
        public bool isBad;
    }

    private void Start()
    {
        gameplayArea = transform;

        Transform basketObject =
            transform.Find("PlayerBasket");

        if (basketObject == null)
        {
            Debug.LogError(
                "ARFruitSpawner: PlayerBasket не найдена!"
            );

            enabled = false;
            return;
        }

        basket = basketObject;

        // Исправлено для Unity 6.
        hudCanvas = FindAnyObjectByType<Canvas>();

        if (hudCanvas == null)
        {
            Debug.LogError(
                "ARFruitSpawner: Canvas сцены не найден!"
            );

            enabled = false;
            return;
        }

        FindExistingUI();

        CreateFruitSprites();

        StartGame();
    }

    private void Update()
    {
        if (!gameActive || gameFinished)
            return;

        UpdateTimer();

        if (gameFinished)
            return;

        UpdateSpawning();
        MoveFruits();
    }

    // ==========================================
    // ПОИСК СУЩЕСТВУЮЩЕГО ИНТЕРФЕЙСА
    // ==========================================

    private void FindExistingUI()
    {
        scoreText = FindOrCreateText(
            "ScoreText",
            "Очки: 0",
            new Vector2(0.18f, 1f),
            new Vector2(0f, -55f)
        );

        livesText = FindOrCreateText(
            "LiveText",
            "Жизни: 5",
            new Vector2(0.5f, 1f),
            new Vector2(0f, -55f)
        );

        timerText = FindOrCreateText(
            "TimerText",
            "Время: 02:00",
            new Vector2(0.82f, 1f),
            new Vector2(0f, -55f)
        );

        resultText = FindOrCreateText(
            "ARResultText",
            "",
            new Vector2(0.5f, 0.5f),
            Vector2.zero
        );

        resultText.gameObject.SetActive(false);
    }

    private TMP_Text FindOrCreateText(
        string objectName,
        string initialText,
        Vector2 anchor,
        Vector2 position
    )
    {
        GameObject existing =
            GameObject.Find(objectName);

        if (existing != null)
        {
            TMP_Text existingText =
                existing.GetComponent<TMP_Text>();

            if (existingText != null)
                return existingText;
        }

        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(
            hudCanvas.transform,
            false
        );

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = new Vector2(300f, 80f);
        rect.anchoredPosition = position;

        TMP_Text text =
            textObject.GetComponent<TMP_Text>();

        text.text = initialText;
        text.fontSize = 34;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;

        // Исправлено для новой версии TextMeshPro.
        text.textWrappingMode = TextWrappingModes.NoWrap;

        if (scoreText != null)
            text.font = scoreText.font;

        return text;
    }

    // ==========================================
    // НАЧАЛО ИГРЫ
    // ==========================================

    private void StartGame()
    {
        score = 0;
        lives = startLives;

        remainingTime = gameDuration;

        elapsedTime = 0f;
        spawnTimer = 0f;

        gameFinished = false;
        gameActive = true;

        resultText.gameObject.SetActive(false);

        UpdateUI();

        Debug.Log("Magic Garden: игра началась!");
    }

    // ==========================================
    // ТАЙМЕР
    // ==========================================

    private void UpdateTimer()
    {
        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            FinishGame();
        }

        UpdateUI();
    }

    // ==========================================
    // ПОЯВЛЕНИЕ ФРУКТОВ
    // ==========================================

    private void UpdateSpawning()
    {
        elapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnFruit();
        }
    }

    private void SpawnFruit()
    {
        int type = Random.Range(0, 5);

        if (Random.Range(0, 100) < 5)
            type = 5;

        GameObject fruit =
            new GameObject("AR_Fruit");

        fruit.transform.SetParent(
            gameplayArea,
            false
        );

        fruit.transform.localPosition =
            new Vector3(
                Random.Range(-spawnLimitX, spawnLimitX),
                spawnHeight,
                0.02f
            );

        fruit.transform.localRotation =
            Quaternion.identity;

        fruit.transform.localScale =
            Vector3.one * fruitScale;

        SpriteRenderer renderer =
            fruit.AddComponent<SpriteRenderer>();

        renderer.sprite = fruitSprites[type];
        renderer.sortingOrder = 10;

        FruitData data = new FruitData();

        data.gameObject = fruit;
        data.isBad = type == 4;

        switch (type)
        {
            case 0:
                data.points = 1;
                break;

            case 1:
                data.points = 2;
                break;

            case 2:
                data.points = 3;
                break;

            case 3:
                data.points = 2;
                break;

            case 5:
                data.points = 5;
                break;

            default:
                data.points = 0;
                break;
        }

        fruits.Add(data);
    }

    // ==========================================
    // ДВИЖЕНИЕ И СБОР ФРУКТОВ
    // ==========================================

    private void MoveFruits()
    {
        float currentSpeed =
            fallSpeed + elapsedTime * speedIncrease;

        for (int i = fruits.Count - 1; i >= 0; i--)
        {
            FruitData fruit = fruits[i];

            if (fruit.gameObject == null)
            {
                fruits.RemoveAt(i);
                continue;
            }

            Vector3 position =
                fruit.gameObject.transform.localPosition;

            position.y -=
                currentSpeed * Time.deltaTime;

            fruit.gameObject.transform.localPosition =
                position;

            Vector3 basketPosition =
                basket.localPosition;

            bool caught =
                Mathf.Abs(position.x - basketPosition.x)
                    <= catchDistanceX &&
                Mathf.Abs(position.y - basketPosition.y)
                    <= catchDistanceY;

            if (caught)
            {
                CatchFruit(fruit);

                Destroy(fruit.gameObject);
                fruits.RemoveAt(i);

                continue;
            }

            if (position.y < -1.1f)
            {
                Destroy(fruit.gameObject);
                fruits.RemoveAt(i);
            }
        }
    }

    // ==========================================
    // ОБРАБОТКА СОБРАННОГО ФРУКТА
    // ==========================================

    private void CatchFruit(FruitData fruit)
    {
        if (fruit.isBad)
        {
            lives = Mathf.Max(0, lives - 1);

            Debug.Log(
                "Гнилое яблоко! Осталось жизней: " + lives
            );

            if (lives <= 0)
            {
                UpdateUI();
                FinishGame();
                return;
            }
        }
        else
        {
            score += fruit.points;

            Debug.Log(
                "Получено очков: +" + fruit.points
            );
        }

        UpdateUI();
    }

    // ==========================================
    // ОБНОВЛЕНИЕ ИНТЕРФЕЙСА
    // ==========================================

    private void UpdateUI()
    {
        if (scoreText == null ||
            livesText == null ||
            timerText == null)
            return;

        scoreText.text = "Очки: " + score;

        livesText.text = "Жизни: " + lives;

        int seconds =
            Mathf.CeilToInt(remainingTime);

        int minutes = seconds / 60;

        int remainingSeconds = seconds % 60;

        timerText.text =
            "Время: " +
            minutes.ToString("00") + ":" +
            remainingSeconds.ToString("00");
    }

    // ==========================================
    // ЗАВЕРШЕНИЕ ИГРЫ
    // ==========================================

    private void FinishGame()
    {
        if (gameFinished)
            return;

        gameFinished = true;
        gameActive = false;

        foreach (FruitData fruit in fruits)
        {
            if (fruit.gameObject != null)
                Destroy(fruit.gameObject);
        }

        fruits.Clear();

        resultText.gameObject.SetActive(true);

        resultText.text =
            "Игра окончена!\nОчки: " + score;

        Debug.Log(
            "Игра окончена! Итоговый счёт: " + score
        );
    }

    // ==========================================
    // СОЗДАНИЕ СПРАЙТОВ ФРУКТОВ
    // ==========================================

    private void CreateFruitSprites()
    {
        for (int i = 0; i < fruitSprites.Length; i++)
        {
            fruitSprites[i] =
                CreateFruitSprite(i);
        }
    }

    private Sprite CreateFruitSprite(int type)
    {
        const int size = 96;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode =
            FilterMode.Bilinear;

        Color[] colors =
        {
            new Color(0.9f, 0.08f, 0.08f),
            new Color(0.55f, 0.8f, 0.12f),
            new Color(1f, 0.75f, 0.05f),
            new Color(1f, 0.4f, 0.05f),
            new Color(0.45f, 0.48f, 0.12f),
            new Color(1f, 0.8f, 0.05f)
        };

        Color fruitColor = colors[type];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - 47.5f) / 41f;
                float dy = (y - 47.5f) / 41f;

                float distance =
                    dx * dx + dy * dy;

                Color pixel = Color.clear;

                if (distance <= 1f)
                    pixel = fruitColor;

                bool leaf =
                    x >= 48 && x <= 70 &&
                    y >= 76 && y <= 87;

                if (leaf)
                {
                    pixel =
                        new Color(0.12f, 0.55f, 0.12f);
                }

                if (type == 5 &&
                    distance > 0.8f &&
                    distance <= 1.2f)
                {
                    pixel =
                        new Color(1f, 0.9f, 0.2f, 0.9f);
                }

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f
        );

        generatedSprites.Add(sprite);

        return sprite;
    }

    // ==========================================
    // ОЧИСТКА
    // ==========================================

    private void OnDestroy()
    {
        foreach (FruitData fruit in fruits)
        {
            if (fruit.gameObject != null)
                Destroy(fruit.gameObject);
        }

        fruits.Clear();

        foreach (Sprite sprite in generatedSprites)
        {
            if (sprite == null)
                continue;

            Texture2D texture = sprite.texture;

            Destroy(sprite);

            if (texture != null)
                Destroy(texture);
        }

        generatedSprites.Clear();
    }
}

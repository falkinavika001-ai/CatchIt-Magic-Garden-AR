
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

/// <summary>
/// Создаёт одиночную сцену Catch It: Magic Garden.
/// Поместите этот файл в папку Assets/Editor.
/// </summary>
public class CatchItSceneBuilder : EditorWindow
{
    [MenuItem("Catch It/Создать игровую сцену")]
    public static void CreateGameScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        CreateCamera();
        CreateBackground();
        CreateOrchard();

        CatchItGameManager manager = CreateGameManager();

        GameObject player = CreatePlayer();

        manager.player = player.GetComponent<CatchItPlayer>();
        manager.fallingItemPrefab = CreateFallingItemTemplate();

        CreateCanvas(manager);
        CreateEventSystem();

        const string folder = "Assets/Scenes";

        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        EditorSceneManager.SaveScene(
            scene,
            folder + "/CatchIt.unity"
        );

        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Catch It",
            "Одиночная сцена создана: Assets/Scenes/CatchIt.unity",
            "OK"
        );
    }

    // ==========================================
    // КАМЕРА
    // ==========================================

    private static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");

        Camera camera = cameraObject.AddComponent<Camera>();

        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = new Color(0.16f, 0.25f, 0.35f);

        cameraObject.tag = "MainCamera";

        cameraObject.transform.position =
            new Vector3(0, 0, -10);

        cameraObject.AddComponent<AudioListener>();
    }

    // ==========================================
    // ФОН
    // ==========================================

    private static void CreateBackground()
    {
        CreateSpriteObject(
            "Sunset Background",
            CreateGradientSprite(),
            new Vector3(0, 0, 5),
            new Vector3(10, 10, 1),
            -100
        );
    }

    private static Sprite CreateGradientSprite()
    {
        const int width = 64;
        const int height = 128;

        Texture2D texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Color top = new Color(0.98f, 0.55f, 0.38f);
        Color bottom = new Color(0.34f, 0.22f, 0.42f);

        for (int y = 0; y < height; y++)
        {
            float t = (float)y / (height - 1);

            Color color = Color.Lerp(bottom, top, t);

            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            32
        );
    }

    // ==========================================
    // САД
    // ==========================================

    private static void CreateOrchard()
    {
        // Деревья располагаются по краям,
        // чтобы не перекрывать игровую область.

        float[] positions =
        {
            -4.4f, -3.5f, -2.6f, -1.7f,
            0f,
            1.7f, 2.6f, 3.5f, 4.4f
        };

        for (int i = 0; i < positions.Length; i++)
        {
            float y = (i % 2 == 0) ? 1.4f : 1.8f;

            float scale = (i % 3 == 0)
                ? 1.05f
                : 0.85f;

            CreateTree(
                i + 1,
                new Vector3(positions[i], y, 0),
                scale
            );
        }

        CreateRectangle(
            "Grass",
            new Vector3(0, -4.55f, 0),
            new Vector2(10, 1),
            new Color(0.25f, 0.48f, 0.25f),
            2
        );
    }

    private static void CreateTree(
        int number,
        Vector3 position,
        float scale)
    {
        GameObject tree = new GameObject("Tree " + number);

        tree.transform.position = position;
        tree.transform.localScale = Vector3.one * scale;

        CreateRectangle(
            "Trunk",
            new Vector3(0, -0.55f, 0),
            new Vector2(0.28f, 1.25f),
            new Color(0.36f, 0.20f, 0.12f),
            3,
            tree.transform
        );

        GameObject crown = CreateSpriteObject(
            "Tree Crown",
            CreateCircleSprite(new Color(0.20f, 0.43f, 0.22f)),
            new Vector3(0, 0.15f, 0),
            new Vector3(1.55f, 1.55f, 1),
            4
        );

        crown.transform.SetParent(tree.transform, true);

        GameObject crown2 = CreateSpriteObject(
            "Tree Crown Highlight",
            CreateCircleSprite(new Color(0.28f, 0.53f, 0.25f)),
            new Vector3(-0.25f, 0.38f, -0.01f),
            new Vector3(0.85f, 0.85f, 1),
            5
        );

        crown2.transform.SetParent(tree.transform, true);
    }

    // ==========================================
    // МЕНЕДЖЕР ИГРЫ
    // ==========================================

    private static CatchItGameManager CreateGameManager()
    {
        GameObject managerObject = new GameObject("Game Manager");

        return managerObject.AddComponent<CatchItGameManager>();
    }

    // ==========================================
    // ОДНА КОРЗИНА ИГРОКА
    // ==========================================

    private static GameObject CreatePlayer()
    {
        GameObject player = CreateSpriteObject(
            "Player Basket",
            CreateBasketSprite(),
            new Vector3(0f, -3.5f, 0),
            new Vector3(1.5f, 1f, 1),
            21
        );

        BoxCollider2D collider =
            player.AddComponent<BoxCollider2D>();

        collider.isTrigger = true;
        collider.size = new Vector2(0.95f, 0.7f);

        Rigidbody2D rb =
            player.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;

        CatchItPlayer controller =
            player.AddComponent<CatchItPlayer>();

        controller.minX = -3.8f;
        controller.maxX = 3.8f;

        return player;
    }

    // ==========================================
    // ШАБЛОН ПАДАЮЩЕГО ФРУКТА
    // ==========================================

    private static GameObject CreateFallingItemTemplate()
    {
        GameObject item =
            new GameObject("Falling Item Template");

        item.SetActive(false);

        SpriteRenderer renderer =
            item.AddComponent<SpriteRenderer>();

        renderer.sprite =
            CreateAppleSprite(new Color(0.9f, 0.15f, 0.12f));

        renderer.sortingOrder = 10;

        CircleCollider2D collider =
            item.AddComponent<CircleCollider2D>();

        collider.isTrigger = true;

        Rigidbody2D rb =
            item.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;

        item.AddComponent<CatchItFallingItem>();

        return item;
    }

    // ==========================================
    // ИНТЕРФЕЙС
    // ==========================================

    private static void CreateCanvas(CatchItGameManager manager)
    {
        GameObject canvasObject = new GameObject("Canvas");

        Canvas canvas = canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        manager.scoreText = CreateText(
            canvasObject.transform,
            "Score",
            "СЧЁТ: 0",
            new Vector2(0, 1),
            new Vector2(45, -35),
            new Vector2(350, 65),
            34,
            TextAnchor.MiddleLeft
        );

        manager.livesText = CreateText(
            canvasObject.transform,
            "Lives",
            "ЖИЗНИ: 5",
            new Vector2(0, 1),
            new Vector2(45, -85),
            new Vector2(350, 55),
            28,
            TextAnchor.MiddleLeft
        );

        manager.timerText = CreateText(
            canvasObject.transform,
            "Timer",
            "ВРЕМЯ: 100",
            new Vector2(0.5f, 1),
            new Vector2(0, -35),
            new Vector2(350, 70),
            38,
            TextAnchor.MiddleCenter
        );

        // Стартовая панель.
        GameObject startPanel = new GameObject("Start Panel");

        startPanel.transform.SetParent(
            canvasObject.transform,
            false
        );

        Image panelImage =
            startPanel.AddComponent<Image>();

        panelImage.color =
            new Color(0.05f, 0.10f, 0.12f, 0.88f);

        RectTransform panelRect =
            startPanel.GetComponent<RectTransform>();

        SetRect(
            panelRect,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(650, 400)
        );

        Text title = CreateText(
            startPanel.transform,
            "Panel Title",
            "CATCH IT: MAGIC GARDEN\n\nЛови фрукты и набирай очки!",
            new Vector2(0.5f, 0.72f),
            new Vector2(0, 0),
            new Vector2(580, 180),
            38,
            TextAnchor.MiddleCenter
        );

        title.color = Color.white;

        // Кнопка начала игры.
        GameObject buttonObject =
            new GameObject("Start Button");

        buttonObject.transform.SetParent(
            startPanel.transform,
            false
        );

        Image buttonImage =
            buttonObject.AddComponent<Image>();

        buttonImage.color =
            new Color(0.25f, 0.62f, 0.32f);

        Button button =
            buttonObject.AddComponent<Button>();

        RectTransform buttonRect =
            buttonObject.GetComponent<RectTransform>();

        SetRect(
            buttonRect,
            new Vector2(0.5f, 0.25f),
            Vector2.zero,
            new Vector2(300, 75)
        );

        Text buttonText = CreateText(
            buttonObject.transform,
            "Button Text",
            "НАЧАТЬ ИГРУ",
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(290, 65),
            30,
            TextAnchor.MiddleCenter
        );

        buttonText.color = Color.white;

        manager.startPanel = startPanel;
        manager.panelTitle = title;
        manager.startButton = button;
        manager.startButtonText = buttonText;
    }

    // ==========================================
    // EVENT SYSTEM
    // ==========================================

    private static void CreateEventSystem()
    {
        GameObject eventSystem =
            new GameObject("EventSystem");

        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    // ==========================================
    // СОЗДАНИЕ ТЕКСТА
    // ==========================================

    private static Text CreateText(
        Transform parent,
        string objectName,
        string value,
        Vector2 anchor,
        Vector2 anchoredPosition,
        Vector2 size,
        int fontSize,
        TextAnchor alignment)
    {
        GameObject textObject =
            new GameObject(objectName);

        textObject.transform.SetParent(parent, false);

        Text text = textObject.AddComponent<Text>();

        text.text = value;
        text.font =
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;

        text.horizontalOverflow =
            HorizontalWrapMode.Wrap;

        text.verticalOverflow =
            VerticalWrapMode.Overflow;

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        SetRect(
            rect,
            anchor,
            anchoredPosition,
            size
        );

        return text;
    }

    // ==========================================
    // НАСТРОЙКА RECT TRANSFORM
    // ==========================================

    private static void SetRect(
        RectTransform rect,
        Vector2 anchor,
        Vector2 anchoredPosition,
        Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    // ==========================================
    // СОЗДАНИЕ ОБЪЕКТОВ СО SPRITE RENDERER
    // ==========================================

    private static GameObject CreateSpriteObject(
        string objectName,
        Sprite sprite,
        Vector3 position,
        Vector3 scale,
        int sortingOrder)
    {
        GameObject gameObject =
            new GameObject(objectName);

        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;

        SpriteRenderer renderer =
            gameObject.AddComponent<SpriteRenderer>();

        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;

        return gameObject;
    }

    // ==========================================
    // СОЗДАНИЕ ПРЯМОУГОЛЬНИКОВ
    // ==========================================

    private static GameObject CreateRectangle(
        string objectName,
        Vector3 position,
        Vector2 size,
        Color color,
        int sortingOrder,
        Transform parent = null)
    {
        GameObject rectangle = CreateSpriteObject(
            objectName,
            CreateSquareSprite(color),
            position,
            new Vector3(size.x, size.y, 1),
            sortingOrder
        );

        if (parent != null)
            rectangle.transform.SetParent(parent, true);

        return rectangle;
    }

    // ==========================================
    // КВАДРАТНЫЙ SPRITE
    // ==========================================

    private static Sprite CreateSquareSprite(Color color)
    {
        Texture2D texture = new Texture2D(
            2,
            2,
            TextureFormat.RGBA32,
            false
        );

        texture.SetPixels(
            new[] { color, color, color, color }
        );

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 2, 2),
            new Vector2(0.5f, 0.5f),
            1
        );
    }

    // ==========================================
    // КРУГЛЫЙ SPRITE
    // ==========================================

    private static Sprite CreateCircleSprite(Color color)
    {
        return CreateEllipseSprite(color, 128, 128);
    }

    private static Sprite CreateEllipseSprite(
        Color color,
        int width,
        int height)
    {
        Texture2D texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Vector2 center =
            new Vector2((width - 1) / 2f, (height - 1) / 2f);

        float rx = width * 0.48f;
        float ry = height * 0.48f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = (x - center.x) / rx;
                float dy = (y - center.y) / ry;

                texture.SetPixel(
                    x,
                    y,
                    dx * dx + dy * dy <= 1f
                        ? color
                        : Color.clear
                );
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            64
        );
    }

    // ==========================================
    // СОЗДАНИЕ ЯБЛОКА
    // ==========================================

    private static Sprite CreateAppleSprite(Color color)
    {
        const int size = 128;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Vector2 center = new Vector2(64, 59);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center.x) / 43f;
                float dy = (y - center.y) / 48f;

                float d = dx * dx + dy * dy;

                Color pixel = Color.clear;

                if (d <= 1f)
                {
                    float shade = Mathf.Clamp01(
                        0.82f + (y / 128f) * 0.22f
                    );

                    pixel = color * shade;
                    pixel.a = 1;
                }

                // Небольшое углубление сверху яблока.
                if (y > 103 && x > 53 && x < 75)
                    pixel = Color.clear;

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            64
        );
    }

    // ==========================================
    // СОЗДАНИЕ КОРЗИНЫ
    // ==========================================

    private static Sprite CreateBasketSprite()
    {
        const int width = 160;
        const int height = 100;

        Texture2D texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Color basket = new Color(0.55f, 0.29f, 0.12f);
        Color bright = new Color(0.76f, 0.45f, 0.20f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool inside =
                    y >= 20 && y <= 75 &&
                    x >= 18 && x <= 142;

                bool rim =
                    y >= 68 && y <= 82 &&
                    x >= 12 && x <= 148;

                bool handle = false;

                float dx = (x - 80) / 53f;
                float dy = (y - 47) / 43f;

                float d = dx * dx + dy * dy;

                if (d <= 1.0f && d >= 0.78f && y >= 45)
                    handle = true;

                Color pixel = Color.clear;

                if (inside)
                {
                    pixel = ((x / 14) % 2 == 0)
                        ? basket
                        : bright;
                }

                if (rim)
                    pixel = bright;

                if (handle)
                    pixel = basket;

                texture.SetPixel(x, y, pixel);
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            64
        );
    }
}

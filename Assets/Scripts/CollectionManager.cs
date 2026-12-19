using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Counts the coins, shows the objective box (top left) and the
/// MISSION COMPLETE screen, matching the storyboard. The HUD is built
/// in code, so you only need to put this script on one GameObject.
/// </summary>
public class CollectionManager : MonoBehaviour
{
    public static CollectionManager Instance { get; private set; }

    [Header("Texts")]
    public string objectiveTitle = "COLLECT ALL THE COINS";
    public string counterLabel = "Coins collected";
    public string winTitle = "MISSION COMPLETE";
    public string winSubtitleFormat = "All {0} coins collected";
    public string restartHint = "Press R to restart";
    public string timerLabel = "Time";
    public string winTimeFormat = "Completed in {0}";

    [Header("Colors")]
    public Color boxColor = new Color(0.45f, 0.06f, 0.09f, 0.85f);
    public Color titleColor = new Color(1f, 0.55f, 0.1f);
    public Color winColor = new Color(1f, 0.78f, 0.1f);

    [Header("Win")]
    public AudioClip winSound;
    public KeyCode restartKey = KeyCode.R;

    public int Collected { get; private set; }
    public int Total { get; private set; }
    public float ElapsedTime { get; private set; }

    Text counterText;
    Text timerText;
    GameObject winPanel;
    Text winSubtitleText;
    Text winTimeText;
    bool hasWon;
    Font font;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildHud();
    }

    void Start()
    {
        Total = FindObjectsOfType<Collectible>().Length;
        Collected = 0;
        ElapsedTime = 0f;
        UpdateCounter();
        UpdateTimer();
    }

    void Update()
    {
        if (!hasWon)
        {
            ElapsedTime += Time.deltaTime;
            UpdateTimer();
        }
        else if (Input.GetKeyDown(restartKey))
        {
            Time.timeScale = 1f;
            // Load by name: buildIndex is -1 when the scene is not in Build Settings.
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void UpdateTimer()
    {
        timerText.text = $"{timerLabel}: {FormatTime(ElapsedTime)}";
    }

    static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        return $"{total / 60:00}:{total % 60:00}";
    }

    public void Collect()
    {
        if (hasWon) return;
        Collected++;
        UpdateCounter();
        if (Collected >= Total) Win();
    }

    void UpdateCounter()
    {
        counterText.text = $"{counterLabel}: {Collected} / {Total}";
    }

    void Win()
    {
        hasWon = true;
        UpdateTimer();
        winSubtitleText.text = string.Format(winSubtitleFormat, Total);
        winTimeText.text = string.Format(winTimeFormat, FormatTime(ElapsedTime));
        winPanel.SetActive(true);

        if (winSound != null)
            AudioSource.PlayClipAtPoint(winSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero);

        // Freeze the game and stop the mouse from turning the camera.
        FirstPersonLook look = FindObjectOfType<FirstPersonLook>();
        if (look != null) look.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ---------- UI construction ----------

    void BuildHud()
    {
        GameObject canvasGO = new GameObject("CollectionHUD", typeof(Canvas), typeof(CanvasScaler));
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Objective box, top left
        RectTransform box = CreateImage("ObjectiveBox", canvasGO.transform, boxColor);
        box.anchorMin = box.anchorMax = box.pivot = new Vector2(0f, 1f);
        box.anchoredPosition = new Vector2(30f, -30f);
        box.sizeDelta = new Vector2(460f, 136f);

        Text title = CreateText("Title", box, objectiveTitle, 28, titleColor, FontStyle.Bold, TextAnchor.UpperLeft);
        Place(title.rectTransform, new Vector2(18f, -12f), new Vector2(430f, 36f));

        counterText = CreateText("Counter", box, "", 26, Color.white, FontStyle.Normal, TextAnchor.UpperLeft);
        Place(counterText.rectTransform, new Vector2(18f, -52f), new Vector2(430f, 34f));

        timerText = CreateText("Timer", box, "", 26, Color.white, FontStyle.Normal, TextAnchor.UpperLeft);
        Place(timerText.rectTransform, new Vector2(18f, -88f), new Vector2(430f, 34f));

        // Win screen, full screen
        RectTransform panel = CreateImage("WinPanel", canvasGO.transform, new Color(0f, 0f, 0f, 0.65f));
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        winPanel = panel.gameObject;

        Text winText = CreateText("WinTitle", panel, winTitle, 110, winColor, FontStyle.Bold, TextAnchor.MiddleCenter);
        Center(winText.rectTransform, 60f, 160f);

        winSubtitleText = CreateText("WinSubtitle", panel, "", 40, Color.white, FontStyle.Normal, TextAnchor.MiddleCenter);
        Center(winSubtitleText.rectTransform, -40f, 60f);

        winTimeText = CreateText("WinTime", panel, "", 34, winColor, FontStyle.Normal, TextAnchor.MiddleCenter);
        Center(winTimeText.rectTransform, -100f, 50f);

        Text hint = CreateText("RestartHint", panel, restartHint, 28, new Color(1f, 1f, 1f, 0.7f), FontStyle.Italic, TextAnchor.MiddleCenter);
        Center(hint.rectTransform, -165f, 50f);

        winPanel.SetActive(false);
    }

    RectTransform CreateImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go.GetComponent<RectTransform>();
    }

    Text CreateText(string name, Transform parent, string content, int size, Color color, FontStyle style, TextAnchor anchor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text t = go.GetComponent<Text>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.alignment = anchor;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.5f);
        return t;
    }

    static void Place(RectTransform rt, Vector2 topLeftOffset, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = topLeftOffset;
        rt.sizeDelta = size;
    }

    static void Center(RectTransform rt, float y, float height)
    {
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(0f, height);
    }
}

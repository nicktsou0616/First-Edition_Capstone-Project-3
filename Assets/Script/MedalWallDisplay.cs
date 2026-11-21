using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays saved achievements inside the existing bedroom medal panel.</summary>
[RequireComponent(typeof(RectTransform))]
public class MedalWallDisplay : MonoBehaviour
{
    [Header("徽章圖片（留空時顯示暫用圖）")]
    [SerializeField] private Sprite bronzeIcon;
    [SerializeField] private Sprite silverIcon;

    [Header("測試顯示（僅在 Inspector 勾選，不變更存檔）")]
    [SerializeField] private bool testShowBronze;
    [SerializeField] private bool testShowSilver;

    private TMP_FontAsset chineseFont;
    private bool built;
    private bool lastTestShowBronze;
    private bool lastTestShowSilver;
    private GameObject bronzeCard;
    private GameObject silverCard;
    private TextMeshProUGUI emptyText;
    private GameObject detailRoot;
    private Image detailIcon;
    private TextMeshProUGUI detailName;
    private TextMeshProUGUI detailCondition;

    private void Awake()
    {
        chineseFont = Resources.Load<TMP_FontAsset>(
            "Fonts & Materials/GenSekiGothic2TW-M SDF");
    }

    private void OnEnable()
    {
        if (!built) BuildUI();
        AchievementManager.ProgressChanged += Refresh;
        Refresh();
        lastTestShowBronze = testShowBronze;
        lastTestShowSilver = testShowSilver;
    }

    private void OnDisable()
    {
        AchievementManager.ProgressChanged -= Refresh;
    }

    private void Update()
    {
        if (lastTestShowBronze == testShowBronze &&
            lastTestShowSilver == testShowSilver) return;

        lastTestShowBronze = testShowBronze;
        lastTestShowSilver = testShowSilver;
        Refresh();
    }

    private void BuildUI()
    {
        if (chineseFont == null)
        {
            Debug.LogError("MedalWallDisplay：找不到繁中 TMP 字體。", this);
            return;
        }

        built = true;
        RectTransform parent = (RectTransform)transform;
        CreateText("MedalWallTitle", parent, "勳章牆", 52f,
            new Vector2(0f, 252f), new Vector2(720f, 76f), Color.white);

        bronzeCard = CreateCard(parent, AchievementId.SlimeCleaningRookie);
        silverCard = CreateCard(parent, AchievementId.SlimeConqueror);

        emptyText = CreateText("NoMedals", parent, "尚未獲得徽章", 46f,
            new Vector2(0f, 0f), new Vector2(780f, 90f), Color.white);

        BuildDetail(parent);

        Transform closeButton = transform.Find("CloseButton");
        if (closeButton != null) closeButton.SetAsLastSibling();
    }

    private GameObject CreateCard(RectTransform parent, AchievementId id)
    {
        Button card = CreateButton("Medal_" + id, parent, Vector2.zero,
            new Vector2(190f, 197.5f), Color.clear);
        RectTransform cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = cardRect.anchorMax = cardRect.pivot = new Vector2(0f, 1f);
        Image icon = CreateImage("Icon", card.transform, GetIcon(id),
            new Vector2(95f, -76.25f), new Vector2(95f, 95f));
        icon.preserveAspect = true;
        CreateText("Name", card.transform, AchievementManager.GetName(id),
            18f, new Vector2(95f, -175.25f), new Vector2(175f, 38f));
        card.onClick.AddListener(() => ShowDetail(id));
        return card.gameObject;
    }

    private void BuildDetail(RectTransform parent)
    {
        Image backdrop = CreateImage("MedalDetail", parent, null,
            Vector2.zero, new Vector2(1070f, 550f));
        backdrop.color = new Color(0.97f, 0.89f, 0.86f, 0.99f);
        backdrop.raycastTarget = true;
        detailRoot = backdrop.gameObject;

        detailIcon = CreateImage("LargeIcon", backdrop.transform, null,
            new Vector2(0f, 92f), new Vector2(250f, 250f));
        detailIcon.preserveAspect = true;
        detailName = CreateText("MedalName", backdrop.transform, "", 46f,
            new Vector2(0f, -79f), new Vector2(850f, 70f));
        detailCondition = CreateText("Condition", backdrop.transform, "", 34f,
            new Vector2(0f, -165f), new Vector2(930f, 105f));

        Button back = CreateButton("BackToMedals", backdrop.transform,
            new Vector2(-395f, 220f), new Vector2(190f, 58f),
            new Color(0.35f, 0.17f, 0.21f, 1f));
        CreateText("Label", back.transform, "返回列表", 29f,
            Vector2.zero, new Vector2(185f, 54f), Color.white);
        back.onClick.AddListener(() => detailRoot.SetActive(false));
        detailRoot.SetActive(false);
    }

    private void ShowDetail(AchievementId id)
    {
        detailIcon.sprite = GetIcon(id);
        detailName.text = AchievementManager.GetName(id);
        detailCondition.text = "達成條件：" + AchievementManager.GetCondition(id);
        detailRoot.SetActive(true);
        detailRoot.transform.SetAsLastSibling();
        Transform closeButton = transform.Find("CloseButton");
        if (closeButton != null) closeButton.SetAsLastSibling();
    }

    private void Refresh()
    {
        if (!built) return;

        bool showBronze = AchievementManager.IsUnlocked(
            AchievementId.SlimeCleaningRookie) || testShowBronze;
        bool showSilver = AchievementManager.IsUnlocked(
            AchievementId.SlimeConqueror) || testShowSilver;
        bronzeCard.SetActive(showBronze);
        silverCard.SetActive(showSilver);
        int nextSlot = 0;
        if (showBronze) PlaceCard(bronzeCard, nextSlot++);
        if (showSilver) PlaceCard(silverCard, nextSlot);
        emptyText.gameObject.SetActive(!showBronze && !showSilver);
        if (detailRoot != null) detailRoot.SetActive(false);
    }

    private Sprite GetIcon(AchievementId id)
    {
        if (id == AchievementId.SlimeConqueror)
            return silverIcon != null ? silverIcon : MedalIconFactory.Silver;
        return bronzeIcon != null ? bronzeIcon : MedalIconFactory.Bronze;
    }

    private static void PlaceCard(GameObject card, int slot)
    {
        const int columns = 5;
        const float columnSpacing = 210f;
        const float rowSpacing = 210f;
        int column = slot % columns;
        int row = slot / columns;
        ((RectTransform)card.transform).anchoredPosition =
            new Vector2(40f + column * columnSpacing,
                -40f - row * rowSpacing);
    }

    private static Button CreateButton(string name, Transform parent,
        Vector2 position, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        Place(rect, position, size);
        Image image = go.GetComponent<Image>();
        image.color = color;
        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        return button;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite,
        Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        Place(rect, position, size);
        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private TextMeshProUGUI CreateText(string name, Transform parent, string value,
        float size, Vector2 position, Vector2 dimensions, Color? color = null)
    {
        GameObject go = new GameObject(name, typeof(RectTransform),
            typeof(TextMeshProUGUI));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        Place(rect, position, dimensions);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.font = chineseFont;
        text.fontSharedMaterial = chineseFont.material;
        text.text = value;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color ?? new Color(0.22f, 0.10f, 0.12f, 1f);
        text.raycastTarget = false;
        return text;
    }

    private static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}

internal static class MedalIconFactory
{
    private static Sprite bronze;
    private static Sprite silver;

    public static Sprite Bronze => bronze != null ? bronze :
        (bronze = Create(new Color(0.75f, 0.43f, 0.20f, 1f)));
    public static Sprite Silver => silver != null ? silver :
        (silver = Create(new Color(0.78f, 0.83f, 0.87f, 1f)));

    private static Sprite Create(Color metal)
    {
        const int size = 256;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            Color color = Color.clear;
            bool ribbon = y > 122 && y < 246 &&
                ((x > 77 && x < 117) || (x > 139 && x < 179));
            if (ribbon) color = new Color(0.48f, 0.13f, 0.23f, 1f);

            float dx = x - 128f;
            float dy = y - 117f;
            float distance = Mathf.Sqrt(dx * dx + dy * dy);
            if (distance < 98f)
            {
                if (distance > 89f)
                    color = metal * 0.55f;
                else if (distance > 78f)
                    color = Color.Lerp(metal, Color.white, 0.45f);
                else
                    color = Color.Lerp(metal, Color.white,
                        Mathf.Clamp01((x + y - 105f) / 440f) * 0.25f);

                if (Mathf.Abs(dx) + Mathf.Abs(dy) < 39f)
                    color = Color.Lerp(metal, Color.white, 0.68f);
                color.a = 1f;
            }
            texture.SetPixel(x, y, color);
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f));
    }
}

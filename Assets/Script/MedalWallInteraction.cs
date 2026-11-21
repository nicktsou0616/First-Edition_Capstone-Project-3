using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider2D))]
public class MedalWallInteraction : MonoBehaviour
{
    [Header("互動")]
    [SerializeField] private KeyCode interactKey = KeyCode.Space;

    [Header("鏡頭")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Transform focusPoint;
    [SerializeField, Min(1f)] private float zoomOrthographicSize = 18f;
    [SerializeField, Min(0.01f)] private float animationDuration = 0.5f;

    [Header("面板")]
    [SerializeField] private GameObject panelRoot;       // MedalWallCanvas
    [SerializeField] private RectTransform panelRect;   // MedalWallPanel
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private Button closeButton;
    [SerializeField, Range(0.1f, 1f)]
    private float collapsedScale = 0.85f;

    [Header("互動提示")]
    [SerializeField] private CanvasGroup interactionPrompt;
    [SerializeField, Min(0.1f)] private float promptFadeSpeed = 4f;
    [SerializeField] private TMP_FontAsset promptFont;
    [SerializeField] private string promptText = "按空白鍵以互動";

    private PlayerController player;
    private bool playerInRange;
    private bool playerWasEnabled;
    private bool isOpen;
    private bool isAnimating;

    private Vector3 originalCameraPosition;
    private float originalOrthographicSize;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;

        if (targetCamera == null || focusPoint == null ||
            panelRoot == null || panelRect == null ||
            panelCanvasGroup == null || closeButton == null)
        {
            Debug.LogError("MedalWallInteraction：Inspector 引用尚未綁齊。", this);
            enabled = false;
            return;
        }

        if (!targetCamera.orthographic)
        {
            Debug.LogError("MedalWallInteraction：目標攝影機必須是正交攝影機。", this);
            enabled = false;
            return;
        }


        SetupInteractionPrompt();
        if (interactionPrompt == null)
        {
            enabled = false;
            return;
        }

        interactionPrompt.alpha = 0f;
        interactionPrompt.interactable = false;
        interactionPrompt.blocksRaycasts = false;

        closeButton.onClick.AddListener(ClosePanel);
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        panelRoot.SetActive(false);
    }

    private void SetupInteractionPrompt()
    {
        if (promptFont == null)
            promptFont = Resources.Load<TMP_FontAsset>(
                "Fonts & Materials/GenSekiGothic2TW-M SDF");

        if (promptFont == null)
        {
            Debug.LogError("MedalWallInteraction：找不到繁中 TMP 字體。", this);
            return;
        }

        // The panel starts inactive; a prompt beneath it could never be seen.
        if (interactionPrompt != null &&
            !interactionPrompt.transform.IsChildOf(panelRoot.transform))
        {
            interactionPrompt.gameObject.SetActive(true);
            foreach (TextMeshProUGUI label in
                interactionPrompt.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                label.font = promptFont;
                label.fontSharedMaterial = promptFont.material;
            }
            return;
        }

        GameObject root = new GameObject(
            "MedalWallHintCanvas", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup));
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.position = transform.position + new Vector3(0f, 16f, -2f);
        rect.sizeDelta = new Vector2(600f, 120f);
        rect.localScale = Vector3.one * 0.04f;

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = targetCamera;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 50;
        interactionPrompt = root.GetComponent<CanvasGroup>();

        GameObject background = new GameObject(
            "Background", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        RectTransform backgroundRect = background.GetComponent<RectTransform>();
        backgroundRect.SetParent(rect, false);
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        Image image = background.GetComponent<Image>();
        image.color = new Color(0.15f, 0.08f, 0.10f, 0.7f);
        image.raycastTarget = false;

        GameObject textObject = new GameObject(
            "PromptText", typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.SetParent(rect, false);
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 4f);
        textRect.offsetMax = new Vector2(-12f, -4f);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = promptFont;
        text.fontSharedMaterial = promptFont.material;
        text.text = promptText;
        text.fontSize = 48f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
    }

    private void OnDestroy()
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePanel);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponentInParent<PlayerController>();
        playerInRange = player != null;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    private void Update()
    {
        bool canInteract =
            playerInRange &&
            player != null &&
            player.enabled &&
            !isOpen &&
            !isAnimating &&
            !StoryManager.Instance.isPlayingStory;

        float targetAlpha = canInteract ? 1f : 0f;
        interactionPrompt.alpha = Mathf.MoveTowards(
            interactionPrompt.alpha,
            targetAlpha,
            promptFadeSpeed * Time.unscaledDeltaTime
        );

        if (isAnimating || !Input.GetKeyDown(interactKey))
            return;

        // 面板開著時，空白鍵執行與右上角按鈕相同的關閉流程。
        // 必須先判斷這裡，因為開面板時 player.enabled 會變成 false。
        if (isOpen)
        {
            ClosePanel();
            return;
        }

        if (canInteract)
            OpenPanel();
    }

    private void OpenPanel()
    {
        isOpen = true;
        isAnimating = true;

        originalCameraPosition = targetCamera.transform.position;
        originalOrthographicSize = targetCamera.orthographicSize;

        playerWasEnabled = player.enabled;
        player.enabled = false;

        interactionPrompt.alpha = 0f;

        panelRoot.SetActive(true);
        panelRect.localScale = Vector3.one * collapsedScale;
        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;

        StartCoroutine(AnimatePanel(true));
    }

    public void ClosePanel()
    {
        if (!isOpen || isAnimating) return;

        isAnimating = true;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        StartCoroutine(AnimatePanel(false));
    }

    private IEnumerator AnimatePanel(bool opening)
    {
        Vector3 cameraStart = targetCamera.transform.position;
        float sizeStart = targetCamera.orthographicSize;
        float scaleStart = panelRect.localScale.x;
        float alphaStart = panelCanvasGroup.alpha;

        Vector3 cameraEnd = opening
            ? new Vector3(
                focusPoint.position.x,
                focusPoint.position.y,
                originalCameraPosition.z)
            : originalCameraPosition;

        float sizeEnd = opening
            ? zoomOrthographicSize
            : originalOrthographicSize;

        float scaleEnd = opening ? 1f : collapsedScale;
        float alphaEnd = opening ? 1f : 0f;

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            targetCamera.transform.position =
                Vector3.Lerp(cameraStart, cameraEnd, smooth);
            targetCamera.orthographicSize =
                Mathf.Lerp(sizeStart, sizeEnd, smooth);
            panelRect.localScale =
                Vector3.one * Mathf.Lerp(scaleStart, scaleEnd, smooth);
            panelCanvasGroup.alpha =
                Mathf.Lerp(alphaStart, alphaEnd, smooth);

            yield return null;
        }

        targetCamera.transform.position = cameraEnd;
        targetCamera.orthographicSize = sizeEnd;
        panelRect.localScale = Vector3.one * scaleEnd;
        panelCanvasGroup.alpha = alphaEnd;

        if (opening)
        {
            panelCanvasGroup.interactable = true;
            panelCanvasGroup.blocksRaycasts = true;
        }
        else
        {
            panelRoot.SetActive(false);
            isOpen = false;

            // 若此時劇情開始，不搶先解除劇情系統的移動鎖定。
            if (player != null && playerWasEnabled &&
                !StoryManager.Instance.isPlayingStory)
                player.enabled = true;
        }

        isAnimating = false;
    }
}

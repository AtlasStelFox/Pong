using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    private const string TitleLabel = "PONG";
    private const string PlayLabel = "Gioca";
    private const string HintLabel = "Oppure premi INVIO o SPAZIO";


    public event Action PlayClicked;

    private GameObject root;
    private TMP_Text subtitleText;

    private void Awake()
    {
        EnsureEventSystem();
        BuildMenu();
    }

    
    public void Show(string subtitle)
    {
        subtitleText.text = subtitle;
        root.SetActive(true);
    }

    
    public void Hide()
    {
        root.SetActive(false);
        ClearSelection();
    }

    private void BuildMenu()
    {
        root = new GameObject("MenuCanvas", typeof(RectTransform));
        root.transform.SetParent(transform, false);

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        root.AddComponent<GraphicRaycaster>();

        
        GameObject background = CreateUIObject("Background", root.transform);
        Image backgroundImage = background.AddComponent<Image>();
        backgroundImage.color = new Color(0f, 0f, 0f, 0.8f);
        Stretch(background.GetComponent<RectTransform>());

        TMP_Text title = CreateText("Title", background.transform, TitleLabel, 160f, Color.white,
            new Vector2(0f, 300f), new Vector2(1200f, 220f));
        title.fontStyle = FontStyles.Bold;

        subtitleText = CreateText("Subtitle", background.transform, string.Empty, 56f,
            new Color(1f, 0.85f, 0.3f, 1f), new Vector2(0f, 110f), new Vector2(1400f, 160f));

        Button playButton = CreateButton("PlayButton", background.transform, PlayLabel,
            new Vector2(0f, -90f), new Vector2(700f, 140f));
        playButton.onClick.AddListener(() =>
        {
            ClearSelection();
            PlayClicked?.Invoke();
        });

        CreateText("Hint", background.transform, HintLabel, 36f, new Color(1f, 1f, 1f, 0.6f),
            new Vector2(0f, -250f), new Vector2(1000f, 80f));
    }

    private static void EnsureEventSystem()
    {
#if UNITY_2023_1_OR_NEWER
        EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
#else
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
#endif

        if (eventSystem == null)
        {
            eventSystem = new GameObject("EventSystem").AddComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() != null) return;

        
        StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (legacyModule != null)
        {
            legacyModule.enabled = false;
            Destroy(legacyModule);
        }

        InputSystemUIInputModule module = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
    }

    private static void ClearSelection()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject uiObject = new GameObject(name, typeof(RectTransform));
        uiObject.transform.SetParent(parent, false);
        return uiObject;
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static TMP_Text CreateText(string name, Transform parent, string content, float fontSize,
        Color color, Vector2 position, Vector2 size)
    {
        GameObject textObject = CreateUIObject(name, parent);
        SetRect(textObject.GetComponent<RectTransform>(), position, size);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false; 
        return text;
    }

    private static Button CreateButton(string name, Transform parent, string label, Vector2 position, Vector2 size)
    {
        GameObject buttonObject = CreateUIObject(name, parent);
        SetRect(buttonObject.GetComponent<RectTransform>(), position, size);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.2f, 0.55f, 0.95f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;

        
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
        colors.selectedColor = colors.normalColor;
        button.colors = colors;

        TMP_Text labelText = CreateText("Label", buttonObject.transform, label, 64f, Color.white,
            Vector2.zero, Vector2.zero);
        Stretch(labelText.rectTransform);

        return button;
    }
}

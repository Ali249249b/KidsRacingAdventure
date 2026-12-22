using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class RuntimeUIFactory
{
    static Font cachedFont;

    public static Font GetFont()
    {
        if (cachedFont != null) return cachedFont;
        cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (cachedFont == null) cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return cachedFont;
    }

    public static Canvas CreateCanvas(string name, int sortOrder = 0)
    {
        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortOrder;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();

        if (EventSystem.current == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
        return canvas;
    }

    public static RectTransform CreatePanel(Transform parent, string name, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        return rt;
    }

    public static Text CreateText(Transform parent, string name, string content, int fontSize,
        Color color, TextAnchor alignment,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var txt = go.AddComponent<Text>();
        txt.font = GetFont();
        txt.text = content;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = alignment;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        return txt;
    }

    public static Button CreateButton(Transform parent, string name, string label, int fontSize,
        Color bgColor, Color textColor,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size,
        UnityEngine.Events.UnityAction onClick)
    {
        var rt = CreatePanel(parent, name, bgColor, anchorMin, anchorMax, pivot, anchoredPos, size);
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = rt.GetComponent<Image>();

        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
        cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        btn.colors = cb;

        CreateText(rt, "Label", label, fontSize, textColor, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        if (onClick != null)
            btn.onClick.AddListener(onClick);

        return btn;
    }

    public static Toggle CreateToggle(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size,
        bool initial, UnityEngine.Events.UnityAction<bool> onChanged)
    {
        var rt = CreatePanel(parent, name, new Color(1f, 1f, 1f, 0.15f), anchorMin, anchorMax, pivot, anchoredPos, size);
        var toggle = rt.gameObject.AddComponent<Toggle>();

        var box = CreatePanel(rt, "Box", Color.white, new Vector2(0, 0.5f), new Vector2(0, 0.5f),
            new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(44, 44));

        var check = CreatePanel(box, "Check", new Color(0.2f, 0.85f, 0.35f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(28, 28));

        CreateText(rt, "Label", label, 34, Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f), new Vector2(70, 0), new Vector2(-60, 0));

        toggle.targetGraphic = box.GetComponent<Image>();
        toggle.graphic = check.GetComponent<Image>();
        toggle.isOn = initial;
        if (onChanged != null)
            toggle.onValueChanged.AddListener(onChanged);

        return toggle;
    }
}

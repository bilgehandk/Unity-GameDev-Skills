using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Pads a UIDocument's root (or the element named <see cref="targetName"/>) by the safe-area insets,
/// converted from screen pixels to panel units. Keep full-screen backgrounds in another element or document.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public sealed class SafeAreaPanel : MonoBehaviour
{
    [Tooltip("Element to pad. Empty = the document's root element.")]
    [SerializeField] string targetName = "";

    VisualElement target;
    Rect lastSafeArea;
    Vector2Int lastScreenSize;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        target = string.IsNullOrEmpty(targetName) ? root : root.Q(targetName);
        target?.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        Apply();
    }

    void OnDisable() => target?.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);

    void Update()
    {
        if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
            Apply();
    }

    void OnGeometryChanged(GeometryChangedEvent _) => Apply();

    void Apply()
    {
        if (target?.panel == null) return;
        lastSafeArea = Screen.safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        // Screen.safeArea has a bottom-left origin; panel space has a top-left origin.
        // Top inset is Screen.height - (y + height), not Screen.height - y.
        Rect s = lastSafeArea;
        Vector2 topLeft = RuntimePanelUtils.ScreenToPanel(target.panel, new Vector2(s.xMin, Screen.height - s.yMax));
        Vector2 bottomRight = RuntimePanelUtils.ScreenToPanel(target.panel, new Vector2(Screen.width - s.xMax, s.yMin));

        target.style.paddingLeft = topLeft.x;
        target.style.paddingTop = topLeft.y;
        target.style.paddingRight = bottomRight.x;
        target.style.paddingBottom = bottomRight.y;
    }
}

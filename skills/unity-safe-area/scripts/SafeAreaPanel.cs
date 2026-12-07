using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Pads a UIDocument's root (or the element named <see cref="targetName"/>) by the safe-area insets,
/// converted from screen pixels to panel units. Keep full-screen backgrounds in another element or document.
/// The target is resolved lazily, because UIDocument may build (or rebuild) its root after this OnEnable.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public sealed class SafeAreaPanel : MonoBehaviour
{
    [Tooltip("Element to pad. Empty = the document's root element.")]
    [SerializeField] string targetName = "";

    UIDocument document;
    VisualElement target;
    Rect lastSafeArea;
    Vector2Int lastScreenSize;

    void OnEnable() => document = GetComponent<UIDocument>();

    void OnDisable() => SetTarget(null);

    void Update()
    {
        VisualElement root = document != null ? document.rootVisualElement : null;
        VisualElement wanted = root == null ? null
            : string.IsNullOrEmpty(targetName) ? root : root.Q(targetName);
        if (wanted != target)
        {
            SetTarget(wanted);
            Apply();
        }
        else if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
        {
            Apply();
        }
    }

    void SetTarget(VisualElement element)
    {
        target?.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        target = element;
        target?.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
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

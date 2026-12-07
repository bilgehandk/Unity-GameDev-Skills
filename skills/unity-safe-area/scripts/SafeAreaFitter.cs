using UnityEngine;

/// <summary>
/// Fits this RectTransform to Screen.safeArea. Put it on a stretch-anchored child of a
/// screen-space Canvas ("SafeAreaRoot"); keep full-bleed backgrounds outside it.
/// For uGUI 2.6+ prefer the built-in SafeArea component.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class SafeAreaFitter : MonoBehaviour
{
    [SerializeField] bool top = true;
    [SerializeField] bool bottom = true;
    [SerializeField] bool left = true;
    [SerializeField] bool right = true;

    RectTransform rect;
    Rect lastSafeArea;
    Vector2Int lastScreenSize;
    ScreenOrientation lastOrientation;

    void OnEnable()
    {
        rect = (RectTransform)transform;
        Apply();
    }

    // No safe-area change event exists, so compare a few values each frame.
    void Update()
    {
        if (Screen.safeArea != lastSafeArea
            || Screen.width != lastScreenSize.x
            || Screen.height != lastScreenSize.y
            || Screen.orientation != lastOrientation)
        {
            Apply();
        }
    }

#if UNITY_EDITOR
    // Changing a RectTransform inside OnValidate logs SendMessage warnings, so defer it.
    void OnValidate() => UnityEditor.EditorApplication.delayCall += () =>
    {
        if (this != null && isActiveAndEnabled && rect != null) Apply();
    };
#endif

    void Apply()
    {
        lastSafeArea = Screen.safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        lastOrientation = Screen.orientation;
        if (lastScreenSize.x <= 0 || lastScreenSize.y <= 0) return;

        Vector2 screen = lastScreenSize;
        Vector2 min = lastSafeArea.position;
        Vector2 max = lastSafeArea.position + lastSafeArea.size;
        if (!left) min.x = 0f;
        if (!bottom) min.y = 0f;
        if (!right) max.x = screen.x;
        if (!top) max.y = screen.y;

        rect.anchorMin = min / screen;
        rect.anchorMax = max / screen;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

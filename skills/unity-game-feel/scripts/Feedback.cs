using System.Collections;
using UnityEngine;

/// <summary>
/// Zero-dependency game-feel helpers: hit stop, scale punch and pitch-varied one-shots,
/// all routed through player settings. Put one instance in the Boot scene; it survives scene loads.
/// Bind your settings menu to the properties, and read <see cref="ShakeIntensity"/> into
/// CinemachineImpulseListener gain (or your own shake) so shake can be turned off.
/// </summary>
public sealed class Feedback : MonoBehaviour
{
    public static Feedback Instance { get; private set; }

    [SerializeField, Range(0f, 1f)] float shakeIntensity = 1f;
    [SerializeField] bool hitStopEnabled = true;
    [SerializeField] bool hapticsEnabled = true;

    public float ShakeIntensity { get => shakeIntensity; set => shakeIntensity = Mathf.Clamp01(value); }
    public bool HitStopEnabled { get => hitStopEnabled; set => hitStopEnabled = value; }
    public bool HapticsEnabled { get => hapticsEnabled; set => hapticsEnabled = value; }

    Coroutine hitStop;
    float timeScaleBeforeHitStop = 1f;
    float hitStopScale;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnDisable()
    {
        if (hitStop == null) return;
        StopCoroutine(hitStop);
        hitStop = null;
        RestoreTimeScale();
    }

    /// <summary>Freeze (or slow) time for <paramref name="seconds"/> of real time.</summary>
    public void HitStop(float seconds = 0.06f, float scale = 0f)
    {
        if (!hitStopEnabled || seconds <= 0f) return;
        if (hitStop != null) StopCoroutine(hitStop);
        else if (Time.timeScale == 0f) return;   // paused: leave the pause menu alone
        else timeScaleBeforeHitStop = Time.timeScale;
        hitStop = StartCoroutine(HitStopRoutine(seconds, scale));
    }

    IEnumerator HitStopRoutine(float seconds, float scale)
    {
        hitStopScale = scale;
        Time.timeScale = scale;
        yield return new WaitForSecondsRealtime(seconds);
        hitStop = null;
        RestoreTimeScale();
    }

    // Restore only if nothing else (a pause menu) changed timeScale during the hit stop.
    void RestoreTimeScale()
    {
        if (Mathf.Approximately(Time.timeScale, hitStopScale)) Time.timeScale = timeScaleBeforeHitStop;
    }

    /// <summary>Scale-punch a visual child and ease it back (unscaled time).</summary>
    public void Punch(Transform visual, float amount = 0.15f, float duration = 0.15f)
    {
        if (visual != null) StartCoroutine(PunchRoutine(visual, amount, duration));
    }

    static IEnumerator PunchRoutine(Transform visual, float amount, float duration)
    {
        Vector3 baseScale = visual.localScale;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            if (visual == null) yield break;
            float k = 1f - t / duration;
            visual.localScale = baseScale * (1f + amount * k * k);
            yield return null;
        }
        if (visual != null) visual.localScale = baseScale;
    }

    /// <summary>
    /// Play a one-shot with random pitch so repeats don't sound mechanical.
    /// Pitch is per AudioSource, so give varied SFX their own source.
    /// </summary>
    public static void PlayVaried(AudioSource source, AudioClip clip, float pitchRange = 0.1f, float volume = 1f)
    {
        if (source == null || clip == null) return;
        source.pitch = 1f + Random.Range(-pitchRange, pitchRange);
        source.PlayOneShot(clip, volume);
    }

    /// <summary>Basic vibration fallback; replace with a platform haptics plugin for fine control.</summary>
    public void Vibrate()
    {
#if UNITY_IOS || UNITY_ANDROID
        if (hapticsEnabled) Handheld.Vibrate();
#endif
    }
}

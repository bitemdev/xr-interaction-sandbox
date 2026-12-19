using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Head-locked readout of frame time and draw calls, toggled by an input action.</summary>
public class PerformanceOverlay : MonoBehaviour
{
    const float k_RefreshInterval = 0.25f;
    const int k_FrameSamples = 15;
    const float k_EdgeMargin = 0.005f; // Metres, at the overlay's depth.

    [SerializeField] Canvas overlayCanvas;
    [SerializeField] TMP_Text readout;
    [SerializeField] InputActionReference toggleAction;

    // Render counters exist in the Editor and in development builds only.
    Camera m_Camera;
    ProfilerRecorder m_FrameTime;
    ProfilerRecorder m_DrawCalls;
    float m_NextRefresh;

    void Awake() => m_Camera = GetComponentInParent<Camera>();

    void OnEnable()
    {
        m_FrameTime = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", k_FrameSamples);
        m_DrawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        toggleAction.action.performed += OnToggle;
        toggleAction.action.Enable();
    }

    void OnDisable()
    {
        // The action stays enabled: it is shared through the asset.
        toggleAction.action.performed -= OnToggle;
        m_FrameTime.Dispose();
        m_DrawCalls.Dispose();
    }

    void Update()
    {
        if (!overlayCanvas.enabled || Time.unscaledTime < m_NextRefresh)
            return;

        m_NextRefresh = Time.unscaledTime + k_RefreshInterval;
        SnapToTopRight();
        // SetText formats into TMP's own buffer, so no string is allocated.
        readout.SetText("Frame: {0:2} ms\nDraw calls: {1}", AverageFrameMilliseconds(), m_DrawCalls.LastValue);
    }

    void OnToggle(InputAction.CallbackContext context)
    {
        overlayCanvas.enabled = !overlayCanvas.enabled;
        m_NextRefresh = 0f;
    }

    // Derived from the camera so the panel stays in the corner at any aspect ratio.
    void SnapToTopRight()
    {
        var panel = (RectTransform)transform;
        var depth = panel.localPosition.z;
        var halfHeight = depth * Mathf.Tan(m_Camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        var halfSize = panel.rect.size * panel.localScale.x * 0.5f;

        panel.localPosition = new Vector3(
            halfHeight * m_Camera.aspect - halfSize.x - k_EdgeMargin,
            halfHeight - halfSize.y - k_EdgeMargin,
            depth);
    }

    float AverageFrameMilliseconds()
    {
        var count = m_FrameTime.Count;
        if (count == 0)
            return 0f;

        long total = 0;
        for (var i = 0; i < count; i++)
            total += m_FrameTime.GetSample(i).Value;

        return total / (float)count * 1e-6f; // Nanoseconds to milliseconds.
    }
}

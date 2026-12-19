using UnityEngine;

/// <summary>Light actions exposed to the control panel's UI events.</summary>
public class LightPanelControls : MonoBehaviour
{
    [SerializeField] Light targetLight;

    public void ToggleLight() => targetLight.enabled = !targetLight.enabled;

    public void SetIntensity(float intensity) => targetLight.intensity = intensity;
}

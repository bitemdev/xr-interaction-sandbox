using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>Tints the socket according to what is hovering it or seated in it.</summary>
public class SocketFeedbackVisuals : MonoBehaviour
{
    static readonly int k_BaseColor = Shader.PropertyToID("_BaseColor");

    [SerializeField] XRSocketInteractor socket;
    [SerializeField] SocketAcceptanceRule rule;
    [SerializeField] Renderer targetRenderer;
    [SerializeField] Color acceptedHoverColor = Color.yellow;
    [SerializeField] Color rejectedHoverColor = Color.red;
    [SerializeField] Color acceptedSelectColor = Color.green;

    MaterialPropertyBlock m_Block;

    void Awake() => m_Block = new MaterialPropertyBlock();

    void OnEnable()
    {
        socket.hoverEntered.AddListener(OnHoverEntered);
        socket.hoverExited.AddListener(OnHoverExited);
        socket.selectEntered.AddListener(OnSelectEntered);
        socket.selectExited.AddListener(OnSelectExited);
        Refresh();
    }

    void OnDisable()
    {
        socket.hoverEntered.RemoveListener(OnHoverEntered);
        socket.hoverExited.RemoveListener(OnHoverExited);
        socket.selectEntered.RemoveListener(OnSelectEntered);
        socket.selectExited.RemoveListener(OnSelectExited);
    }

    void OnHoverEntered(HoverEnterEventArgs args) => Refresh();
    void OnHoverExited(HoverExitEventArgs args) => Refresh();
    void OnSelectEntered(SelectEnterEventArgs args) => Refresh();
    void OnSelectExited(SelectExitEventArgs args) => Refresh();

    // Recomputed from the socket's current state so overlapping hovers cannot leave a stale colour.
    // Priority: rejected hover, seated object, accepted hover, base.
    void Refresh()
    {
        var acceptedHover = false;
        foreach (var interactable in socket.interactablesHovered)
        {
            if (!rule.IsAccepted(interactable))
            {
                Tint(rejectedHoverColor);
                return;
            }

            acceptedHover = true;
        }

        foreach (var interactable in socket.interactablesSelected)
        {
            if (rule.IsAccepted(interactable))
            {
                Tint(acceptedSelectColor);
                return;
            }
        }

        if (acceptedHover)
            Tint(acceptedHoverColor);
        else
            targetRenderer.SetPropertyBlock(null); // Back to the material's own colour.
    }

    void Tint(Color color)
    {
        m_Block.SetColor(k_BaseColor, color);
        targetRenderer.SetPropertyBlock(m_Block);
    }
}

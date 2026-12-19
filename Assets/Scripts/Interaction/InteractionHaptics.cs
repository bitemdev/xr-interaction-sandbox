using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Haptic pulse on select. On a grabbable it pulses the grabbing controller. On a socket it pulses
/// the controller that last held the snapped object, which has already let go by then.
/// </summary>
public class InteractionHaptics : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float amplitude = 0.3f;
    [SerializeField, Min(0f)] float duration = 0.1f;

    XRBaseInteractable m_Interactable;
    XRBaseInteractor m_Socket;

    XRBaseInputInteractor m_LastHolder;

    void OnEnable()
    {
        if (TryGetComponent(out m_Interactable))
            m_Interactable.selectEntered.AddListener(OnGrabbed);
        else if (TryGetComponent(out m_Socket))
            m_Socket.selectEntered.AddListener(OnSnapped);
    }

    void OnDisable()
    {
        if (m_Interactable != null)
            m_Interactable.selectEntered.RemoveListener(OnGrabbed);

        if (m_Socket != null)
            m_Socket.selectEntered.RemoveListener(OnSnapped);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        // A socket selecting this object is not a controller.
        if (args.interactorObject is not XRBaseInputInteractor controller)
            return;

        m_LastHolder = controller;
        controller.SendHapticImpulse(amplitude, duration);
    }

    void OnSnapped(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform.TryGetComponent(out InteractionHaptics held) && held.m_LastHolder != null)
            held.m_LastHolder.SendHapticImpulse(amplitude, duration);
    }
}

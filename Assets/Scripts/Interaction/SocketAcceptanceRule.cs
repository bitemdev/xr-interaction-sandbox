using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>Select filter that lets a socket take only objects with the accepted tag.</summary>
public class SocketAcceptanceRule : MonoBehaviour, IXRSelectFilter
{
    const string k_AcceptedTag = "SnapKey";

    public bool canProcess => isActiveAndEnabled;

    public bool Process(IXRSelectInteractor interactor, IXRSelectInteractable interactable) => IsAccepted(interactable);

    public bool IsAccepted(IXRInteractable interactable) =>
        interactable != null && interactable.transform.CompareTag(k_AcceptedTag);
}

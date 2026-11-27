using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TeleportAnchorLineVisual : MonoBehaviour
{
    private Gradient defaultGradient;
    public Gradient teleportAnchorLineColorGradient;

    void Start()
    {
        defaultGradient = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().validColorGradient;
    }

    public void OnHoverEnter(HoverEnterEventArgs hoverEnter)
    {
        if(hoverEnter.interactableObject.GetType() == typeof(UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationAnchor))
        {
            GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().validColorGradient = teleportAnchorLineColorGradient;
        }
    }

    public void OnHoverExit(HoverExitEventArgs hoverExit)
    {
        if(hoverExit.interactableObject.GetType() == typeof(UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationAnchor))
        {
            GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().validColorGradient = defaultGradient;
        }
    }
}

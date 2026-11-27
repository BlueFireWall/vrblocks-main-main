using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[ExecuteInEditMode]
public class AllBlockSettings : MonoBehaviour
{

    public bool KinematicInteraction;
    public bool smoothPostion;
    public bool throwOnDetach;
    void Awake()
    {
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable[] xRGrabInteractables = GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        for(int i = 0; i < xRGrabInteractables.Length; i++)
        {
            xRGrabInteractables[i].movementType = KinematicInteraction? UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Kinematic : UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Instantaneous;
            xRGrabInteractables[i].smoothPosition = smoothPostion;
            xRGrabInteractables[i].throwOnDetach = throwOnDetach;
        }
    }
}


using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class BlockGrabInteractable :
    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable
{
    public enum DetachMode
    {
        Primary,
        Secondary
    }

    public bool waitForPullInput = false;

    public InputActionReference rPrimaryDetachAction;
    public InputActionReference lPrimaryDetachAction;
    public InputActionReference rSecondaryDetachAction;
    public InputActionReference lSecondaryDetachAction;

    private bool isWaiting = false;
    private string interactorName = "";

    private Transform originalSceneParent;
    private BlockSnapping blockSnapping;

    public UnityEvent<DetachMode> detachTriggered = new UnityEvent<DetachMode>();
    public UnityEvent<bool> onGrabChanged = new UnityEvent<bool>();

    protected override void Awake()
    {
        base.Awake();

        originalSceneParent = transform.parent;
        blockSnapping = GetComponent<BlockSnapping>();

        Transform attachPoint = transform.Find("AttachPoint");

        if (attachPoint != null)
        {
            attachTransform = attachPoint;
        }
    }

    private void Start()
    {
        if (rPrimaryDetachAction != null)
            rPrimaryDetachAction.action.started += OnRightPrimaryDetach;

        if (lPrimaryDetachAction != null)
            lPrimaryDetachAction.action.started += OnLeftPrimaryDetach;

        if (rSecondaryDetachAction != null)
            rSecondaryDetachAction.action.started += OnRightSecondaryDetach;

        if (lSecondaryDetachAction != null)
            lSecondaryDetachAction.action.started += OnLeftSecondaryDetach;
    }

    private void OnRightPrimaryDetach(InputAction.CallbackContext ctx)
    {
        Detach(ctx, true, DetachMode.Primary);
    }

    private void OnLeftPrimaryDetach(InputAction.CallbackContext ctx)
    {
        Detach(ctx, false, DetachMode.Primary);
    }

    private void OnRightSecondaryDetach(InputAction.CallbackContext ctx)
    {
        Detach(ctx, true, DetachMode.Secondary);
    }

    private void OnLeftSecondaryDetach(InputAction.CallbackContext ctx)
    {
        Detach(ctx, false, DetachMode.Secondary);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        onGrabChanged?.Invoke(true);

        if (blockSnapping != null && blockSnapping.hasSnapped)
        {
            transform.SetParent(originalSceneParent);

            if (waitForPullInput &&
                args.interactorObject is
                UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor)
            {
                isWaiting = true;

                trackPosition = false;
                trackRotation = false;

                interactorName =
                    args.interactorObject.transform.gameObject.name;
            }
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        onGrabChanged?.Invoke(false);

        if (isWaiting &&
            waitForPullInput &&
            args.interactorObject is
            UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor)
        {
            isWaiting = false;

            trackPosition = true;
            trackRotation = true;

            interactorName = "";
        }
    }

    private void Detach(
        InputAction.CallbackContext ctx,
        bool isRightHand,
        DetachMode detachMode)
    {
        bool correctInteractor =
            (isRightHand && interactorName == "RRayInteractor") ||
            (!isRightHand && interactorName == "LRayInteractor");

        if (isWaiting && correctInteractor)
        {
            detachTriggered?.Invoke(detachMode);

            transform.SetParent(null);

            isWaiting = false;

            trackPosition = true;
            trackRotation = true;

            interactorName = "";
        }
    }

    protected override void OnDestroy()
    {
        if (rPrimaryDetachAction != null)
            rPrimaryDetachAction.action.started -= OnRightPrimaryDetach;

        if (lPrimaryDetachAction != null)
            lPrimaryDetachAction.action.started -= OnLeftPrimaryDetach;

        if (rSecondaryDetachAction != null)
            rSecondaryDetachAction.action.started -= OnRightSecondaryDetach;

        if (lSecondaryDetachAction != null)
            lSecondaryDetachAction.action.started -= OnLeftSecondaryDetach;

        base.OnDestroy();
    }
}

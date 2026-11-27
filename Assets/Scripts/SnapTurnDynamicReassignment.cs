
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class SnapTurnDynamicReassignment : MonoBehaviour
{
    public enum TurningMode
    {
        SnapTurn,
        ContinuousTurn
    }

    public TurningMode turningMode = TurningMode.SnapTurn;

    public InputActionProperty leftHandTurnAction;
    public InputActionProperty rightHandTurnAction;
    public InputActionProperty leftHandSnapTurnAction;
    public InputActionProperty rightHandSnapTurnAction;

    public InputActionReference rightHandGrabAction;
    public InputActionReference leftHandGrabAction;

    public PlayerUIManager playerUIManager;
    public bool disableMenusWhileGrabbing;

    public List<BlockGrabInteractable> grabSources =
        new List<BlockGrabInteractable>();

    private SnapTurnProvider snapTurnProvider;
    private ContinuousTurnProvider continuousTurnProvider;

    private bool rightIsGrabbing;
    private bool leftIsGrabbing;

    private bool blockGrabActive;
    private readonly Dictionary<BlockGrabInteractable, bool>
        blockGrabStates =
            new Dictionary<BlockGrabInteractable, bool>();

    private readonly Dictionary<BlockGrabInteractable,
        UnityEngine.Events.UnityAction<bool>>
        blockGrabListeners =
            new Dictionary<BlockGrabInteractable,
                UnityEngine.Events.UnityAction<bool>>();

    private void Start()
    {
        if (playerUIManager == null)
        {
            playerUIManager =
                FindAnyObjectByType<PlayerUIManager>();
        }

        snapTurnProvider = GetComponent<SnapTurnProvider>();
        continuousTurnProvider =
            GetComponent<ContinuousTurnProvider>();

        if (snapTurnProvider == null ||
            continuousTurnProvider == null)
        {
            Debug.LogError(
                "SnapTurnDynamicReassignment: " +
                "Both SnapTurnProvider and " +
                "ContinuousTurnProvider are required.",
                this
            );

            enabled = false;
            return;
        }

        if (rightHandGrabAction != null &&
            rightHandGrabAction.action != null)
        {
            rightHandGrabAction.action.started +=
                OnRightGrabStarted;

            rightHandGrabAction.action.canceled +=
                OnRightGrabCanceled;

            rightIsGrabbing =
                rightHandGrabAction.action.IsPressed();
        }

        if (leftHandGrabAction != null &&
            leftHandGrabAction.action != null)
        {
            leftHandGrabAction.action.started +=
                OnLeftGrabStarted;

            leftHandGrabAction.action.canceled +=
                OnLeftGrabCanceled;

            leftIsGrabbing =
                leftHandGrabAction.action.IsPressed();
        }

        foreach (BlockGrabInteractable grab in grabSources)
        {
            if (grab == null ||
                blockGrabListeners.ContainsKey(grab))
            {
                continue;
            }

            blockGrabStates[grab] = false;

            BlockGrabInteractable capturedGrab = grab;

            UnityEngine.Events.UnityAction<bool> listener =
                isGrabbing =>
                {
                    blockGrabStates[capturedGrab] = isGrabbing;
                    RefreshBlockGrabState();
                };

            blockGrabListeners.Add(grab, listener);
            grab.onGrabChanged.AddListener(listener);
        }

        AssignTurnActions();
    }

    private void OnRightGrabStarted(InputAction.CallbackContext ctx)
    {
        rightIsGrabbing = true;
        AssignTurnActions();
    }

    private void OnRightGrabCanceled(InputAction.CallbackContext ctx)
    {
        rightIsGrabbing = false;
        AssignTurnActions();
    }

    private void OnLeftGrabStarted(InputAction.CallbackContext ctx)
    {
        leftIsGrabbing = true;
        AssignTurnActions();
    }

    private void OnLeftGrabCanceled(InputAction.CallbackContext ctx)
    {
        leftIsGrabbing = false;
        AssignTurnActions();
    }

    private void RefreshBlockGrabState()
    {
        blockGrabActive = false;

        foreach (bool isGrabbing in blockGrabStates.Values)
        {
            if (isGrabbing)
            {
                blockGrabActive = true;
                break;
            }
        }

        AssignTurnActions();
    }

    public void ToggleMenuActions()
    {
        if (playerUIManager == null)
        {
            return;
        }

        bool isGrabbing =
            rightIsGrabbing ||
            leftIsGrabbing ||
            blockGrabActive;

        SetMenuActionEnabled(
            playerUIManager.pauseMenuAction.action,
            !isGrabbing
        );

        SetMenuActionEnabled(
            playerUIManager.blockMenuAction.action,
            !isGrabbing
        );

        SetMenuActionEnabled(
            playerUIManager.debug_EndScreenTriggerAction.action,
            !isGrabbing
        );
    }

    private static void SetMenuActionEnabled(
        InputAction action,
        bool shouldEnable)
    {
        if (action == null)
        {
            return;
        }

        if (shouldEnable)
        {
            if (!action.enabled)
            {
                action.Enable();
            }
        }
        else
        {
            if (action.enabled)
            {
                action.Disable();
            }
        }
    }

    private static void SetTurnActionEnabled(
        InputActionProperty property,
        bool shouldEnable)
    {
        InputAction action = property.action;

        if (action == null)
        {
            return;
        }

        SetMenuActionEnabled(action, shouldEnable);
    }

    public void AssignTurnActions()
    {
        if (snapTurnProvider == null ||
            continuousTurnProvider == null)
        {
            return;
        }

        bool snapMode =
            turningMode == TurningMode.SnapTurn;

        bool continuousMode =
            turningMode == TurningMode.ContinuousTurn;

        bool leftBlocked =
            leftIsGrabbing || blockGrabActive;

        bool rightBlocked =
            rightIsGrabbing || blockGrabActive;

        // Disable providers before changing action states.
        snapTurnProvider.enabled = false;
        continuousTurnProvider.enabled = false;

        SetTurnActionEnabled(
            leftHandSnapTurnAction,
            snapMode && !leftBlocked
        );

        SetTurnActionEnabled(
            rightHandSnapTurnAction,
            snapMode && !rightBlocked
        );

        SetTurnActionEnabled(
            leftHandTurnAction,
            continuousMode && !leftBlocked
        );

        SetTurnActionEnabled(
            rightHandTurnAction,
            continuousMode && !rightBlocked
        );

        snapTurnProvider.enabled = snapMode;
        continuousTurnProvider.enabled = continuousMode;

        if (disableMenusWhileGrabbing)
        {
            ToggleMenuActions();
        }
    }

    private void OnDestroy()
    {
        if (rightHandGrabAction != null &&
            rightHandGrabAction.action != null)
        {
            rightHandGrabAction.action.started -=
                OnRightGrabStarted;

            rightHandGrabAction.action.canceled -=
                OnRightGrabCanceled;
        }

        if (leftHandGrabAction != null &&
            leftHandGrabAction.action != null)
        {
            leftHandGrabAction.action.started -=
                OnLeftGrabStarted;

            leftHandGrabAction.action.canceled -=
                OnLeftGrabCanceled;
        }

        foreach (var pair in blockGrabListeners)
        {
            if (pair.Key != null)
            {
                pair.Key.onGrabChanged.RemoveListener(
                    pair.Value
                );
            }
        }

        blockGrabListeners.Clear();
        blockGrabStates.Clear();
    }
}


using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

public class FunctionBlock : MonoBehaviour
{
    public InputActionReference primaryButtonRight;
    public InputActionReference primaryButtonLeft;

    public InputActionReference secondaryButtonRight;
    public InputActionReference secondaryButtonLeft;

    public GameObject functionCallPrefab;
    public Vector3 spawnOffset;
    public int FunctionID;

    public Material selectedForSpawnMaterial;
    public Material defaultMaterial;

    private PlayerUIManager playerUIManager;
    private bool isHovered = false;

    [Space(10)]
    public string functionName = "";

    private TextMeshProUGUI textMesh;
    private XRGrabInteractable grabInteractable;

    public UnityEvent<string> OnNameChanged = new UnityEvent<string>();

    private void Awake()
    {
        // Generate an ID before other scripts read it.
        FunctionID = gameObject.GetEntityId().GetHashCode();
    }

    private void Start()
    {
        // Register controller input listeners.
        if (primaryButtonRight != null && primaryButtonRight.action != null)
            primaryButtonRight.action.started += OnPrimaryButton;

        if (primaryButtonLeft != null && primaryButtonLeft.action != null)
            primaryButtonLeft.action.started += OnPrimaryButton;

        if (secondaryButtonRight != null && secondaryButtonRight.action != null)
            secondaryButtonRight.action.started += OnSecondaryButton;

        if (secondaryButtonLeft != null && secondaryButtonLeft.action != null)
            secondaryButtonLeft.action.started += OnSecondaryButton;

        textMesh = GetComponentInChildren<TextMeshProUGUI>();

        // Register XR hover listeners.
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.hoverEntered.AddListener(OnHoverEntered);
            grabInteractable.hoverExited.AddListener(OnHoverExited);
        }
        else
        {
            Debug.LogWarning("FunctionBlock: XRGrabInteractable missing.");
        }

        // Update function label.
        Transform labelTransform = transform.Find("BlockLabel/LabelText");

        if (labelTransform != null)
        {
            TextMeshProUGUI functionLabel =
                labelTransform.GetComponent<TextMeshProUGUI>();

            if (functionLabel != null)
            {
                functionLabel.text = "Function " + FunctionID;
            }
        }

        // Unity 6 replacement for FindObjectOfType.
        playerUIManager = FindAnyObjectByType<PlayerUIManager>();

        if (playerUIManager == null)
        {
            Debug.LogWarning("FunctionBlock: PlayerUIManager not found.");
        }
    }

    public void OnHoverEntered(HoverEnterEventArgs hoverEnter)
    {
        isHovered = true;

        if (playerUIManager != null &&
            playerUIManager.blockMenuAction != null)
        {
            playerUIManager.blockMenuAction.action.Disable();
        }
    }

    public void OnHoverExited(HoverExitEventArgs hoverExit)
    {
        isHovered = false;

        if (playerUIManager != null &&
            playerUIManager.blockMenuAction != null)
        {
            playerUIManager.blockMenuAction.action.Enable();
        }
    }

    public void OnPrimaryButton(InputAction.CallbackContext ctx)
    {
        if (!isHovered || playerUIManager == null)
            return;

        if (playerUIManager.selectedFunctionBlock != this &&
            playerUIManager.selectedFunctionBlock != null)
        {
            playerUIManager.selectedFunctionBlock.SetSelectedVisual(false);

            playerUIManager.selectedFunctionBlock = this;
            playerUIManager.SetFunctionCallButtonStatus(true);

            SetSelectedVisual(true);
        }
        else if (playerUIManager.selectedFunctionBlock == null)
        {
            playerUIManager.selectedFunctionBlock = this;
            playerUIManager.SetFunctionCallButtonStatus(true);

            SetSelectedVisual(true);
        }
        else
        {
            playerUIManager.selectedFunctionBlock = null;
            playerUIManager.SetFunctionCallButtonStatus(false);

            SetSelectedVisual(false);
        }
    }

    public void OnSecondaryButton(InputAction.CallbackContext ctx)
    {
        if (!isHovered)
            return;

        VRKeys.Keyboard keyboard =
            FindAnyObjectByType<VRKeys.Keyboard>();

        ControllerModels cm =
            FindAnyObjectByType<ControllerModels>();

        if (keyboard == null || cm == null)
        {
            Debug.LogWarning(
                "FunctionBlock: VRKeys.Keyboard or ControllerModels missing."
            );
            return;
        }

        keyboard.Enable();
        keyboard.SetText(functionName);

        cm.EnableControllerModel(true, true);
        cm.EnableControllerModel(true, false);

        // Remove existing listeners to prevent duplicates.
        keyboard.OnCancel.RemoveAllListeners();
        keyboard.OnSubmit.RemoveAllListeners();

        void DisableKeyboard()
        {
            cm.EnableControllerModel(false, true);
            cm.EnableControllerModel(false, false);

            keyboard.Disable();

            keyboard.OnCancel.RemoveAllListeners();
            keyboard.OnSubmit.RemoveAllListeners();
        }

        keyboard.OnCancel.AddListener(() =>
        {
            DisableKeyboard();
        });

        keyboard.OnSubmit.AddListener(submitText =>
        {
            functionName = submitText;

            if (textMesh != null)
            {
                textMesh.text = string.IsNullOrEmpty(functionName)
                    ? FunctionID.ToString()
                    : functionName;
            }

            OnNameChanged.Invoke(submitText);

            DisableKeyboard();
        });
    }

    public void SetSelectedVisual(bool status)
    {
        Renderer blockRenderer = GetComponent<Renderer>();

        if (blockRenderer != null)
        {
            blockRenderer.material =
                status ? selectedForSpawnMaterial : defaultMaterial;
        }
    }

    private void OnDestroy()
    {
        // Remove controller input listeners.
        if (primaryButtonRight != null && primaryButtonRight.action != null)
            primaryButtonRight.action.started -= OnPrimaryButton;

        if (primaryButtonLeft != null && primaryButtonLeft.action != null)
            primaryButtonLeft.action.started -= OnPrimaryButton;

        if (secondaryButtonRight != null && secondaryButtonRight.action != null)
            secondaryButtonRight.action.started -= OnSecondaryButton;

        if (secondaryButtonLeft != null && secondaryButtonLeft.action != null)
            secondaryButtonLeft.action.started -= OnSecondaryButton;

        // Remove XR hover listeners.
        if (grabInteractable != null)
        {
            grabInteractable.hoverEntered.RemoveListener(OnHoverEntered);
            grabInteractable.hoverExited.RemoveListener(OnHoverExited);
        }

        // Clear selection if this function block is destroyed.
        if (playerUIManager != null &&
            playerUIManager.selectedFunctionBlock == this)
        {
            playerUIManager.selectedFunctionBlock = null;
            playerUIManager.SetFunctionCallButtonStatus(false);
        }
    }
}

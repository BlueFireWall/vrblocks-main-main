using UnityEngine;
using UnityEngine.InputSystem;

public class SourceCodePanel : MonoBehaviour
{
    [Header("Assign a Quest controller button action in the Inspector")]
    public InputActionProperty toggleAction;

    private Renderer objectRenderer;
    private bool isVisible;

    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        SetVisibility(false);
    }

    private void OnEnable()
    {
        if (toggleAction.action != null)
            toggleAction.action.Enable();
    }

    private void OnDisable()
    {
        if (toggleAction.action != null)
            toggleAction.action.Disable();
    }

    private void Update()
    {
        if (toggleAction.action != null && toggleAction.action.WasPressedThisFrame())
        {
            isVisible = !isVisible;
            SetVisibility(isVisible);
        }
    }

    private void SetVisibility(bool visible)
    {
        if (objectRenderer != null)
            objectRenderer.enabled = visible;
    }
}

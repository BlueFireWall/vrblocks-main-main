
using TMPro;
using UnityEngine;

public class FunctionCallBlock : MonoBehaviour
{
    public FunctionBlock functionDefinition;
    public int FunctionID;

    private TextMeshProUGUI textMesh;

    private void Start()
    {
        textMesh = GetComponentInChildren<TextMeshProUGUI>();

        if (functionDefinition == null)
        {
            Debug.LogError(
                $"FunctionCallBlock: Function definition is missing on {gameObject.name}."
            );
            return;
        }

        // Copy the ID from the original function definition.
        FunctionID = functionDefinition.FunctionID;

        // Display the current function name immediately.
        UpdateFunctionName(functionDefinition.functionName);

        // Listen for future function name changes.
        functionDefinition.OnNameChanged.AddListener(UpdateFunctionName);
    }

    private void UpdateFunctionName(string newName)
    {
        if (textMesh == null)
            return;

        textMesh.text = $"Call: {(string.IsNullOrEmpty(newName) ? FunctionID.ToString() : newName)}";
    }

    private void OnDestroy()
    {
        // Remove the listener to prevent stale event subscriptions.
        if (functionDefinition != null)
        {
            functionDefinition.OnNameChanged.RemoveListener(UpdateFunctionName);
        }
    }
}

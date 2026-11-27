
using UnityEngine;

public class TurtleCommand : MonoBehaviour
{
    public enum Command
    {
        MoveForward,
        RotateRight,
        RotateLeft,
        Jump,
        IfBegin,
        ElseIf,
        Else,
        IfEnd,
        WhileBegin,
        WhileBreak,
        WhileEnd,
        ConditionTrue,
        ConditionFalse,
        ConditionFacingWall,
        ConditionFacingCliff,
        ConditionFacingStepDown,
        CommandError
    }

    public Command commandEnum;

    private Renderer blockRenderer;

    public Material defaultMaterial;
    public Material offendingStateMaterial;

    private void Awake()
    {
        blockRenderer = GetComponent<Renderer>();

        if (blockRenderer == null)
        {
            Debug.LogWarning(
                $"TurtleCommand: Renderer missing on {gameObject.name}."
            );
            return;
        }

        // Store the original material.
        defaultMaterial = blockRenderer.material;

        // Load the offending-state material.
        if (offendingStateMaterial == null)
        {
            offendingStateMaterial =
                Resources.Load<Material>("Materials/OffendingState");
        }

        if (offendingStateMaterial == null)
        {
            Debug.LogWarning(
                "TurtleCommand: Could not load Materials/OffendingState. " +
                "Check the Resources folder."
            );
        }
    }

    public void SetOffendingState(bool state)
    {
        if (blockRenderer == null)
            return;

        if (state)
        {
            if (offendingStateMaterial != null)
            {
                blockRenderer.material = offendingStateMaterial;
            }
        }
        else
        {
            if (defaultMaterial != null)
            {
                blockRenderer.material = defaultMaterial;
            }
        }
    }
}

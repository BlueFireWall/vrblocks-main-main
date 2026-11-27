
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConditionSelectorBlock : MonoBehaviour
{
    string[] dropdownOptions =
    {
        "Is Facing Wall",
        "Is Facing Cliff",
        "Is Facing Step Down",
        "Literal True",
        "Literal False"
    };

    public bool isInverted = false;
    public Dropdown dropdown;
    public Toggle textToggle;

    private TurtleCommand turtleCommand;

    private void Start()
    {
        turtleCommand = GetComponent<TurtleCommand>();

        if (turtleCommand == null)
        {
            Debug.LogError("ConditionSelectorBlock: TurtleCommand component missing.");
            return;
        }

        if (dropdown != null)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(new List<string>(dropdownOptions));

            dropdown.onValueChanged.AddListener(DropdownValueChanged);

            // Initialize the command using the current selection.
            DropdownValueChanged(dropdown.value);
        }
        else
        {
            Debug.LogWarning("ConditionSelectorBlock: Dropdown is not assigned.");
        }

        if (textToggle != null)
        {
            textToggle.onValueChanged.AddListener(ToggleValueChanged);

            // Initialize inversion state.
            ToggleValueChanged(textToggle.isOn);
        }
        else
        {
            Debug.LogWarning("ConditionSelectorBlock: Toggle is not assigned.");
        }
    }

    private void ToggleValueChanged(bool value)
    {
        isInverted = value;
    }

    private void DropdownValueChanged(int value)
    {
        Debug.Log($"Block (Condition): Dropdown Value Changed ({value})");

        turtleCommand.commandEnum = value switch
        {
            0 => TurtleCommand.Command.ConditionFacingWall,
            1 => TurtleCommand.Command.ConditionFacingCliff,
            2 => TurtleCommand.Command.ConditionFacingStepDown,
            3 => TurtleCommand.Command.ConditionTrue,
            4 => TurtleCommand.Command.ConditionFalse,
            _ => TurtleCommand.Command.CommandError
        };
    }
}

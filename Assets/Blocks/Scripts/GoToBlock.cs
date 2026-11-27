
using UnityEngine;
using TMPro;

public class GoToBlock : MonoBehaviour
{
    public TextMeshProUGUI parameterLabel;
    public int JumpToLine;

    private void Start()
    {
        UpdateLabel();
    }

    public void UpdateLabel()
    {
        if (parameterLabel == null)
        {
            Debug.LogWarning(
                $"GoToBlock: Parameter Label is not assigned on {gameObject.name}."
            );
            return;
        }

        parameterLabel.text = JumpToLine.ToString();
    }
}

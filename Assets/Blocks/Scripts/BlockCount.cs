
using UnityEngine;
using TMPro;

public class BlockCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI blockCountText;

    public void SetBlockCount(int count)
    {
        if (blockCountText != null)
        {
            blockCountText.text = $"Block Count: {count}";
        }
        else
        {
            Debug.LogWarning("BlockCount: TextMeshProUGUI reference is missing.");
        }
    }
}

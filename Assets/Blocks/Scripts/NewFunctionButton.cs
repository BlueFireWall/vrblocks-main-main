
using UnityEngine;
using TMPro;

public class NewFunctionButton : MonoBehaviour
{
    public Vector3 functionDefinitionBlockOffset = Vector3.zero;
    public Vector3 functionCallBlockOffset = Vector3.zero;
    public Vector3 blockRotation = new Vector3(0, 180, 0);

    public GameObject functionDefinitionBlockPrefab;
    public GameObject functionCallBlockPrefab;

    public void spawnFunctionBlocks()
    {
        if (functionCallBlockPrefab == null ||
            functionDefinitionBlockPrefab == null)
        {
            Debug.LogWarning("Function block prefabs are unreferenced.");
            return;
        }

        Transform spawnTransform = transform;

        GameObject blockEntityObject =
            GameObject.Find("MoveableEntities/BlockEntity");

        if (blockEntityObject == null)
        {
            Debug.LogError("MoveableEntities/BlockEntity was not found.");
            return;
        }

        Transform blockEntity = blockEntityObject.transform;

        GameObject newFunctionDefinitionInstance = Instantiate(
            functionDefinitionBlockPrefab,
            functionDefinitionBlockOffset + spawnTransform.position,
            Quaternion.Euler(blockRotation),
            blockEntity
        );

        GameObject newFunctionCallInstance = Instantiate(
            functionCallBlockPrefab,
            functionCallBlockOffset + spawnTransform.position,
            Quaternion.Euler(blockRotation),
            blockEntity
        );

        newFunctionDefinitionInstance.name = "Block (Function)";
        newFunctionCallInstance.name = "Block (FunctionCall)";

        // FunctionBlock.Awake() initializes FunctionID.
        FunctionBlock functionDefinition =
            newFunctionDefinitionInstance.GetComponent<FunctionBlock>();

        if (functionDefinition == null)
        {
            Debug.LogError(
                "FunctionBlock component is missing from the definition prefab."
            );

            Destroy(newFunctionDefinitionInstance);
            Destroy(newFunctionCallInstance);
            return;
        }

        int functionID = functionDefinition.FunctionID;

        // Connect the function call to its definition.
        FunctionCallBlock functionCall =
            newFunctionCallInstance.GetComponent<FunctionCallBlock>();

        if (functionCall == null)
        {
            functionCall =
                newFunctionCallInstance.AddComponent<FunctionCallBlock>();
        }

        functionCall.functionDefinition = functionDefinition;
        functionCall.FunctionID = functionID;

        // Update definition label.
        Transform definitionLabelTransform =
            newFunctionDefinitionInstance.transform.Find(
                "BlockLabel/LabelText"
            );

        if (definitionLabelTransform != null)
        {
            TextMeshProUGUI definitionLabel =
                definitionLabelTransform.GetComponent<TextMeshProUGUI>();

            if (definitionLabel != null)
            {
                definitionLabel.text = "Function " + functionID;
            }
        }

        // Update function call label.
        Transform callLabelTransform =
            newFunctionCallInstance.transform.Find(
                "BlockLabel/LabelText"
            );

        if (callLabelTransform != null)
        {
            TextMeshProUGUI callLabel =
                callLabelTransform.GetComponent<TextMeshProUGUI>();

            if (callLabel != null)
            {
                callLabel.text = "Call: " + functionID;
            }
        }

        Debug.Log(
            $"Function blocks spawned successfully. FunctionID: {functionID}"
        );
    }

    public void SetGlowEffect(bool isGlow)
    {
        Renderer blockRenderer = GetComponent<Renderer>();

        if (blockRenderer == null)
        {
            Debug.LogWarning("Renderer not found on GameObject.");
            return;
        }

        Material material = blockRenderer.material;

        if (isGlow)
        {
            material.SetColor(
                "_EmissionColor",
                new Color32(162, 1, 230, 255)
            );

            material.EnableKeyword("_EMISSION");
        }
        else
        {
            material.SetColor("_EmissionColor", Color.black);
            material.DisableKeyword("_EMISSION");
        }
    }
}

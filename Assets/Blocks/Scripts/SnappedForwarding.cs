
using System.Collections.Generic;
using UnityEngine;

public class SnappedForwarding : MonoBehaviour
{
    public bool IsRootBlock { get; set; } = true;
    public bool IsSnapped { get; private set; } = false;
    public bool snappingEnabled { get; set; } = true;

    public GameObject ConnectedBlock { get; set; }

    public bool CanSnap()
    {
        return !IsSnapped;
    }

    public void SetSnapped(bool snapped)
    {
        IsSnapped = snapped;
    }

    public int CountBlocks(GameObject startingBlock)
    {
        if (startingBlock == null)
        {
            Debug.LogError("Starting block is null!");
            return 0;
        }

        int blockCount = 0;
        HashSet<GameObject> visitedBlocks = new HashSet<GameObject>();

        ReadBlocks(startingBlock, ref blockCount, visitedBlocks);

        return blockCount;
    }

    private void ReadBlocks(
        GameObject currentBlock,
        ref int blockCount,
        HashSet<GameObject> visitedBlocks)
    {
        if (currentBlock == null ||
            currentBlock.name.Contains("Wire"))
        {
            return;
        }

        // Prevent circular connections from causing recursion loops.
        if (!visitedBlocks.Add(currentBlock))
        {
            Debug.LogWarning(
                $"Circular connection detected at {currentBlock.name}."
            );
            return;
        }

        SnappedForwarding snappedForwarding =
            currentBlock.GetComponentInChildren<SnappedForwarding>();

        blockCount++;

        Rigidbody rb = currentBlock.GetComponent<Rigidbody>();

        if (rb != null)
        {
            UpdatePhysics(rb);
        }

        if (snappedForwarding != null &&
            snappedForwarding.ConnectedBlock != null)
        {
            ReadBlocks(
                snappedForwarding.ConnectedBlock,
                ref blockCount,
                visitedBlocks
            );
        }
    }

    public bool IsLoopedBlock(
        GameObject thisBlock,
        GameObject otherBlock)
    {
        Debug.Log(
            $"IsLoopedBlock called: thisBlock = " +
            $"{(thisBlock != null ? thisBlock.name : "null")}, " +
            $"otherBlock = {(otherBlock != null ? otherBlock.name : "null")}"
        );

        if (thisBlock == null || otherBlock == null)
        {
            return false;
        }

        HashSet<GameObject> visitedBlocks = new HashSet<GameObject>();

        GameObject currentBlock = otherBlock;

        while (currentBlock != null)
        {
            if (currentBlock == thisBlock)
            {
                return true;
            }

            // Detect an existing loop anywhere in the chain.
            if (!visitedBlocks.Add(currentBlock))
            {
                Debug.LogWarning(
                    $"Circular connection detected at {currentBlock.name}."
                );
                return true;
            }

            SnappedForwarding snappedForwarding =
                currentBlock.GetComponentInChildren<SnappedForwarding>();

            if (snappedForwarding == null ||
                snappedForwarding.ConnectedBlock == null)
            {
                break;
            }

            currentBlock = snappedForwarding.ConnectedBlock;
        }

        return false;
    }

    public GameObject FindRootBlock(GameObject startingBlock)
    {
        if (startingBlock == null)
        {
            Debug.LogError("Starting block is null!");
            return null;
        }

        SnappedForwarding startingSnappedForwarding =
            startingBlock.GetComponentInChildren<SnappedForwarding>();

        if (startingSnappedForwarding != null &&
            startingSnappedForwarding.IsRootBlock)
        {
            Debug.Log(
                $"Starting block {startingBlock.name} is the root block."
            );

            return startingBlock;
        }

        HashSet<GameObject> visitedBlocks = new HashSet<GameObject>();

        GameObject currentBlock = startingBlock;

        while (currentBlock != null)
        {
            if (!visitedBlocks.Add(currentBlock))
            {
                Debug.LogWarning(
                    $"Circular joint connection detected at {currentBlock.name}."
                );
                break;
            }

            FixedJoint joint = currentBlock.GetComponent<FixedJoint>();

            if (joint == null || joint.connectedBody == null)
            {
                Debug.Log(
                    $"No valid FixedJoint connection found for " +
                    $"{currentBlock.name}. Stopping traversal."
                );
                break;
            }

            currentBlock = joint.connectedBody.gameObject;

            SnappedForwarding snappedForwarding =
                currentBlock.GetComponentInChildren<SnappedForwarding>();

            if (snappedForwarding != null &&
                snappedForwarding.IsRootBlock)
            {
                Debug.Log($"Root block found: {currentBlock.name}");
                return currentBlock;
            }
        }

        Debug.Log(
            $"No root block found starting from {startingBlock.name}"
        );

        return null;
    }

    public void UpdatePhysics(Rigidbody rb)
    {
        if (rb == null)
        {
            Debug.LogWarning(
                "SnappedForwarding: Cannot update physics for a null Rigidbody."
            );
            return;
        }

        SnappedForwarding snappedForwarding =
            rb.GetComponentInChildren<SnappedForwarding>();

        BlockSnapping blockSnapping =
            rb.GetComponent<BlockSnapping>();

        bool canSnap =
            snappedForwarding != null && snappedForwarding.CanSnap();

        bool hasSnapped =
            blockSnapping != null && blockSnapping.hasSnapped;

        Debug.Log(
            $"CanSnap: {canSnap}, hasSnapped: {hasSnapped}"
        );

        if (rb.gameObject.name == "Block (StartQueue)")
        {
            Debug.Log("Physics Update: Block is StartQueue.");

            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.constraints =
                RigidbodyConstraints.FreezePosition |
                RigidbodyConstraints.FreezeRotation;
        }
        else if (hasSnapped)
        {
            Debug.Log("Physics Update: CASE 1 (Snapped on top)");

            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Preserve existing constraints.
        }
        else if (canSnap && !hasSnapped)
        {
            Debug.Log(
                "Physics Update: CASE 2 (Can snap but not snapped)"
            );

            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
        }
        else
        {
            Debug.Log("Physics Update: CASE DEFAULT");

            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.constraints =
                RigidbodyConstraints.FreezePosition |
                RigidbodyConstraints.FreezeRotation;
        }

        // Realign non-root blocks with their connected parent.
        if (snappedForwarding == null ||
            snappedForwarding.IsRootBlock)
        {
            return;
        }

        FixedJoint[] joints = rb.GetComponents<FixedJoint>();

        foreach (FixedJoint joint in joints)
        {
            if (joint == null || joint.connectedBody == null)
            {
                continue;
            }

            GameObject parentBlock =
                joint.connectedBody.gameObject;

            if (parentBlock.name.Contains("Wire"))
            {
                continue;
            }

            Debug.Log(
                $"UpdatePhysics: Number of joints on {rb.name} " +
                $"before update = {joints.Length}"
            );

            // Preserve original behavior:
            // Remove the joint before realignment.
            Destroy(joint);

            Vector3 parentPosition =
                parentBlock.transform.position;

            rb.transform.position = new Vector3(
                parentPosition.x,
                rb.transform.position.y,
                parentPosition.z
            );

            Transform snapPointTop =
                rb.transform.Find("SnapPointTop");

            Transform snapPointBottom =
                parentBlock.transform.Find("SnapPointBottom");

            if (snapPointTop != null &&
                snapPointBottom != null)
            {
                Vector3 offset =
                    snapPointTop.position - rb.transform.position;

                Vector3 realignPosition =
                    snapPointBottom.position - offset;

                rb.transform.position = new Vector3(
                    parentPosition.x,
                    realignPosition.y,
                    parentPosition.z
                );
            }

            // No new joint is created, matching original behavior.

            Debug.Log(
                $"UpdatePhysics: Joint removal scheduled on {rb.name}."
            );

            break;
        }
    }
}

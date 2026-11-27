
using UnityEngine;
using UnityEngine.Events;

public class DeletionBoundary : MonoBehaviour
{
    public UnityEvent objectDestroyedEvent = new UnityEvent();

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("DeletionBoundary: Trigger Entered.");

        GameObject targetObject = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        // Protect the player, minimap, and start block.
        if (targetObject.CompareTag("Player") ||
            targetObject.CompareTag("MiniMap") ||
            targetObject.CompareTag("StartBlock") ||
            other.gameObject.CompareTag("Player") ||
            other.gameObject.CompareTag("MiniMap") ||
            other.gameObject.CompareTag("StartBlock"))
        {
            return;
        }

        // Handle blocks before deletion.
        if (targetObject.CompareTag("Block"))
        {
            Joint[] joints = targetObject.GetComponents<Joint>();

            foreach (Joint joint in joints)
            {
                if (joint == null)
                    continue;

                Rigidbody connectedRb = joint.connectedBody;

                if (connectedRb != null)
                {
                    GameObject connectedBlock = connectedRb.gameObject;

                    BlockSnapping connectedSnapping =
                        connectedBlock.GetComponent<BlockSnapping>();

                    if (connectedSnapping != null)
                    {
                        connectedSnapping.ResetSnapStatusOnOtherBlock(
                            connectedBlock
                        );

                        connectedSnapping.DestroyWire(connectedRb);
                    }
                }

                Destroy(joint);
            }
        }

        // Destroy the entire object.
        Destroy(targetObject);

        // Notify listeners.
        objectDestroyedEvent.Invoke();

        Debug.Log($"DeletionBoundary: Destroyed {targetObject.name}");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("DeletionBoundary: Trigger Exited.");
    }
}

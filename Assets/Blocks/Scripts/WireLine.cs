
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class WireLine : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer == null)
        {
            Debug.LogError(
                $"WireLine: LineRenderer missing on {gameObject.name}."
            );
            enabled = false;
            return;
        }

        lineRenderer.positionCount = 4;
    }

    private void LateUpdate()
    {
        if (startPoint == null || endPoint == null)
            return;

        Vector3 p0 = startPoint.position;
        Vector3 p3 = endPoint.position;

        // Calculate the horizontal midpoint offset.
        float midX = (p3.x - p0.x) / 2f;
        float midZ = (p3.z - p0.z) / 2f;

        Vector3 offsetX = new Vector3(midX, 0f, midZ);
        Vector3 offsetY = new Vector3(0f, 1.0f, 0f);

        // Preserve the original four-point wire shape.
        Vector3 p1 = p0 + offsetX;
        Vector3 p2 = p1 + offsetY;

        lineRenderer.SetPosition(0, p0);
        lineRenderer.SetPosition(1, p1);
        lineRenderer.SetPosition(2, p2);
        lineRenderer.SetPosition(3, p3);
    }
}

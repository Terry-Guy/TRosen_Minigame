using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Drag your Player here in the Inspector
    public Vector3 offset = new Vector3(0f, 0f, -10f); // Keeps the camera pulled back on the Z-axis

    void LateUpdate()
    {
        if (target != null)
        {
            // Updates only the position, leaving the camera's rotation untouched
            transform.position = target.position + offset;
        }
    }
}
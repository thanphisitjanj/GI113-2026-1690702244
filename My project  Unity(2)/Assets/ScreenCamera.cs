using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float minX = -39f;
    public float maxX = 39f;

    void LateUpdate()
    {
        if (target == null) return;
        float x = Mathf.Clamp(target.position.x, minX, maxX);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
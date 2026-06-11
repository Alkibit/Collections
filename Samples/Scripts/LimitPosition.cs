using UnityEngine;

public class LimitPosition : MonoBehaviour
{
    public Vector3 limit;
    public Vector3 offset;

    private void Update()
    {
        float x = Mathf.Clamp(transform.position.x, -limit.x, limit.x);
        float y = Mathf.Clamp(transform.position.y, -limit.y, limit.y);
        float z = Mathf.Clamp(transform.position.z, -limit.z, limit.z);

        transform.position = new Vector3(x, y, z);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(offset, limit * 2);
    }
}

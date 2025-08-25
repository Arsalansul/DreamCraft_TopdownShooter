using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 additionalVector;

    void LateUpdate()
    {
        transform.position = new Vector3(target.position.x, target.position.y, target.position.z) + additionalVector;
    }
}